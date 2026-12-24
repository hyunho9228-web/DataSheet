using System.Text.Json;
using static DataSheet.Export.JsonAssetFields;

namespace DataSheet.Export;

// 연출 시간표 JSON과 PresentationCue 행의 짝·값·재생 방식 제한을 배포 전에 검사합니다(연출 데이터 설계 5.1의 검사 2~6).
// 재생기는 배포된 값을 다시 검사하지 않으므로 범위·참조·길이 규칙은 모두 여기서 끝냅니다.
public class PresentationJsonRule : JsonAssetRule
{
    public const int OverlayMaxMs = 3000, LockedMaxMs = 15000, FirstSequenceID = 50001, LastSequenceID = 50999;
    public const string Overlay = "OVERLAY", Locked = "LOCKED", SeenCondition = "PRESENTATION_SEEN";
    public override string SourceFolder => "presentation";

    private enum TimeKind { Interval, Duration, Instant }
    private sealed record TrackShape(TimeKind Time, string[] Required, string[] Optional);

    private static readonly Dictionary<string, TrackShape> _shapes = new(StringComparer.Ordinal)
    {
        ["Camera/Focus"] = new(TimeKind.Interval, ["Target"], ["Ease"]),
        ["Camera/Zoom"] = new(TimeKind.Interval, ["Target", "Scale"], ["Ease"]),
        ["Camera/Frame"] = new(TimeKind.Interval, ["TargetA", "TargetB", "MinScale", "MaxScale", "PaddingUnits"], ["Ease"]),
        ["Camera/Letterbox"] = new(TimeKind.Interval, ["Size"], []),
        ["Camera/Shake"] = new(TimeKind.Duration, ["Strength"], []),
        ["Screen/Fade"] = new(TimeKind.Interval, ["ColorID", "Strength"], []),
        ["Screen/Tint"] = new(TimeKind.Interval, ["ColorID", "Strength"], ["MaskID"]),
        ["Screen/InkSpread"] = new(TimeKind.Interval, ["MaskID", "Direction"], []),
        ["Screen/Flash"] = new(TimeKind.Duration, ["ColorID", "Strength"], []),
        ["Vfx"] = new(TimeKind.Duration, ["VfxID", "Target", "Follow"], []),
        ["Sound"] = new(TimeKind.Instant, ["SoundID"], []),
        ["Text"] = new(TimeKind.Duration, ["TextID"], []),
    };
    private static readonly string[] _actionTypes = ["Camera", "Screen"];
    private static readonly string[] _overlayBlocked = ["Camera/Focus", "Camera/Zoom", "Camera/Frame", "Camera/Letterbox"];
    private static readonly string[] _rootFields = ["_note", "SequenceID", "CanSkip", "Tracks"];
    private static readonly string[] _targets = ["Source", "Player"];
    private static readonly string[] _eases = ["Linear", "In", "Out", "InOut"];
    private static readonly string[] _directions = ["EdgeToCenter", "BottomToTop"];
    // 사건 종류별 SourceID가 가리키는 표입니다(설계 4.4). null은 SourceID 0만 허용합니다. 새 종류는 B1과 이 표를 함께 늘립니다.
    private static readonly Dictionary<string, string?> _sourceTables = new(StringComparer.Ordinal)
    {
        ["BLOOD_MEMORY_READ"] = "BloodMemory", ["AREA_ENTERED"] = "AreaRule", ["CHOICE_SELECTED"] = "DialogueChoice",
        ["UNIT_DEFEATED"] = "UnitStat", ["UNIT_EXECUTED"] = "UnitStat", ["BOSS_ENCOUNTER_STARTED"] = "UnitStat",
        ["BOSS_PHASE_CHANGED"] = "BossState", ["PLAYER_DIED"] = null, ["PLAYER_LANDED_HARD"] = null,
        ["SHRINE_REST"] = null, ["GATE_OPENED"] = null,
    };

    protected override JsonAssetValidation Prepare(string sourceFolder, ProjectData data)
    {
        Action<string, int, string> reference = References(data, "UnitStat", "BossState", "BloodMemory", "AreaRule", "DialogueChoice",
            "PresentationVfx", "PresentationColor", "PresentationMask", "Sound", "Language");
        Dictionary<int, HashSet<string>> modes = ReadCues(data, reference);
        int[] seenTargets = ReadSeenTargets(data);
        return new((value, file) => ValidateSequence(value, file, sourceFolder, modes, reference), files =>
        {
            var supplied = files.Select(file => Path.GetFileNameWithoutExtension(file.RelativePath)).ToHashSet(StringComparer.Ordinal);
            int[] missing = modes.Keys.Where(id => !supplied.Contains(id.ToString())).Order().ToArray();
            if (missing.Length > 0)
                throw new InvalidDataException($"PresentationCue가 가리키는 연출 JSON이 없습니다: {string.Join(", ", missing.Select(id => $"presentation/{id}.json"))}");
            int[] unknown = seenTargets.Where(id => !supplied.Contains(id.ToString())).Distinct().Order().ToArray();
            if (unknown.Length > 0)
                throw new InvalidDataException($"Condition {SeenCondition}의 TargetID는 presentation 폴더에 있는 연출 번호여야 합니다: {string.Join(", ", unknown)}");
        });
    }

    // 검사 2·3: 단순·복합 값의 구분과 사건 종류별 SourceID 참조. SequenceID별 PlayMode를 모아 JSON 검사에 넘깁니다.
    private static Dictionary<int, HashSet<string>> ReadCues(ProjectData data, Action<string, int, string> reference)
    {
        var modes = new Dictionary<int, HashSet<string>>();
        TypedTable? cues = data.Tables.SingleOrDefault(table => table.Schema.Name == "PresentationCue");
        if (cues is null) return modes;
        var bosses = data.Tables.SingleOrDefault(table => table.Schema.Name == "UnitStat")?.Rows
            .Where(row => row.Cells.TryGetValue("Type", out var type) && type.Value is "Boss")
            .Select(row => (int)row.Cells["ID"].Value!).ToHashSet() ?? [];
        foreach (TypedRow row in cues.Rows)
        {
            TypedCell idCell = row.Cells["ID"];
            string location = $"{idCell.Source.File} / {idCell.Source.Sheet} / 행 {row.SourceRow}";
            int sequence = Number(row, "SequenceID", location);
            int vfx = Number(row, "VfxID", location), sound = Number(row, "SoundID", location);
            int shake = Number(row, "ShakeStrength", location) + Number(row, "ShakeMs", location);
            string mode = Word(row, "PlayMode", location);
            if (sequence > 0 && (vfx != 0 || sound != 0 || shake != 0))
                throw new InvalidDataException($"{location}: 복합 연출(SequenceID {sequence})에는 VfxID·SoundID·ShakeStrength·ShakeMs를 0으로 두어야 합니다. 효과는 presentation/{sequence}.json에 적어 주세요.");
            if (sequence == 0 && vfx == 0 && sound == 0 && shake == 0)
                throw new InvalidDataException($"{location}: 단순 연출(SequenceID 0)에는 VfxID·SoundID·흔들림 중 하나 이상이 필요합니다.");
            if (sequence > 0 && (sequence < FirstSequenceID || sequence > LastSequenceID))
                throw new InvalidDataException($"{location}: SequenceID는 {FirstSequenceID}~{LastSequenceID}이어야 합니다: {sequence}");
            string kind = Word(row, "SourceKind", location);
            int source = Number(row, "SourceID", location);
            if (!_sourceTables.TryGetValue(kind, out string? table))
                throw new InvalidDataException($"{location}: 사건 종류 {kind}의 SourceID 대상 표가 배포 도구에 정해지지 않았습니다. PresentationJsonRule의 사건 표를 함께 갱신해 주세요.");
            if (source != 0)
            {
                if (table is null) throw new InvalidDataException($"{location}: {kind}의 SourceID는 0만 쓸 수 있습니다: {source}");
                reference(table, source, location);
                if (kind == "BOSS_ENCOUNTER_STARTED" && !bosses.Contains(source))
                    throw new InvalidDataException($"{location}: BOSS_ENCOUNTER_STARTED의 SourceID는 UnitStat에서 Type이 Boss인 번호여야 합니다: {source}");
            }
            if (sequence > 0)
            {
                if (!modes.TryGetValue(sequence, out var used)) modes.Add(sequence, used = new HashSet<string>(StringComparer.Ordinal));
                used.Add(mode);
            }
        }
        return modes;
    }

    private static int[] ReadSeenTargets(ProjectData data) => data.Tables.SingleOrDefault(table => table.Schema.Name == "Condition")?.Rows
        .Where(row => row.Cells.TryGetValue("Type", out var type) && type.Value is SeenCondition)
        .Select(row => (int)row.Cells["TargetID"].Value!).ToArray() ?? [];

    // 검사 4~6: JSON 필드·값·참조·길이, 시트와의 짝, PlayMode별 제한.
    private static void ValidateSequence(JsonElement value, string file, string sourceFolder, Dictionary<int, HashSet<string>> modes,
        Action<string, int, string> reference)
    {
        OnlyFields(value, _rootFields, file);
        int id = Integer(value, "SequenceID", FirstSequenceID, LastSequenceID, file);
        if (Path.GetRelativePath(sourceFolder, file).Replace('\\', '/') != $"{id}.json")
            throw new InvalidDataException($"연출 JSON 파일 이름과 SequenceID가 다릅니다(presentation/{id}.json이어야 함): {file}");
        if (!modes.TryGetValue(id, out var used))
            throw new InvalidDataException($"PresentationCue가 사용하지 않는 연출 JSON입니다: presentation/{id}.json");
        bool canSkip = Boolean(value, "CanSkip", file);
        JsonElement tracks = Rows(value, "Tracks", file);
        if (tracks.GetArrayLength() == 0) throw new InvalidDataException($"연출 Tracks에 트랙이 하나 이상 필요합니다: {file}");
        bool overlay = used.Contains(Overlay);
        if (overlay && canSkip)
            throw new InvalidDataException($"OVERLAY 연출은 조작이 잠기지 않아 CanSkip이 false여야 합니다: {file}");
        long length = 0;
        int index = 0;
        foreach (JsonElement track in tracks.EnumerateArray())
        {
            string location = $"{file} / Tracks {++index}";
            string key = TrackKey(track, location);
            if (overlay && _overlayBlocked.Contains(key, StringComparer.Ordinal))
                throw new InvalidDataException($"OVERLAY 연출에는 {key.Replace('/', ' ')}를 쓸 수 없습니다. LOCKED로 바꾸거나 트랙을 빼 주세요: {location}");
            length = Math.Max(length, TrackEnd(track, key, location, reference));
        }
        int limit = overlay ? OverlayMaxMs : LockedMaxMs;
        if (length > limit)
            throw new InvalidDataException($"{(overlay ? Overlay : Locked)} 연출 전체 길이는 {limit}ms 이하여야 합니다(현재 {length}ms): {file}");
    }

    private static string TrackKey(JsonElement track, string location)
    {
        string type = Text(track, "Type", location);
        string key = _actionTypes.Contains(type, StringComparer.Ordinal) ? $"{type}/{Text(track, "Action", location)}" : type;
        if (!_shapes.ContainsKey(key))
            throw new InvalidDataException($"쓸 수 없는 트랙입니다: {key.Replace('/', ' ')}. 사용할 수 있는 트랙: {string.Join(", ", _shapes.Keys.Select(name => name.Replace('/', ' ')))}: {location}");
        return key;
    }

    private static long TrackEnd(JsonElement track, string key, string location, Action<string, int, string> reference)
    {
        TrackShape shape = _shapes[key];
        string[] times = shape.Time switch
        {
            TimeKind.Interval => ["InMs", "HoldMs", "OutMs"],
            TimeKind.Duration => ["DurationMs"],
            _ => [],
        };
        var allowed = new List<string> { "Type", "StartMs" };
        if (key.Contains('/')) allowed.Add("Action");
        allowed.AddRange(times); allowed.AddRange(shape.Required); allowed.AddRange(shape.Optional);
        OnlyFields(track, allowed, location);
        long end = Integer(track, "StartMs", 0, location);
        if (shape.Time == TimeKind.Interval)
        {
            long span = times.Sum(field => (long)Integer(track, field, 0, location));
            if (span < 1) throw new InvalidDataException($"InMs·HoldMs·OutMs의 합은 1 이상이어야 합니다: {location}");
            end += span;
        }
        else if (shape.Time == TimeKind.Duration) end += Integer(track, "DurationMs", 1, location);
        foreach (string field in shape.Required) ValidateField(track, key, field, location, reference);
        foreach (string field in shape.Optional.Where(field => track.TryGetProperty(field, out _)))
            ValidateField(track, key, field, location, reference);
        if (key == "Camera/Frame" && Integer(track, "MinScale", 0, location) > Integer(track, "MaxScale", 0, location))
            throw new InvalidDataException($"MinScale은 MaxScale 이하여야 합니다: {location}");
        return end;
    }

    private static void ValidateField(JsonElement track, string key, string field, string location, Action<string, int, string> reference)
    {
        switch (field)
        {
            case "Target" or "TargetA" or "TargetB": Choice(track, field, _targets, location); break;
            case "Ease": Choice(track, field, _eases, location); break;
            case "Direction": Choice(track, field, _directions, location); break;
            case "Scale" or "MinScale" or "MaxScale": Integer(track, field, 5000, 20000, location); break;
            case "Size": Integer(track, field, 1, 3000, location); break;
            case "PaddingUnits": Integer(track, field, 0, location); break;
            case "Strength" when key == "Camera/Shake": Integer(track, field, 1, 35, location); break;
            case "Strength": Integer(track, field, 1, 10000, location); break;
            case "Follow": Boolean(track, field, location); break;
            case "MaskID" when key == "Screen/Tint":
                int mask = Integer(track, field, 0, location);
                if (mask != 0) reference("PresentationMask", mask, location);
                break;
            case "MaskID": reference("PresentationMask", Integer(track, field, 1, location), location); break;
            case "ColorID": reference("PresentationColor", Integer(track, field, 1, location), location); break;
            case "VfxID": reference("PresentationVfx", Integer(track, field, 1, location), location); break;
            case "SoundID": reference("Sound", Integer(track, field, 1, location), location); break;
            case "TextID": reference("Language", Integer(track, field, 1, location), location); break;
            default: throw new InvalidDataException($"연출 트랙 값 검사가 정해지지 않았습니다: {field}: {location}");
        }
    }

    private static int Number(TypedRow row, string field, string location) =>
        row.Cells.TryGetValue(field, out var cell) && cell.Value is int value ? value
            : throw new InvalidDataException($"{location} / {field}에 정수 값이 필요합니다.");

    private static string Word(TypedRow row, string field, string location) =>
        row.Cells.TryGetValue(field, out var cell) && cell.Value is string value ? value
            : throw new InvalidDataException($"{location} / {field}에 문자열 값이 필요합니다.");
}
