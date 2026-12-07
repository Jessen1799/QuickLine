using QuickLine.Application.Interfaces;

namespace QuickLine.Infrastructure.Repositories;

public class MongoQueueRepository : IQueueRepository
{
    public Task<bool> CreateQueuelistAsync(int totalQueueNumber)
    {
        throw new NotImplementedException();
    }
}