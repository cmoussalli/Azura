using System.Text;

namespace Azura.Demo.Data;

public static class ShellOutput
{
    public static string Render(int lines)
    {
        var sb = new StringBuilder("Requesting a Cloud Shell... <b>Succeeded.</b>\nConnecting terminal...\n\n");
        for (var i = 1; i < lines; i++)
        {
            sb.Append("<b>avery@azura</b>:~$ azura resource list --output table\n");
            sb.Append($"{"Name",-26}{"Type",-20}{"Location",-16}Status\n");
            foreach (var r in DemoData.Resources.Skip(i * 3).Take(3)) sb.Append($"{r.Name,-26}{r.Type,-20}{r.Location,-16}{r.Status}\n");
            sb.Append('\n');
        }
        return sb.Append("<b>avery@azura</b>:~$ \u258c").ToString();
    }
}
