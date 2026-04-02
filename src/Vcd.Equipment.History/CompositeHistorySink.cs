using System.Linq;

namespace Vcd.Equipment.History;

/// <summary>Writes to Mongo and/or file (both optional in ctor).</summary>
public sealed class CompositeHistorySink : IHistorySink, IAsyncDisposable
{
  private readonly IReadOnlyList<IHistorySink> _sinks;

  public CompositeHistorySink(params IHistorySink[] sinks) =>
      _sinks = sinks.Where(s => s is not null).ToList();

  public async ValueTask WriteAsync(
      LaminationSampleRecord sample,
      CancellationToken cancellationToken = default)
  {
    foreach (IHistorySink sink in _sinks)
      await sink.WriteAsync(sample, cancellationToken).ConfigureAwait(false);
  }

  public async ValueTask DisposeAsync()
  {
    foreach (IHistorySink sink in _sinks)
    {
      if (sink is IAsyncDisposable ad)
        await ad.DisposeAsync().ConfigureAwait(false);
      else if (sink is IDisposable d)
        d.Dispose();
    }
  }
}
