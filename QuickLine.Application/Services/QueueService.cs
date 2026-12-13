using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Application.Services;

/// <summary>
/// Class handles all business logic for Queue. Also acts as a transfer layer
/// to transfer data through layers API -> Database .
/// </summary>
public class QueueService : IQueueService
{
    //QueueList handles the current queue that is changing constantly during opening hours.
    private readonly List<int> _inMemoryQueueList = new();
    //Index used to navigate in in-memory list
    private int _currentIndex = 0;
    //Queue  number that is given to user to define their unique # in queuelist.
    private int _currentNumber = 0;
    //Number that is getting serviced by admin
    private int _numberBeingServiced = 0;
    
    //Reference to QueueRepo instance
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
    public async Task<bool> RegisterQueuelistAsync()
    {
        //Validate input from client
        //Return false if not valid
        //Initialize Queue object
        //Invoke interface method that handles the upload to db.
        //Returns true if action is success.
        
        if (_currentNumber < 0)
        {
            return false;
        } 
        
        var queue = new Queue(_currentNumber, DateTime.UtcNow);
        
        var result = await repository.CreateQueuelistAsync(queue);

        return result;
    }
    
    /// <summary>
    /// Method generates a new number and adds the number to in-memory list
    /// to represent the clients position in queue and returns the number to client.
    /// </summary>
    public int GetNewQueueNumber()
    {
        //Generate a new number
        //currentNumber = 0;
        //Count number up each time
        //starts on 1 after count
        _currentNumber++;
        //Add the number to the list each time its invoked.
        _inMemoryQueueList.Add(_currentNumber);
        
        //Returns the number
        return _currentNumber;
    }

    /// <summary>
    /// Method gets number(element) in list based of what current index is.
    /// Counters up variable '_currentIndex'
    /// Admin sets the 'State' of the queue being serviced.
    /// </summary>
    /// <returns>Element of type int ( Current number in queue )</returns>
    public int GetCurrentQueueNumberAdmin()
    {
        //admin

        //If index is higher or equal to list throw error
        //First time its called its index is 0
        //Which will be element '1'
        //Save that in a variable to return
        //Next time method is invoked it looks at index '1'
        //Element 2 is now looked at which should be '2'
        //Then return it

        if (_currentIndex >= _inMemoryQueueList.Count)
        {
            throw new Exception("Index out of range in list _inMemoryQueueList");
        }
        
        _numberBeingServiced = _inMemoryQueueList[_currentIndex];
        _currentIndex++;
        
        return _numberBeingServiced;
    }
    
    
    /// <summary>
    /// Method simply returns the number being serviced in queue.
    /// 'State' in variable is defined by invoke of admin method
    /// </summary>
    public int GetCurrentQueueNumberUser()
    {
        //Needs to return the number set in variable to client.
        
        return _numberBeingServiced;
    }
    
}