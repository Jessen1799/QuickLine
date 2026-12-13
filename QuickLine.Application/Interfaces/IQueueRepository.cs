using QuickLine.Domain.Models;

namespace QuickLine.Application.Interfaces;


public interface IQueueRepository
{
    public Task<bool> CreateQueuelistAsync(Queue queue);
    
}