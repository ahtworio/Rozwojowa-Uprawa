using System.Globalization;
using System.Text.Json;

namespace Rozwojowa_Uprawa.src.Framework
{
    public static class Loc
    {
        private const string DefaultCode = "en";

        private static readonly JsonDocumentOptions JsonOptions = new()
        {
            AllowTrailingCommas = true,
            CommentHandling = JsonCommentHandling.Skip
        };

        private static Dictionary<string, string> fallback = new();
        private static Dictionary<string, string> current = new();
        public static CultureInfo Culture { get; private set; } = CultureInfo.InvariantCulture;

        public static string Code { get; private set; } = DefaultCode;
        public static event EventHandler? Changed;

        private static string Dir =>
            Path.Combine(AppContext.BaseDirectory, "Resources", "languages");

        // ---------- languages ----------

        public static IEnumerable<string> Available()
        {
            var list = new List<string>();
            
            if (Directory.Exists(Dir)) // this is for hiding the template file
            {
                var dirList = Directory.GetDirectories(Dir);
                foreach (var directory in dirList)
                {
                    var name = Path.GetFileName(directory)!;
                    if (!name.StartsWith('_'))
                        list.Add(name);
                }
            }

            if (list.Count == 0) list.Add(DefaultCode); // The picker is never empty.

            return list;
        }

        public static void Load(string code)
        {
            fallback = Read(DefaultCode);
            current = code == DefaultCode ? fallback : Read(code);
            Code = code;
            try { Culture = new CultureInfo(code); }
            catch (CultureNotFoundException) { Culture = CultureInfo.InvariantCulture; }
            Changed?.Invoke(null, EventArgs.Empty);
        }

        public static string NameOf(string code)
        {
            var path = Path.Combine(Dir, code, "meta.json");
            try
            {
                if (File.Exists(path))
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(path), JsonOptions);
                    if (doc.RootElement.ValueKind == JsonValueKind.Object
                        && doc.RootElement.TryGetProperty("name", out var n)
                        && n.ValueKind == JsonValueKind.String
                        && !string.IsNullOrWhiteSpace(n.GetString()))
                        return n.GetString()!;
                }
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine($"Bad meta file {path}: {ex.Message}");
            }
            return code; // no meta, broken meta or empty name: show the folder code
        }

        // ---------- text lookup ----------

        public static bool Has(string key) =>
            current.ContainsKey(key) || fallback.ContainsKey(key);

        // current language -> English -> "!key!". shouldn't break
        public static string Get(string key)
        {
            if (current.TryGetValue(key, out var v)) return v;
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"Missing loc key: {key} ({Code})");
#endif
            return fallback.TryGetValue(key, out v) ? v : $"!{key}!";
        }

        // Tries the translation, then English if the translation's placeholders are broken
        public static string Format(string key, params object[] args)
        {
            foreach (var text in Candidates(key))
            {
                try { return string.Format(Culture, text, args); }
                catch (FormatException) { }
            }
            return Get(key);
        }
        // General date and time in the game language's format (the same one Format uses)
        // Loc.cs
        public static string Date(DateTime value) => value.ToLocalTime().ToString("g", Culture);

        public static string Plural(string key, int n)
        {
            string form = Code switch
            {
                "pl" => n == 1 ? "one"
                      : n % 10 is >= 2 and <= 4 && n % 100 is < 12 or > 14 ? "few"
                      : "many",
                _ => n == 1 ? "one" : "many"
            };

            string[] order = form switch
            {
                "one" => new[] { "one", "many" },
                "few" => new[] { "few", "many", "one" },
                _ => new[] { "many", "one" }
            };
            foreach (var f in order)
                if (Has($"{key}.{f}")) return Format($"{key}.{f}", n);

            return $"!{key}!";
        }

        private static IEnumerable<string> Candidates(string key)
        {
            if (current.TryGetValue(key, out var a)) yield return a;
            if (fallback.TryGetValue(key, out var b)) yield return b;
        }

        // ---------- loading ----------

        private static Dictionary<string, string> Read(string code)
        {
            var result = new Dictionary<string, string>();
            var folder = Path.Combine(Dir, code);
            if (!Directory.Exists(folder)) return result;

            foreach (var file in Directory.GetFiles(folder, "*.json"))
            {
                if (Path.GetFileName(file).Equals("meta.json", StringComparison.OrdinalIgnoreCase))
                    continue; // identity data, not UI text

                try
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(file), JsonOptions);
                    Flatten(doc.RootElement, "", result, file);
                }
                catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
                {
                    System.Diagnostics.Debug.WriteLine($"Bad loc file {file}: {ex.Message}");
                }
            }
            return result;
        }

        private static void Flatten(JsonElement el, string prefix, Dictionary<string, string> into, string file)
        {
            switch (el.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var p in el.EnumerateObject())
                        Flatten(p.Value, prefix.Length == 0 ? p.Name : prefix + "." + p.Name, into, file);
                    break;

                case JsonValueKind.String:
                    var s = el.GetString();
                    if (string.IsNullOrWhiteSpace(s)) break; // empty = untranslated
#if DEBUG
                    if (into.ContainsKey(prefix))
                        System.Diagnostics.Debug.WriteLine($"Duplicate loc key '{prefix}' in {file}");
#endif
                    into[prefix] = s;
                    break;
            }
        }
    }
}