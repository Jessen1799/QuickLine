using QuickLine.Domain.Models;

namespace QuickLine.Application.Interfaces;

/// <summary>
/// Abstraction layer for repository with Dependency inversion principle.
/// </summary>
public interface IQueueRepository
{
    //Creates a queue list that needs to be uploaded into database.
    public Task<bool> CreateQueuelistAsync(Queue queue);
    
}