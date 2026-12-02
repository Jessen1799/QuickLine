namespace QuickLine.Application.Interfaces;

/// <summary>
/// Class handles operations with MongoDB specifically for queue.
/// </summary>
public interface IQueueRepository
{
    //Creates a queue list that needs to be uploaded into database.
    public Task<bool> CreateQueuelistAsync(int totalQueueNumber);
    
}