namespace QuickLine.Application.Interfaces;

public interface IQueueService
{
    public Task<bool> RegisterQueuelistAsync(int totalQueueNumber);
    //Draw number
    public int DrawQueueNumber();
    public int GetCurrentlyServedQueueNumber();
    public void ChangeNumberToBeServed();
}