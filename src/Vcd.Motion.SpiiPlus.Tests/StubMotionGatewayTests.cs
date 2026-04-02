namespace Vcd.Motion.SpiiPlus.Tests;

public class StubMotionGatewayTests
{
  [Fact]
  public async Task Connect_monitoring_disconnect_lifecycle()
  {
    await using var gw = new StubMotionGateway();
    Assert.False(gw.IsConnected);
    Assert.False(gw.MonitoringActive);

    await gw.ConnectAsync();
    Assert.True(gw.IsConnected);

    await gw.SetMonitoringAsync(true);
    Assert.True(gw.MonitoringActive);

    await gw.SetMonitoringAsync(false);
    Assert.False(gw.MonitoringActive);

    await gw.DisconnectAsync();
    Assert.False(gw.IsConnected); Assert.False(gw.MonitoringActive);
  }

  [Fact]
  public async Task Pulse_home_sets_axis0_home_and_position()
  {
    await using var gw = new StubMotionGateway();
    await gw.ConnectAsync();

    Assert.False(await gw.ReadAxisAtHomeAsync(0));

    await gw.PulseCommandAsync(MotionVariableNames.RdHomeCmd);

    Assert.True(await gw.ReadAxisAtHomeAsync(0));
    Assert.Equal(0, await gw.ReadAxisPositionAsync(0));
  }

  [Fact]
  public async Task Pulse_without_connect_throws()
  {
    await using var gw = new StubMotionGateway();
    await Assert.ThrowsAsync<InvalidOperationException>(() =>
        gw.PulseCommandAsync(MotionVariableNames.RdAbsCmd));
  }

  [Fact]
  public async Task Concurrent_api_calls_complete_without_race()
  {
    await using var gw = new StubMotionGateway();
    Task[] batch =
    [
      gw.ConnectAsync(),
      gw.ConnectAsync(),
    ];
    await Task.WhenAll(batch);
    Assert.True(gw.IsConnected);
  }

  [Fact]
  public async Task WaitUntilAxisHomeAsync_completes_after_home_pulse()
  {
    await using var gw = new StubMotionGateway();
    await gw.ConnectAsync();

    Task wait = gw.WaitUntilAxisHomeAsync(0);
    await Task.Delay(50);
    Assert.False(wait.IsCompleted);
    await gw.PulseCommandAsync(MotionVariableNames.RdHomeCmd);
    await wait;
  }
}
