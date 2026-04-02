namespace Vcd.Motion.SpiiPlus.Tests;

public class MotionCommandsTests
{
  [Fact]
  public async Task JogPress_then_JogRelease_moves_stub_position()
  {
    await using var gw = new StubMotionGateway();
    var commands = new MotionCommands(gw);
    await gw.ConnectAsync();

    double p0 = await gw.ReadAxisPositionAsync(0);
    await commands.JogPressAsync(0, 100, JogDirection.Plus);
    await Task.Delay(120);
    await commands.JogReleaseAsync(0, JogDirection.Plus);
    double p1 = await gw.ReadAxisPositionAsync(0);

    Assert.True(p1 > p0);
  }

  [Fact]
  public async Task MoveAbsoluteAsync_writes_then_pulse_updates_stub_position()
  {
    await using var gw = new StubMotionGateway();
    var commands = new MotionCommands(gw);
    await gw.ConnectAsync();

    var profile = new AbsoluteMoveProfile(50, 10, 10, 10);
    await commands.MoveAbsoluteAsync(0, 123.4, profile);
    Assert.Equal(123.4, await gw.ReadAxisPositionAsync(0));
  }

  [Fact]
  public async Task PulseIndexedCommandAsync_home_sets_axis1_when_configured()
  {
    await using var gw = new StubMotionGateway(new MotionOptions { AxisCount = 4 });
    await gw.ConnectAsync();

    await gw.PulseIndexedCommandAsync(1, MotionVariableNames.RdHomeCmd);
    Assert.True(await gw.ReadAxisAtHomeAsync(1));
    Assert.Equal(0, await gw.ReadAxisPositionAsync(1));
  }
}
