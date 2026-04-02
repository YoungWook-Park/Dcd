namespace Vcd.Motion.SpiiPlus.Tests;

public class StubMotionGatewayJogTests
{
  [Fact]
  public async Task StartJog_then_StopJog_changes_position()
  {
    await using var gw = new StubMotionGateway();
    await gw.ConnectAsync();

    double p0 = await gw.ReadAxisPositionAsync(0);
    await gw.StartJogAsync(0, positive: true, velocity: 100);
    await Task.Delay(120);
    await gw.StopJogAsync(0);
    double p1 = await gw.ReadAxisPositionAsync(0);

    Assert.True(p1 > p0);
  }
}
