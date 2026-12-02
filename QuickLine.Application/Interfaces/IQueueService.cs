namespace QuickLine.Application.Interfaces;

public interface IQueueService
{
    public Task<bool> RegisterQueuelistAsync(int queueNumber);
    public Task<bool> ReadQueuelistAsync();
    public Task<int> GetNewQueueNumberAsync();
    public Task<int> GetCurrentQueueNumberAsync();
    
}