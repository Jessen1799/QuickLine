using QuickLine.Application.Interfaces;

namespace QuickLine.Application.Services;

public class QueueService : IQueueService
{
    private List<int> queueList = new List<int>();
    private int currentQueueNumber = 0;
    
    public Task<bool> RegisterQueuelistAsync(int queueNumber)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ReadQueuelistAsync()
    {
        throw new NotImplementedException();
    }

    public Task<int> GetNewQueueNumberAsync()
    {
        throw new NotImplementedException();
    }

    public Task<int> GetCurrentQueueNumberAsync()
    {
        throw new NotImplementedException();
    }
}