namespace QuickLine.Application.Interfaces;

public interface IQueueService
{
    public Task<bool> RegisterQueuelistAsync(int totalQueueNumber);
    //Draw number
    public Task<int> GetNewQueueNumberAsync();
    public Task<int> GetCurrentQueueNumberAsync();
    
}