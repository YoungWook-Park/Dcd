using ACS.SPiiPlusNET;

namespace Vcd.Motion.SpiiPlus;

/// <summary>
/// Centralizes SPiiPlus <see cref="Api"/> read/write shapes for global PC→ACS arrays (SPEC §9).
/// </summary>
internal static class SpiiPlusVariableAccess
{
  /// <summary>Writes a full global REAL vector (global memory, not a program buffer).</summary>
  public static void WriteGlobalRealVector(Api api, string variableName, double[] values)
  {
    api.WriteVariable(
        values,
        variableName,
        ProgramBuffer.ACSC_NONE,
        -1,
        -1,
        -1,
        -1);
  }

  /// <summary>Writes a full global INT vector.</summary>
  public static void WriteGlobalIntVector(Api api, string variableName, int[] values)
  {
    api.WriteVariable(
        values,
        variableName,
        ProgramBuffer.ACSC_NONE,
        -1,
        -1,
        -1,
        -1);
  }

  /// <summary>
  /// Best-effort read of a global vector into <paramref name="destination"/> (Activate seed).
  /// Tries whole-array read first, then per-index reads.
  /// </summary>
  public static void TryReadGlobalRealVector(Api api, string variableName, double[] destination)
  {
    ArgumentNullException.ThrowIfNull(destination);
    try
    {
      object? boxed = api.ReadVariable(
          variableName,
          ProgramBuffer.ACSC_NONE,
          -1,
          -1,
          -1,
          -1);
      if (TryCopyDoubles(boxed, destination))
        return;
    }
    catch
    {
    }

    for (int i = 0; i < destination.Length; i++)
    {
      try
      {
        object? boxed = api.ReadVariable(
            variableName,
            ProgramBuffer.ACSC_NONE,
            i,
            -1,
            -1,
            -1);
        if (boxed is double d)
          destination[i] = d;
        else if (boxed is float f)
          destination[i] = f;
        else if (boxed is int iv)
          destination[i] = iv;
      }
      catch
      {
      }
    }
  }

  /// <summary>Best-effort read of a global INT vector into <paramref name="destination"/>.</summary>
  public static void TryReadGlobalIntVector(Api api, string variableName, int[] destination)
  {
    ArgumentNullException.ThrowIfNull(destination);
    try
    {
      object? boxed = api.ReadVariable(
          variableName,
          ProgramBuffer.ACSC_NONE,
          -1,
          -1,
          -1,
          -1);
      if (TryCopyInts(boxed, destination))
        return;
    }
    catch
    {
    }

    for (int i = 0; i < destination.Length; i++)
    {
      try
      {
        object? boxed = api.ReadVariable(
            variableName,
            ProgramBuffer.ACSC_NONE,
            i,
            -1,
            -1,
            -1);
        if (boxed is int iv)
          destination[i] = iv;
        else if (boxed is short s)
          destination[i] = s;
        else if (boxed is long l && l >= int.MinValue && l <= int.MaxValue)
          destination[i] = (int)l;
      }
      catch
      {
      }
    }
  }

  private static bool TryCopyDoubles(object? boxed, double[] destination)
  {
    switch (boxed)
    {
      case double[] arr:
        CopyMin(destination, arr, static (d) => d);
        return true;
      case float[] f:
        CopyMin(destination, f, static (x) => x);
        return true;
      case int[] iv:
        CopyMin(destination, iv, static (x) => x);
        return true;
      default:
        return false;
    }
  }

  private static bool TryCopyInts(object? boxed, int[] destination)
  {
    switch (boxed)
    {
      case int[] arr:
        CopyMin(destination, arr, static (x) => x);
        return true;
      case short[] s:
        CopyMin(destination, s, static (x) => x);
        return true;
      default:
        return false;
    }
  }

  private static void CopyMin<T>(double[] destination, T[] source, Func<T, double> map)
  {
    int n = Math.Min(destination.Length, source.Length);
    for (int i = 0; i < n; i++)
      destination[i] = map(source[i]);
  }

  private static void CopyMin<T>(int[] destination, T[] source, Func<T, int> map)
  {
    int n = Math.Min(destination.Length, source.Length);
    for (int i = 0; i < n; i++)
      destination[i] = map(source[i]);
  }
}
