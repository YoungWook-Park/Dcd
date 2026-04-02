namespace Vcd.Equipment.History;

public interface IHistorySink
{
  ValueTask WriteAsync(
      LaminationSampleRecord sample,
      CancellationToken cancellationToken = default);
}
