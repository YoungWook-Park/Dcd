namespace Vcd.Motion.SpiiPlus;

/// <summary>Velocity / accel profile for absolute moves (maps to PC_ACS_VELOCITY…JERK).</summary>
public readonly record struct AbsoluteMoveProfile(
    double Velocity,
    double Acc,
    double Dec,
    double Jerk);
