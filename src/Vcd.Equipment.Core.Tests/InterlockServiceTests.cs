using Vcd.Equipment.Core.Interlocks;

namespace Vcd.Equipment.Core.Tests;

public class InterlockServiceTests
{
  private static readonly InterlockService Service = InterlockService.CreateDefault();

  private static EquipmentSnapshot BondedSafeSnapshot() =>
      new(
          EStopOk: true,
          DoorClosed: true,
          AirSupplyOk: true,
          VacPumpRunning: false,
          LowStageVacSensor: true,
          HighStageVacSensor: true,
          LowerAtBond: true,
          UpperAtBond: true,
          LowerAtReady: false,
          UpperAtReady: false,
          AtAtmospheric: false,
          VentValveOpen: false,
          ChamberPressure_kPa_x100: 100,
          UpperChamberZ_mm: null,
          LowerChamberZ_mm: null);

  [Fact]
  public void Pump_blocked_when_not_at_bond()
  {
    var snap = new EquipmentSnapshot(
        EStopOk: true,
        DoorClosed: true,
        AirSupplyOk: true,
        VacPumpRunning: false,
        LowStageVacSensor: true,
        HighStageVacSensor: true,
        LowerAtBond: false,
        UpperAtBond: true,
        LowerAtReady: true,
        UpperAtReady: true,
        AtAtmospheric: true,
        VentValveOpen: false,
        ChamberPressure_kPa_x100: 10_000,
        null,
        null);

    InterlockResult r = Service.Evaluate(
        new MotionIntent(MotionIntentKind.VacuumPumpRequest),
        snap);

    Assert.False(r.IsAllowed);
    Assert.Equal("PumpRequiresBothBond", r.BlockingRuleId);
  }

  [Fact]
  public void Pump_allowed_when_bonded_and_safe()
  {
    InterlockResult r = Service.Evaluate(
        new MotionIntent(MotionIntentKind.VacuumPumpRequest),
        BondedSafeSnapshot());

    Assert.True(r.IsAllowed);
  }

  [Fact]
  public void Lower_Z_blocked_when_upper_past_recipe_limit()
  {
    var snap = BondedSafeSnapshot() with { UpperChamberZ_mm = 300 };
    var limits = new InterlockLimits(UpperBondLimitMm: 250, AtmosphericPressureMin_kPa_x100: 10_000);

    InterlockResult r = Service.Evaluate(
        new MotionIntent(MotionIntentKind.ChamberLowerZMove),
        snap,
        limits);

    Assert.False(r.IsAllowed);
    Assert.Equal("LowerBlockedIfUpperPastBond", r.BlockingRuleId);
  }

  [Fact]
  public void Z_move_blocked_when_not_atmospheric_and_low_pressure()
  {
    var snap = new EquipmentSnapshot(
        EStopOk: true,
        DoorClosed: true,
        AirSupplyOk: true,
        VacPumpRunning: true,
        LowStageVacSensor: true,
        HighStageVacSensor: true,
        LowerAtBond: true,
        UpperAtBond: true,
        LowerAtReady: false,
        UpperAtReady: false,
        AtAtmospheric: false,
        VentValveOpen: false,
        ChamberPressure_kPa_x100: 500,
        null,
        null);

    var limits = new InterlockLimits(
        double.PositiveInfinity,
        AtmosphericPressureMin_kPa_x100: 10_000);

    InterlockResult r = Service.Evaluate(
        new MotionIntent(MotionIntentKind.ChamberLowerZMove),
        snap,
        limits);

    Assert.False(r.IsAllowed);
    Assert.Equal("MoveRequiresAtmosphericOrSafe", r.BlockingRuleId);
  }

  [Fact]
  public void Z_move_allowed_when_atmospheric_even_if_pressure_low()
  {
    var snap = BondedSafeSnapshot() with { AtAtmospheric = true, ChamberPressure_kPa_x100 = 100 };

    var limits = new InterlockLimits(
        double.PositiveInfinity,
        AtmosphericPressureMin_kPa_x100: 10_000);

    InterlockResult r = Service.Evaluate(
        new MotionIntent(MotionIntentKind.ChamberUpperZMove),
        snap,
        limits);

    Assert.True(r.IsAllowed);
  }
}
