namespace Sitko.EditorJS.Blocks;

// One EditorJS tool for the JS side: the plugin's global class name, its script and its config,
// serialized as-is instead of built up as a hand-escaped JS string.
public record EditorJSTool(string Key, string ScriptUrl, string ClassName, object Config);
