using Vcd.Equipment.Core.Sequence.Json;

namespace Vcd.Equipment.Core.Sequence;

/// <summary>
/// Executes <c>sequence</c>, <c>parallel</c>, <c>ref</c>, <c>step</c> nodes.
/// Parallel: <see cref="Task.WhenAll"/>; after all finish, first failure wins.
/// </summary>
public sealed class SequenceGraphExecutor
{
  private readonly SequenceDefinitionStore _definitions;
  private readonly SequenceStepRegistry _steps;

  public SequenceGraphExecutor(
      SequenceDefinitionStore definitions,
      SequenceStepRegistry steps)
  {
    _definitions = definitions;
    _steps = steps;
  }

  public async Task<SequenceRunResult> ExecuteDefinitionAsync(
      string definitionId,
      SequenceContext context,
      HashSet<string>? refStack = null,
      CancellationToken cancellationToken = default)
  {
    refStack ??= new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    if (!refStack.Add(definitionId))
    {
      return SequenceRunResult.Fail(
          definitionId,
          "Circular sequence reference detected.");
    }

    try
    {
      GraphNodeDto root = _definitions.GetRootRequired(definitionId);
      return await RunNodeAsync(root, context, refStack, cancellationToken)
          .ConfigureAwait(false);
    }
    finally
    {
      refStack.Remove(definitionId);
    }
  }

  private async Task<SequenceRunResult> RunNodeAsync(
      GraphNodeDto node,
      SequenceContext ctx,
      HashSet<string> refStack,
      CancellationToken ct)
  {
    ct.ThrowIfCancellationRequested();
    string? type = node.Type?.Trim().ToLowerInvariant();
    if (string.IsNullOrEmpty(type))
      return SequenceRunResult.Fail(null, "Graph node missing type.");

    return type switch
    {
      "sequence" => await RunSequenceAsync(node, ctx, refStack, ct)
          .ConfigureAwait(false),
      "parallel" => await RunParallelAsync(node, ctx, refStack, ct)
          .ConfigureAwait(false),
      "ref" => await RunRefAsync(node, ctx, refStack, ct).ConfigureAwait(false),
      "step" => await RunStepAsync(node, ctx, ct).ConfigureAwait(false),
      _ => SequenceRunResult.Fail(null, $"Unknown graph type: {type}"),
    };
  }

  private async Task<SequenceRunResult> RunSequenceAsync(
      GraphNodeDto node,
      SequenceContext ctx,
      HashSet<string> refStack,
      CancellationToken ct)
  {
    foreach (GraphNodeDto child in node.Children ?? [])
    {
      SequenceRunResult r = await RunNodeAsync(child, ctx, refStack, ct)
          .ConfigureAwait(false);
      if (!r.IsSuccess)
        return r;
    }

    return SequenceRunResult.Ok();
  }

  private async Task<SequenceRunResult> RunParallelAsync(
      GraphNodeDto node,
      SequenceContext ctx,
      HashSet<string> refStack,
      CancellationToken ct)
  {
    List<GraphNodeDto> children = node.Children ?? [];
    if (children.Count == 0)
      return SequenceRunResult.Ok();

    Task<SequenceRunResult>[] tasks = children
        .Select(c => RunNodeAsync(c, ctx.BranchForParallel(), refStack, ct))
        .ToArray();

    SequenceRunResult[] results = await Task.WhenAll(tasks)
        .ConfigureAwait(false);

    foreach (SequenceRunResult r in results)
    {
      if (!r.IsSuccess)
        return r;
    }

    return SequenceRunResult.Ok();
  }

  private Task<SequenceRunResult> RunRefAsync(
      GraphNodeDto node,
      SequenceContext ctx,
      HashSet<string> refStack,
      CancellationToken ct)
  {
    string? targetId = node.Id;
    if (string.IsNullOrWhiteSpace(targetId))
    {
      return Task.FromResult(
          SequenceRunResult.Fail(null, "ref node missing id."));
    }

    return ExecuteDefinitionAsync(targetId, ctx, refStack, ct);
  }

  private async Task<SequenceRunResult> RunStepAsync(
      GraphNodeDto node,
      SequenceContext ctx,
      CancellationToken ct)
  {
    string? stepId = node.Id;
    if (string.IsNullOrWhiteSpace(stepId))
      return SequenceRunResult.Fail(null, "step node missing id.");

    if (!_steps.TryGet(stepId, out ISequenceStep? step) || step is null)
    {
      return SequenceRunResult.Fail(
          stepId,
          $"Step not registered: {stepId}");
    }

    ct.ThrowIfCancellationRequested();
    ctx.PreviousStepId = step.Id;
    StepResult sr = await step.ExecuteAsync(ctx).ConfigureAwait(false);
    ctx.PreviousStepResult = sr;

    return sr.Outcome switch
    {
      StepOutcome.Succeeded => SequenceRunResult.Ok(),
      StepOutcome.Cancelled => SequenceRunResult.Fail(
          stepId,
          sr.Message ?? "Cancelled."),
      _ => SequenceRunResult.Fail(stepId, sr.Message ?? "Step failed."),
    };
  }
}
