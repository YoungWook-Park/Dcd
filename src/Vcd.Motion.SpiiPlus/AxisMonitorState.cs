namespace Vcd.Motion.SpiiPlus;

/// <summary>HMI axis status snapshot (buffer 9 / monitoring task is expected to refresh controller-side state).</summary>
public readonly record struct AxisMonitorState(
    bool AtHome,
    bool IsMoving,
    bool Fault,
    bool PlusLimit,
    bool MinusLimit);
