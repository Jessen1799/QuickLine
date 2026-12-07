using QuickLine.Application.Interfaces;

namespace QuickLine.Infrastructure.Test_Repo;

public class InMemoryQueueRepository : IQueueRepository
{
    //MockDB
    private List<int> mockDB = new();
    public Task<bool> CreateQueuelistAsync(int totalQueueNumber)
    {
        //Add the int to db
        mockDB.Add(totalQueueNumber);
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