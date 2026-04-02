using Vcd.Equipment.Core;
using Vcd.Plc.Map;

namespace Vcd.Equipment.Core.Tests;

public class EquipmentSnapshotFactoryTests
{
  [Fact]
  public void FromPlcMap_bench_defaults_reflects_safe_di_bits()
  {
    var map = PlcMapState.CreateBenchDefaults();
    EquipmentSnapshot s = EquipmentSnapshotFactory.FromPlcMap(map);

    Assert.True(s.EStopOk);
    Assert.True(s.DoorClosed);
    Assert.True(s.AirSupplyOk);
    Assert.True(s.LowerAtReady);
    Assert.True(s.UpperAtReady);
    Assert.False(s.LowStageVacSensor);
    Assert.False(s.HighStageVacSensor);
    Assert.False(s.LowerAtBond);
    Assert.False(s.UpperAtBond);
    Assert.Equal(PlcSimulator.Atmosphere_kPa_x100, s.ChamberPressure_kPa_x100);
  }
}
