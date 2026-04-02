namespace Vcd.Equipment.History;

/// <summary>One row of 2 s lamination / chamber telemetry.</summary>
public sealed record LaminationSampleRecord(
  DateTimeOffset Utc,
  double ChamberKpa,
  bool VacPumpRunning,
  bool LowStageVacSensor,
  bool HighStageVacSensor,
  int? RecipeId);
