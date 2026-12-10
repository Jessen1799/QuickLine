using Microsoft.Extensions.Options;
using MongoDB.Driver;
using QuickLine.Application.Interfaces;
using QuickLine.Infrastructure.Settings;
using QuickLine.Domain.Models;

namespace QuickLine.Infrastructure.Repositories;

public class MongoQueueRepository : IQueueRepository
{
    private IMongoCollection<Queue> _queues;

    public MongoQueueRepository(IMongoClient mongoClient, IOptions<MongoSettings> quickLineDb)
    {
        var mongoDb = mongoClient.GetDatabase(quickLineDb.Value.DatabaseName);
        _queues = mongoDb.GetCollection<Queue>(quickLineDb.Value.QueueCollectionName);
    }
    public async Task<bool> CreateQueuelistAsync(Queue queue)
    {
        await _queues.InsertOneAsync(queue);
        return true;
    }
}