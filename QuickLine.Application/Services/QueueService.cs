using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Application.Services;

public class QueueService : IQueueService
{
    //QueueList handles the current queue that is changing constantly during opening hours.
    private List<int> _inMemoryQueueList = new List<int>();
    //Index used to navigate in in-memory list
    private int _currentIndex = 0;
    //Queue  number that is given to user
    private int _currentNumber = 0;
    
    private IQueueRepository repository;

    //Dependency injection with Dependency inversion principle. QueueService depends on the abstraction layer: IQueueRepository.
    public QueueService(IQueueRepository queueRepository)
    {
        repository = queueRepository;
    }
    /// <summary>
    /// Method validates the input from client to secure its a valid number.
    /// Invokes repository to handle the communication with database and returns a boolean for API.
    /// </summary>
    /// <param name="totalQueueNumber"></param>
    /// <returns></returns>
    public async Task<bool> RegisterQueuelistAsync(int totalQueueNumber)
    {
        //Validate input from client
        //Return false if not valid
        //Initialize Queue object
        //Invoke interface method that uploads to db.
        //Returns true if success.
        
        if (totalQueueNumber < 0)
        {
            return false;
        } 
        
        var queue = new Queue(totalQueueNumber);
        queue.CreatedAt = DateTime.Now;
        
        var result = await repository.CreateQueuelistAsync(queue);

        return result;
    }
    
    /// <summary>
    /// Method generates a new number and adds the number to in-memory list
    /// to represent the clients position in queue and returns the number to client.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int GetNewQueueNumber()
    {
        //Generate a new number
        //currentNumber = 0;
        //Count number up each time
        //stars on 1 after count
        _currentNumber++;
        //Add the number to the list each time its invoked.
        _inMemoryQueueList.Add(_currentNumber);

        return _currentNumber;
    }

    /// <summary>
    /// Method gets number(element) in list based of what current index is.
    /// Counters up variable '_currentIndex'
    /// </summary>
    /// <returns>Element of type int ( Current number in queue )</returns>
    public int GetCurrentQueueNumberAdmin()
    {
        //admin

        //First time its called it need to be index 0
        //Which will be 1
        //Then remove the number looked at which is also 1
        //Next time method is invoked it looks at index 0 again
        //It is now the number 2 at index 0??

        if (_currentIndex >= _inMemoryQueueList.Count)
        {
            throw new Exception("Index out of range in list _inMemoryQueueList");
        }
        var result = _inMemoryQueueList[_currentIndex];

        _currentIndex++;

        Console.WriteLine(result);
        return result;

        /*
        var currentQueueNumber = _inMemoryQueueList.Last();
        return currentQueueNumber;
        */
    }
    /// <summary>
    /// method to be wrtoe
    /// </summary>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public int GetCurrentQueueNumberUser()
    {
        //First time its called it need to be index 0
        //Which will be 1
        //Then remove the number looked at which is also 1
        //Next time method is invoked it looks at index 0 again
        //It is now the number 2 at index 0??

        if (_currentIndex >= _inMemoryQueueList.Count)
        {
            throw new Exception("Index out of range in list _inMemoryQueueList");
        }
        var result = _inMemoryQueueList[_currentIndex];

        return result;
    }
    public int GetCurrentQueueNumberUser()
    {
        //First time its called it need to be index 0
        //Which will be 1
        //Then remove the number looked at which is also 1
        //Next time method is invoked it looks at index 0 again
        //It is now the number 2 at index 0??
        if (_currentIndex >= _inMemoryQueueList.Count)
        { 
            throw new Exception("Index out of range in list _inMemoryQueueList");
        }
        var result = _inMemoryQueueList[_currentIndex];
        
        return result;
    }
}