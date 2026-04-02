using System.Text;

namespace Vcd.Equipment.Logging;

/// <summary>RFC 4180 field escaping for CSV cells.</summary>
public static class CsvRfc4180
{
  private static bool NeedsQuoting(ReadOnlySpan<char> s)
  {
    foreach (char c in s)
    {
      if (c is ',' or '"' or '\r' or '\n')
        return true;
    }

    return false;
  }

  public static string EscapeField(string? value)
  {
    if (string.IsNullOrEmpty(value))
      return string.Empty;

    bool quote = NeedsQuoting(value.AsSpan());
    if (!quote)
      return value;

    var sb = new StringBuilder(value.Length + 2);
    sb.Append('"');
    foreach (char c in value)
    {
      if (c == '"')
        sb.Append("\"\"");
      else
        sb.Append(c);
    }

    sb.Append('"');
    return sb.ToString();
  }

  public static string BuildLine(
      string timestamp,
      string level,
      string blockName,
      string message) =>
      string.Concat(
          EscapeField(timestamp),
          ',',
          EscapeField(level),
          ',',
          EscapeField(blockName),
          ',',
          EscapeField(message));
}
