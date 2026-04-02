namespace Vcd.Equipment.Logging.Tests;

public class CsvRfc4180Tests
{
  [Theory]
  [InlineData("plain", "plain")]
  [InlineData("a,b", "\"a,b\"")]
  [InlineData("say \"hi\"", "\"say \"\"hi\"\"\"")]
  [InlineData("line1\nline2", "\"line1\nline2\"")]
  public void EscapeField_matches_rfc4180(string input, string expected) =>
      Assert.Equal(expected, CsvRfc4180.EscapeField(input));
}
