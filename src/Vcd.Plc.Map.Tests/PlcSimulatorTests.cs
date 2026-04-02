namespace Vcd.Plc.Map.Tests;

public class PlcSimulatorTests
{
  [Fact]
  public void Pump_runs_only_when_request_bond_and_dual_vac_doors()
  {
    var plc = PlcMapState.CreateBenchDefaults();
    var wpf = new PlcMapState();
    PlcMapStateHelpers.SetBit(wpf.BitBytes, PlcBits.DO_ChamberMoveToBond, true);

    var broker = new InMemoryPlcMapBroker(plc);
    broker.ApplyWpfOutputs(wpf);
    broker.Poll();

    Assert.True(PlcMapStateHelpers.GetBit(
        broker.State.BitBytes, PlcBits.DI_LowerChamberAtBond));
    Assert.True(PlcMapStateHelpers.GetBit(
        broker.State.BitBytes, PlcBits.DI_UpperChamberAtBond));

    wpf = new PlcMapState();
    PlcMapStateHelpers.SetBit(wpf.BitBytes, PlcBits.DO_ChamberMoveToBond, true);
    PlcMapStateHelpers.SetBit(wpf.BitBytes, PlcBits.DO_VacPumpRequest, true);
    PlcMapStateHelpers.SetBit(wpf.BitBytes, PlcBits.DO_LowStageVacOn, true);
    PlcMapStateHelpers.SetBit(wpf.BitBytes, PlcBits.DO_HighStageVacOn, true);

    broker.ApplyWpfOutputs(wpf);
    broker.Poll();

    Assert.True(PlcMapStateHelpers.GetBit(
        broker.State.BitBytes, PlcBits.DI_VacPumpRunning));
  }

  [Fact]
  public void Vent_raises_chamber_pressure_toward_atmosphere()
  {
    var plc = PlcMapState.CreateBenchDefaults();
    plc.Words[PlcWords.AI_ChamberPressure_kPa_x100] = 1000;

    var wpf = new PlcMapState();
    PlcMapStateHelpers.SetBit(wpf.BitBytes, PlcBits.DO_VentValveOpen, true);

    var sim = new PlcSimulator();
    PlcMapMerge.CopyWpfOutputs(wpf, plc);
    sim.Step(plc);

    Assert.True(plc.Words[PlcWords.AI_ChamberPressure_kPa_x100] > 1000);
    Assert.True(PlcMapStateHelpers.GetBit(
        plc.BitBytes, PlcBits.DI_VentValveOpenFb));
  }
}
