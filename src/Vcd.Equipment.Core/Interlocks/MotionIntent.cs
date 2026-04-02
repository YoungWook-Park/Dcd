namespace Vcd.Equipment.Core.Interlocks;

/// <summary>PC-side command being checked (SPEC_Interlocks).</summary>
public enum MotionIntentKind
{
  None = 0,
  VacuumPumpRequest = 1,
  ChamberLowerZMove = 2,
  ChamberUpperZMove = 3,
  VentOpen = 4,
}

public readonly record struct MotionIntent(
  MotionIntentKind Kind,
  double TargetMillimeters = 0);
