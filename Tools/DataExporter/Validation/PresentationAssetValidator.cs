using System.Text.Json;

namespace DataSheet.Export;

// 연출이 쓰는 에셋 파일이 클라이언트에 실제로 있는지 배포 전에 확인합니다(연출 데이터 설계 5.2의 검사 7).
// 번호 표의 효과·마스크는 모든 행을, 소리는 연출이 쓰는 번호만 확인합니다. 대소문자가 다른 이름도 막습니다.
public sealed class PresentationAssetValidator
{
    public const string EffectFolder = "Assets/2.Model/Prefabs/Effects", MaskFolder = "Assets/4.Sprite/Presentation";
    private static readonly string[] _soundExtensions = [".wav", ".ogg", ".mp3"];

    public void Validate(ProjectData data, string client, IReadOnlyList<OutputFile> jsonFiles)
    {
        foreach (var (table, folder, extension) in new[] { ("PresentationVfx", EffectFolder, ".prefab"), ("PresentationMask", MaskFolder, ".png") })
            foreach (TypedRow row in Rows(data, table))
            {
                TypedCell cell = row.Cells["Asset"];
                RequireOne(client, folder, (string)cell.Value!, [extension], $"{cell.Source.File} / {cell.Source.Sheet} / {cell.Source.Cell}");
            }
        var sounds = new SortedDictionary<int, string>();
        foreach (TypedRow row in Rows(data, "PresentationCue"))
            if (row.Cells["SoundID"].Value is int id && id > 0)
                sounds.TryAdd(id, $"{row.Cells["SoundID"].Source.File} / {row.Cells["SoundID"].Source.Sheet} / {row.Cells["SoundID"].Source.Cell}");
        foreach (OutputFile file in jsonFiles.Where(file => file.RelativePath.StartsWith(OutputCatalog.PresentationFolder + "/", StringComparison.Ordinal)))
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file.SourcePath));
            int index = 0;
            foreach (JsonElement track in document.RootElement.GetProperty("Tracks").EnumerateArray())
            {
                index++;
                if (track.GetProperty("Type").GetString() == "Sound")
                    sounds.TryAdd(track.GetProperty("SoundID").GetInt32(), $"{file.RelativePath} / Tracks {index}");
            }
        }
        var addresses = Rows(data, "Sound").ToDictionary(row => (int)row.Cells["ID"].Value!, row => (string)row.Cells["Address"].Value!);
        foreach (var (id, location) in sounds)
        {
            string address = addresses[id];
            int slash = address.LastIndexOf('/');
            RequireOne(client, slash < 0 ? "" : address[..slash], address[(slash + 1)..], _soundExtensions, $"{location} (Sound {id})");
        }
    }

    private static IEnumerable<TypedRow> Rows(ProjectData data, string table)
        => data.Tables.SingleOrDefault(value => value.Schema.Name == table)?.Rows ?? [];

    private static void RequireOne(string client, string folder, string name, string[] extensions, string location)
    {
        string path = Path.Combine(client, folder.Replace('/', Path.DirectorySeparatorChar));
        string[] entries = Directory.Exists(path) ? Directory.EnumerateFiles(path).Select(Path.GetFileName).OfType<string>().ToArray() : [];
        string[] exact = extensions.Select(extension => name + extension).Where(candidate => entries.Contains(candidate, StringComparer.Ordinal)).ToArray();
        if (exact.Length == 0)
        {
            string? near = entries.FirstOrDefault(entry => extensions.Any(extension => string.Equals(entry, name + extension, StringComparison.OrdinalIgnoreCase)));
            throw new InvalidDataException(near is null
                ? $"{location}: 연출 에셋 파일이 없습니다: {folder}/{name}({string.Join("·", extensions)}). 클라이언트의 {folder} 폴더를 확인해 주세요."
                : $"{location}: 연출 에셋 파일 이름의 대소문자가 다릅니다: {folder}/{near}. 데이터의 이름 {name}과 같게 맞춰 주세요.");
        }
        if (exact.Length > 1)
            throw new InvalidDataException($"{location}: 같은 이름의 연출 에셋 파일이 둘 이상입니다: {string.Join(", ", exact.Select(file => folder + "/" + file))}");
        if (!entries.Contains(exact[0] + ".meta", StringComparer.Ordinal))
            throw new InvalidDataException($"{location}: 연출 에셋의 .meta 파일이 없습니다: {folder}/{exact[0]}.meta. Unity 에디터에서 한 번 열어 가져오기를 마쳐 주세요.");
    }
}
