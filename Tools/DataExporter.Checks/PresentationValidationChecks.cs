using DataSheet.Export;
using System.Text.Json.Nodes;

// 연출 데이터 설계 8장의 회귀 검사입니다. 실제 원본을 임시 폴더에 복사해 바꿔 가며 확인하고 원본은 바꾸지 않습니다.
internal static class PresentationValidationChecks
{
    public static void Run(ProjectData data, Action<bool, string> check, Action<Action, string> fails, TemporaryWorkspace workspace)
    {
        string root = workspace.Folder("PresentationSource");
        string folder = Directory.CreateDirectory(Path.Combine(root, "presentation")).FullName;
        foreach (string file in Directory.EnumerateFiles("presentation", "*.json"))
            File.Copy(file, Path.Combine(folder, Path.GetFileName(file)));
        var rule = new PresentationJsonRule();
        IReadOnlyList<OutputFile> Collect(ProjectData? source = null) => rule.Collect(root, workspace.Folder("PresentationSnapshot"), source ?? data);
        var files = Collect();
        check(files.Count == Directory.EnumerateFiles(folder, "*.json").Count() && files.All(file =>
            file.RelativePath.StartsWith(OutputCatalog.PresentationFolder + "/", StringComparison.Ordinal) && OutputCatalog.IsOwnedPath(file.RelativePath)),
            "연출 JSON 전체 수집·배포 경로 누락");
        check(JsonAssetRule.Discover(typeof(JsonAssetRule).Assembly).Count(value => value.SourceFolder == "presentation") == 1, "연출 JSON 검사 규칙 자동 발견 실패");

        // JSON 한 파일을 바꿔 검사한 뒤 원래대로 되돌립니다.
        void Json(int id, Action<JsonNode> change, bool pass, string message)
        {
            string path = Path.Combine(folder, $"{id}.json");
            string original = File.ReadAllText(path);
            JsonNode value = JsonNode.Parse(original)!;
            change(value);
            File.WriteAllText(path, value.ToJsonString());
            try
            {
                if (pass) check(Collect().Count == files.Count, message);
                else fails(() => Collect(), message);
            }
            finally { File.WriteAllText(path, original); }
        }
        JsonArray Tracks(JsonNode value) => value["Tracks"]!.AsArray();
        JsonNode Track(string json) => JsonNode.Parse(json)!;

        // 맨 위 칸·CanSkip
        Json(50003, value => value.AsObject().Remove("CanSkip"), false, "CanSkip 누락 허용");
        Json(50003, value => value["CanSkip"] = "true", false, "CanSkip 문자 값 허용");
        Json(50002, value => value["CanSkip"] = true, false, "OVERLAY 연출의 CanSkip true 허용");
        Json(50003, value => value["Memo"] = "x", false, "모르는 맨 위 필드 허용");
        Json(50003, value => value["SequenceID"] = 50004, false, "파일 이름과 SequenceID 불일치 허용");
        Json(50003, value => Tracks(value).Clear(), false, "트랙 0개 허용");
        // 길이 상한: 50002는 667 + 1500 + 500 = 2667ms
        Json(50002, value => Tracks(value)[0]!["HoldMs"] = 1834, false, "OVERLAY 3001ms 허용");
        Json(50002, value => Tracks(value)[0]!["HoldMs"] = 1833, true, "OVERLAY 3000ms 거부");
        Json(50003, value => Tracks(value).Add(Track("{\"Type\":\"Camera\",\"Action\":\"Shake\",\"StartMs\":15000,\"DurationMs\":1,\"Strength\":6}")), false, "LOCKED 15001ms 허용");
        Json(50003, value => Tracks(value).Add(Track("{\"Type\":\"Camera\",\"Action\":\"Shake\",\"StartMs\":14999,\"DurationMs\":1,\"Strength\":6}")), true, "LOCKED 15000ms 거부");
        // 필드 이름·종류·숫자 형식
        Json(50003, value => { Tracks(value)[1]!.AsObject().Remove("HoldMs"); Tracks(value)[1]!["HoldMS"] = 1600; }, false, "필드 이름 오타 허용");
        Json(50003, value => Tracks(value)[0]!["Type"] = "Cam", false, "모르는 Type 허용");
        Json(50003, value => Tracks(value)[0]!["Action"] = "Pan", false, "모르는 Action 허용");
        Json(50003, value => Tracks(value)[0]!["StartMs"] = 1.5, false, "소수 허용");
        Json(50003, value => Tracks(value)[0]!["StartMs"] = "600", false, "문자 숫자 허용");
        Json(50003, value => { Tracks(value)[0]!["InMs"] = 0; Tracks(value)[0]!["HoldMs"] = 0; Tracks(value)[0]!["OutMs"] = 0; }, false, "구간 합계 0 허용");
        Json(50003, value => Tracks(value).Add(Track("{\"Type\":\"Sound\",\"Action\":\"Play\",\"StartMs\":0,\"SoundID\":3062}")), false, "Action 없는 트랙의 Action 허용");
        // 값 범위
        foreach (var (scale, pass) in new[] { (4999, false), (5000, true), (20000, true), (20001, false) })
            Json(50003, value => Tracks(value).Add(Track($"{{\"Type\":\"Camera\",\"Action\":\"Zoom\",\"StartMs\":0,\"InMs\":100,\"HoldMs\":100,\"OutMs\":100,\"Target\":\"Source\",\"Scale\":{scale}}}")), pass, $"Scale {scale} 판정 오류");
        Json(50003, value => Tracks(value)[0]!["Size"] = 3001, false, "Letterbox Size 3001 허용");
        Json(50003, value => Tracks(value)[3]!["Strength"] = 36, false, "흔들림 36 허용");
        Json(50003, value => Tracks(value)[3]!["Strength"] = 35, true, "흔들림 35 거부");
        Json(50003, value => Tracks(value).Add(Track("{\"Type\":\"Camera\",\"Action\":\"Frame\",\"StartMs\":0,\"InMs\":100,\"HoldMs\":0,\"OutMs\":0,\"TargetA\":\"Source\",\"TargetB\":\"Player\",\"MinScale\":12000,\"MaxScale\":11000,\"PaddingUnits\":0}")), false, "MinScale > MaxScale 허용");
        Json(50003, value => Tracks(value)[1]!["Target"] = "Boss", false, "모르는 Target 허용");
        Json(50007, value => Tracks(value)[0]!["Strength"] = 10001, false, "화면 효과 세기 10001 허용");
        // 번호 표·소리·문구 참조
        Json(50007, value => Tracks(value)[0]!["ColorID"] = 56999, false, "번호 표에 없는 ColorID 허용");
        Json(50003, value => Tracks(value)[4]!["TextID"] = int.MaxValue, false, "Language에 없는 TextID 허용");
        Json(50003, value => Tracks(value)[4]!.AsObject().Remove("TextID"), false, "Text 트랙의 TextID 누락 허용");
        Json(50003, value => Tracks(value)[2]!["SoundID"] = 1, false, "Sound 표에 없는 SoundID 허용");
        Json(50001, value => Tracks(value)[2]!["MaskID"] = 57999, false, "번호 표에 없는 MaskID 허용");
        Json(50001, value => Tracks(value)[2]!["MaskID"] = 0, true, "Tint MaskID 0(화면 전체) 거부");
        Json(50003, value => Tracks(value).Add(Track("{\"Type\":\"Vfx\",\"StartMs\":0,\"DurationMs\":100,\"VfxID\":55999,\"Target\":\"Source\",\"Follow\":false}")), false, "번호 표에 없는 VfxID 허용");
        // OVERLAY에서 쓸 수 없는 카메라 동작
        foreach (string action in new[] { "Focus", "Zoom", "Frame", "Letterbox" })
            Json(50002, value => Tracks(value).Add(Track($"{{\"Type\":\"Camera\",\"Action\":\"{action}\",\"StartMs\":0,\"InMs\":10,\"HoldMs\":0,\"OutMs\":0,\"Target\":\"Source\",\"Scale\":10000,\"Size\":1000,\"TargetA\":\"Source\",\"TargetB\":\"Player\",\"MinScale\":10000,\"MaxScale\":10000,\"PaddingUnits\":0}}")), false, $"OVERLAY {action} 허용");

        // 시트와 JSON의 짝
        File.WriteAllText(Path.Combine(folder, "50999.json"), "{\"SequenceID\":50999,\"CanSkip\":false,\"Tracks\":[{\"Type\":\"Sound\",\"StartMs\":0,\"SoundID\":3062}]}");
        fails(() => Collect(), "PresentationCue가 쓰지 않는 JSON 허용");
        File.Delete(Path.Combine(folder, "50999.json"));
        string last = Path.Combine(folder, "50008.json"), kept = File.ReadAllText(last);
        File.Delete(last);
        fails(() => Collect(), "PresentationCue가 가리키는 JSON 누락 허용");
        File.WriteAllText(last, kept);

        // 시트 값(검사 2·3)과 "이미 봄" 대상
        TypedTable cues = data.Tables.Single(table => table.Schema.Name == "PresentationCue");
        ProjectData Cue(int id, params (string Column, object Value)[] changes) => Replace(data, "PresentationCue", row =>
            (int)row.Cells["ID"].Value! == id ? Set(row, changes) : row);
        fails(() => Collect(Cue(83002, ("SoundID", 3062))), "복합 행의 SoundID 허용");
        fails(() => Collect(Cue(83002, ("ShakeStrength", 6), ("ShakeMs", 100))), "복합 행의 흔들림 허용");
        fails(() => Collect(Cue(83003, ("ShakeStrength", 0), ("ShakeMs", 0))), "빈 단순 행 허용");
        fails(() => Collect(Cue(83010, ("SourceID", 1006))), "PLAYER_DIED의 SourceID 허용");
        fails(() => Collect(Cue(83006, ("SourceID", 1002))), "보스가 아닌 보스 등장 SourceID 허용");
        fails(() => Collect(Cue(83008, ("SourceID", 999999))), "없는 BossState SourceID 허용");
        fails(() => Collect(Cue(83002, ("SequenceID", 49999))), "대역 밖 SequenceID 허용");
        fails(() => Collect(Cue(83004, ("SourceKind", "UNKNOWN_KIND"))), "대상 표가 정해지지 않은 사건 종류 허용");
        // 착지(OVERLAY)가 보스 등장 JSON(LOCKED용, 띠·비추기·CanSkip true)을 함께 쓰면 OVERLAY 제한으로 막아야 합니다.
        fails(() => Collect(Cue(83003, ("SequenceID", 50003), ("ShakeStrength", 0), ("ShakeMs", 0))), "같은 JSON을 OVERLAY·LOCKED가 함께 쓰는 경우의 OVERLAY 제한 누락");
        check(Collect(Cue(83002, ("PlayMode", "LOCKED"))).Count == files.Count, "LOCKED로 바꾼 처치 B안 거부");
        ProjectData seen = Replace(data, "Condition", row => (string?)row.Cells["Type"].Value == PresentationJsonRule.SeenCondition ? Set(row, ("TargetID", 50999)) : row);
        fails(() => Collect(seen), "없는 연출 번호를 가리키는 PRESENTATION_SEEN 허용");
        check(cues.Rows.Count > 0, "연출 행 검사 대상 없음");

        // 배포 경로와 에셋 파일(검사 7)
        string client = workspace.Folder("PresentationClient");
        Directory.CreateDirectory(Path.Combine(client, "Assets")); Directory.CreateDirectory(Path.Combine(client, "ProjectSettings"));
        File.WriteAllText(Path.Combine(client, "ProjectSettings", "ProjectVersion.txt"), "검사 자료");
        new DeploymentService().Deploy(files, client, workspace);
        check(files.All(file => File.Exists(Path.Combine(client, file.RelativePath))), "연출 JSON 배포 누락");
        var assets = new PresentationAssetValidator();
        int[] used = [3012, 3013, 3015, 3023, 3043, 3062, 3066];
        TypedTable sounds = data.Tables.Single(table => table.Schema.Name == "Sound");
        string Address(int id) => (string)sounds.Rows.Single(row => (int)row.Cells["ID"].Value! == id).Cells["Address"].Value!;
        void Audio(int id, string extension, bool meta)
        {
            string path = Path.Combine(client, Address(id) + extension);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "음원");
            if (meta) File.WriteAllText(path + ".meta", "메타");
        }
        fails(() => assets.Validate(data, client, files), "연출 소리 파일 누락 허용");
        foreach (int id in used) Audio(id, ".wav", meta: true);
        assets.Validate(data, client, files); check(true, "연출 소리 파일 확인");
        File.Delete(Path.Combine(client, Address(3062) + ".wav.meta"));
        fails(() => assets.Validate(data, client, files), "소리 .meta 누락 허용");
        Audio(3062, ".wav", meta: true); Audio(3062, ".ogg", meta: true);
        fails(() => assets.Validate(data, client, files), "같은 이름의 소리 파일 둘 허용");
        File.Delete(Path.Combine(client, Address(3062) + ".ogg"));
        string wave = Path.Combine(client, Address(3066) + ".wav");
        File.Move(wave, Path.Combine(Path.GetDirectoryName(wave)!, Path.GetFileName(wave).ToUpperInvariant()));
        fails(() => assets.Validate(data, client, files), "대소문자가 다른 소리 파일 허용");
        File.Delete(Path.Combine(Path.GetDirectoryName(wave)!, Path.GetFileName(wave).ToUpperInvariant()));
        Audio(3066, ".wav", meta: true);
        ProjectData withVfx = Add(data, "PresentationVfx", ("ID", 55001), ("Asset", "TempDust"));
        fails(() => assets.Validate(withVfx, client, files), "번호 표 효과 프리팹 누락 허용");
        string prefab = Path.Combine(client, PresentationAssetValidator.EffectFolder, "TempDust.prefab");
        Directory.CreateDirectory(Path.GetDirectoryName(prefab)!); File.WriteAllText(prefab, "프리팹"); File.WriteAllText(prefab + ".meta", "메타");
        assets.Validate(withVfx, client, files); check(true, "번호 표 효과 프리팹 확인");
        ProjectData withMask = Add(data, "PresentationMask", ("ID", 57001), ("Asset", "BloodSplatter"));
        fails(() => assets.Validate(withMask, client, files), "번호 표 마스크 그림 누락 허용");
    }

    private static ProjectData Replace(ProjectData data, string table, Func<TypedRow, TypedRow> change) => data with
    {
        Tables = data.Tables.Select(value => value.Schema.Name == table ? value with { Rows = value.Rows.Select(change).ToArray() } : value).ToArray()
    };

    private static TypedRow Set(TypedRow row, params (string Column, object Value)[] changes) => row with
    {
        Cells = row.Cells.ToDictionary(pair => pair.Key, pair => changes.Any(change => change.Column == pair.Key)
            ? pair.Value with { Value = changes.First(change => change.Column == pair.Key).Value } : pair.Value)
    };

    private static ProjectData Add(ProjectData data, string table, params (string Column, object Value)[] values) => data with
    {
        Tables = data.Tables.Select(value => value.Schema.Name != table ? value : value with
        {
            Rows = value.Rows.Append(new TypedRow(7, value.Schema.Columns.ToDictionary(column => column.Name, column =>
                new TypedCell(column, values.Single(item => item.Column == column.Name).Value, new SourceLocation("검사", table, "A7"))))).ToArray()
        }).ToArray()
    };
}
