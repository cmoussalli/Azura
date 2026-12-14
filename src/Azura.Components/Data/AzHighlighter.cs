using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Azura.Components;

/// <summary>A small line-based syntax highlighter for the code viewer (JSON, C#/JS-like, markup).</summary>
public static partial class AzHighlighter
{
    [GeneratedRegex("""(?<key>"(?:\\.|[^"\\])*")(?=\s*:)|(?<str>"(?:\\.|[^"\\])*")|(?<kw>\b(?:true|false|null)\b)|(?<num>-?\b\d+(?:\.\d+)?(?:[eE][+-]?\d+)?\b)""")]
    private static partial Regex Json();

    [GeneratedRegex("""(?<com>//.*$|/\*.*?\*/)|(?<str>@?\$?"(?:\\.|""|[^"\\])*"|'(?:\\.|[^'\\])*')|(?<kw>\b(?:abstract|as|async|await|base|bool|break|case|catch|class|const|continue|default|do|double|else|enum|event|false|finally|for|foreach|function|get|if|in|int|interface|internal|is|let|namespace|new|null|object|out|override|private|protected|public|readonly|record|ref|return|sealed|set|static|string|struct|switch|this|throw|true|try|typeof|using|var|virtual|void|while|builder|services)\b)|(?<num>\b\d+(?:\.\d+)?[fdmL]?\b)""")]
    private static partial Regex CLike();

    [GeneratedRegex("""(?<com><!--.*?-->|@\*.*?\*@)|(?<tag></?[A-Za-z][\w:.-]*|/?>)|(?<str>"[^"]*"|'[^']*')|(?<attr>@?[A-Za-z_][\w:.-]*(?==))|(?<kw>@(?:code|page|inject|using|if|else|foreach|for|bind|ref|onclick|attributes|typeparam|inherits|implements|rendermode)\b)""")]
    private static partial Regex Markup();

    /// <summary>Returns HTML for one line of code with <c>az-tok-*</c> spans.</summary>
    public static string Highlight(string line, string? language)
    {
        var regex = language?.ToLowerInvariant() switch
        {
            "json" => Json(),
            "csharp" or "cs" or "c#" or "js" or "javascript" or "ts" or "typescript" => CLike(),
            "html" or "razor" or "xml" or "cshtml" or "markup" => Markup(),
            _ => null
        };
        if (regex is null) return WebUtility.HtmlEncode(line);
        var sb = new StringBuilder();
        var last = 0;
        foreach (Match m in regex.Matches(line))
        {
            if (m.Index > last) sb.Append(WebUtility.HtmlEncode(line[last..m.Index]));
            var kind = m.Groups["key"].Success ? "key" : m.Groups["str"].Success ? "str" : m.Groups["kw"].Success ? "kw" : m.Groups["num"].Success ? "num"
                : m.Groups["com"].Success ? "com" : m.Groups["tag"].Success ? "tag" : "attr";
            sb.Append("<span class=\"az-tok-").Append(kind).Append("\">").Append(WebUtility.HtmlEncode(m.Value)).Append("</span>");
            last = m.Index + m.Length;
        }
        if (last < line.Length) sb.Append(WebUtility.HtmlEncode(line[last..]));
        return sb.ToString();
    }
}
