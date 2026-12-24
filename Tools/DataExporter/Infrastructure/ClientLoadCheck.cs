using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

namespace DataSheet.Export;

// 배포 후보 연출 시간표를 클라이언트의 실제 읽기 코드로 읽어 봅니다(연출 데이터 설계 5.1의 검사 9).
// 배포 검사를 통과한 JSON을 클라이언트가 읽지 못하는 경우를 배포 전에 막습니다.
public sealed class ClientLoadCheck
{
    private const string _readerType = "HumanGhost.Data.Mapping.PresentationSequenceReader";

    public void Run(byte[] compiledClient, IReadOnlyList<OutputFile> jsonFiles)
    {
        OutputFile[] sequences = jsonFiles.Where(file => file.RelativePath.StartsWith(OutputCatalog.PresentationFolder + "/", StringComparison.Ordinal)).ToArray();
        if (sequences.Length == 0) return;
        // 수명: 검사 한 번만 쓰는 수집 가능한 로드 컨텍스트입니다. 이 메서드가 만들고 finally에서 반드시 Unload합니다.
        var context = new AssemblyLoadContext("연출 시간표 읽기 검사", true);
        try { ReadAll(context, compiledClient, sequences); }
        finally { context.Unload(); }
    }

    // 컨텍스트 안의 형식·객체 참조를 이 메서드 안에만 두어, 돌아온 뒤에는 Unload를 막는 참조가 남지 않게 합니다.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ReadAll(AssemblyLoadContext context, byte[] compiledClient, OutputFile[] sequences)
    {
        using (Stream reference = typeof(GeneratedCodeCompiler).Assembly.GetManifestResourceStream("CompilerReferences.Newtonsoft.Json.dll")!)
            context.LoadFromStream(reference);
        Assembly client;
        using (var image = new MemoryStream(compiledClient, writable: false))
            client = context.LoadFromStream(image);
        Type type = client.GetType(_readerType) ?? throw new InvalidDataException($"클라이언트에 연출 시간표 읽기 코드가 없습니다: {_readerType}");
        object reader = Activator.CreateInstance(type)!;
        MethodInfo read = type.GetMethod("Read")!;
        foreach (OutputFile file in sequences)
        {
            try { read.Invoke(reader, [File.ReadAllText(file.SourcePath)]); }
            catch (TargetInvocationException error)
            {
                throw new InvalidDataException($"클라이언트 읽기 코드가 연출 시간표를 읽지 못했습니다: {file.RelativePath}: {error.InnerException?.Message}");
            }
        }
    }
}
