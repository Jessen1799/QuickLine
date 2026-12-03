using QuickLine.Application.Interfaces;

namespace QuickLine.Infrastructure.Repositories;

public class MongoQueueRepository : IQueueRepository
{
    //MockDB
    //A list that will act as a database for now. Will be exchanged with mongodb
    private List<int> mockDB = new();
    public Task<bool> CreateQueuelistAsync(int totalQueueNumber)
    {
        //Add the int to db
        mockDB.Add(totalQueueNumber);
        //Method returns a boolean
        //Return boolean true.
        foreach (var item in mockDB)
        {
            Console.WriteLine(item);
        }
        return Task.FromResult(true);
        
    }
}