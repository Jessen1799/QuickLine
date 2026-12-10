namespace QuickLine.Application.Interfaces;

public interface IQueueService
{
    public Task<bool> RegisterQueuelistAsync(int totalQueueNumber);
    //Draw number
    public int GetNewQueueNumber();
    public int GetCurrentQueueNumberAdmin();
    public int GetCurrentQueueNumberUser();
    
    
}