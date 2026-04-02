using MongoDB.Bson;
using MongoDB.Driver;

namespace Vcd.Equipment.History;

public sealed class MongoHistorySink : IHistorySink, IAsyncDisposable
{
  private readonly IMongoCollection<BsonDocument> _collection;

  public MongoHistorySink(string connectionString, string database, string collection)
  {
    var client = new MongoClient(connectionString);
    _collection = client.GetDatabase(database).GetCollection<BsonDocument>(collection);
  }

  public async ValueTask WriteAsync(
      LaminationSampleRecord sample,
      CancellationToken cancellationToken = default)
  {
    var doc = new BsonDocument
    {
      { "utc", sample.Utc.UtcDateTime },
      { "chamberKpa", sample.ChamberKpa },
      { "vacPumpRunning", sample.VacPumpRunning },
      { "lowStageVac", sample.LowStageVacSensor },
      { "highStageVac", sample.HighStageVacSensor },
      { "recipeId", sample.RecipeId.HasValue ? BsonValue.Create(sample.RecipeId.Value) : BsonNull.Value },
    };

    await _collection.InsertOneAsync(doc, cancellationToken: cancellationToken)
        .ConfigureAwait(false);
  }

  public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
