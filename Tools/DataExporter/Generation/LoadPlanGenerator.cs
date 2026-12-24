using System.Text;

namespace DataSheet.Export;

// 시트의 형식·상속·묶음 규칙으로 초기화 순서를 구성합니다.
public sealed class LoadPlanGenerator
{
    public string Generate(ProjectData data, string folder, IReadOnlyList<OutputFile>? jsonFiles = null)
    {
        OutputFile[] shrineFiles = jsonFiles?.Where(file => file.RelativePath.StartsWith(OutputCatalog.ShrineFolder + "/", StringComparison.Ordinal)).ToArray() ?? [];
        OutputFile[] galimgilFiles = jsonFiles?.Where(file => file.RelativePath.StartsWith(OutputCatalog.GalimgilFolder + "/", StringComparison.Ordinal)).ToArray() ?? [];
        OutputFile[] presentationFiles = jsonFiles?.Where(file => file.RelativePath.StartsWith(OutputCatalog.PresentationFolder + "/", StringComparison.Ordinal))
            .OrderBy(file => file.RelativePath, StringComparer.Ordinal).ToArray() ?? [];
        var code = new StringBuilder("// 시트 규칙에서 자동 생성한 로딩 계획입니다. 직접 수정하지 마세요.\nusing System.Threading;\nusing System.Threading.Tasks;\nusing HumanGhost.Data.Definitions;\nusing HumanGhost.Data.Storage;\n\nnamespace HumanGhost.Data.Infrastructure\n{\n    internal static class GeneratedDataLoadPlan\n    {\n");
        foreach (OutputFormat format in new[] { OutputFormat.Csv, OutputFormat.Json })
        {
            string phase = format == OutputFormat.Csv ? "Csv" : "Json";
            code.Append($"        public static async Task<DataCatalog> Load{phase}Async(BootstrapTableLoader loader, DataCatalog catalog, CancellationToken token)\n        {{\n");
            if (format == OutputFormat.Json) code.Append("            var reader = new HumanGhost.Data.Mapping.JsonTableReader();\n");
            foreach (TypedTable table in data.Tables.Where(table => table.Schema.Format == format)
                .OrderBy(table => Rank(data.Instructions[table.Schema.Name])).ThenBy(table => table.Schema.Name, StringComparer.Ordinal))
            {
                SheetInstructions instruction = data.Instructions[table.Schema.Name];
                string name = table.Schema.Name;
                if (format == OutputFormat.Csv)
                    code.Append($"            await loader.LoadCsvAsync<{name}>(catalog, row => row.ID, token);\n");
                else if (table.Schema.JsonGroupColumn is string group)
                {
                    ColumnSchema key = table.Schema.Columns.Single(column => column.Name == group);
                    if (key.Type != FieldType.Integer || key.Optional) throw new InvalidDataException($"{name}: 그룹 식별자는 필수 정수 컬럼이어야 합니다.");
                    if (instruction.AggregateName is string aggregate)
                        code.Append($"            await loader.LoadCharactersAsync<{name}, {aggregate}>(catalog, (common, states) => new {aggregate}(common, states), row => row.ID, token, \"{group}\");\n");
                    else code.Append($"            await loader.LoadGroupsAsync<{name}>(catalog, token, \"{group}\");\n");
                }
                else code.Append($"            await loader.LoadJsonAsync(catalog, \"{name}\", reader.Read<{name}>, row => row.ID, token);\n");
            }
            if (format == OutputFormat.Json && shrineFiles.Length > 0)
            {
                code.Append("            var shrineReader = new HumanGhost.Data.Mapping.ShrineDefinitionReader();\n");
                code.Append("            var shrineLevel = await loader.ReadJsonAsync(\"shrine_level\", shrineReader.ReadLevel, token);\n");
                code.Append("            var shrineStats = new System.Collections.Generic.List<ShrineStatDefinition>();\n");
                foreach (OutputFile file in shrineFiles.Where(file => file.RelativePath.StartsWith(OutputCatalog.ShrineFolder + "/stat/", StringComparison.Ordinal)))
                {
                    string name = Path.GetFileNameWithoutExtension(file.RelativePath);
                    code.Append($"            shrineStats.Add(await loader.ReadJsonAsync(\"{name}\", shrineReader.ReadStat, token));\n");
                }
                code.Append("            catalog.RegisterDefinition(new ShrineDefinitions(shrineLevel, shrineStats));\n");
            }
            if (format == OutputFormat.Json && galimgilFiles.Length > 0)
                code.Append("            var galimgilReader = new HumanGhost.Data.Mapping.GalimgilDefinitionReader();\n            catalog.RegisterDefinition(await loader.ReadJsonAsync(\"galimgil_reward\", galimgilReader.Read, token));\n");
            if (format == OutputFormat.Json)
            {
                // 연출 시간표는 파일이 0개여도 빈 표로 등록해, 재생 쪽이 표 유무를 따로 확인하지 않게 합니다.
                // 목록은 파일 수만큼 처음부터 잡아 늘리며 다시 할당하지 않고, 읽기 객체는 초기화가 끝나면 버려집니다.
                code.Append("            var presentationReader = new HumanGhost.Data.Mapping.PresentationSequenceReader();\n");
                code.Append($"            var presentationSequences = new System.Collections.Generic.List<PresentationSequence>({presentationFiles.Length});\n");
                foreach (OutputFile file in presentationFiles)
                    code.Append($"            presentationSequences.Add(await loader.ReadJsonAsync(\"{Path.GetFileNameWithoutExtension(file.RelativePath)}\", presentationReader.Read, token));\n");
                code.Append("            catalog.Register(new DataTable<PresentationSequence>(presentationSequences, row => row.SequenceID));\n");
            }
            code.Append("            await Task.CompletedTask;\n            return catalog;\n        }\n");
        }
        code.Append("    }\n}\n");
        string path = Path.Combine(folder, "GeneratedDataLoadPlan.cs");
        File.WriteAllText(path, code.ToString(), new UTF8Encoding(false));
        return path;
    }

    private static int Rank(SheetInstructions instruction)
        => instruction.BaseName is not null ? 0 : instruction.InheritBase is not null ? 2 : 1;
}
