using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Infrastructure.Test_Repo;

public class InMemoryQueueRepository : IQueueRepository
{
    //MockDB
    private List<Queue> mockDB = new();
    //
    
    public Task<bool> CreateQueuelistAsync(Queue queue)
    {
        //Add the int to db
        mockDB.Add(queue);
        //Method returns a boolean
        //Return boolean true.
        
        //Debug purposes.
        foreach (var item in mockDB)
        {
            Console.WriteLine(item);
        }
        return Task.FromResult(true);
    }
}