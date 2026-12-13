namespace QuickLine.Application.Interfaces;


public interface IQueueService
{
    public Task<bool> RegisterQueuelistAsync();
    public int GetNewQueueNumber();
    public int GetCurrentQueueNumberAdmin();
    public int GetCurrentQueueNumberUser();
}