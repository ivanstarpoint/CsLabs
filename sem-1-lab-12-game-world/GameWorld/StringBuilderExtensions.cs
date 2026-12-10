
using System.Text;

public static class StringBuilderExtensions
{
    public static void AppendGameEvent(
        this StringBuilder builder,
        string message)
    {
        builder.AppendLine(message);
    }
}
