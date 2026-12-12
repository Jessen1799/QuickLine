using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Application.Services;

public class QueueService : IQueueService
{
    //QueueList handles the current queue that is changing constantly during opening hours.
    private List<int> _inMemoryQueueList = new List<int>();
    //Index used to navigate in in-memory list
    private int _currentServedIndex = 0;
    //Queue  number that is given to user
    private int _currentQueueNumber = 0;
    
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

    //draw number user --> increase _currentNumber og at to list _inMemoryQueueList --DrawNumber()           User Setter
    public int DrawQueueNumberk()
    {
        //Increase customerQNumber by 1
        _currentQueueNumber++; 
        //Add the number to the list each time its invoked.
        _inMemoryQueueList.Add(_currentQueueNumber);

        return _currentQueueNumber;
    }

    //Gets current service number -->  _currentIndex og _inMemoryQueueList                                       Getter
    public int GetCurrentlyServedQueueNumberæ()
    {
        Console.WriteLine("calling GetCurrentlyServedQueueNumber");
        
        if (_inMemoryQueueList.Count == 0)
        {
            throw new Exception("Queue is empty");
        }

        if (_currentServedIndex >= _inMemoryQueueList.Count)
        {
            throw new Exception("Index out of range in list _inMemoryQueueList");
        }
        
        //currentIndex --> customer being served,
        var currentCustomerServiceNumber = _inMemoryQueueList[_currentServedIndex];
        
        
        Console.WriteLine(currentCustomerServiceNumber);
        
        return currentCustomerServiceNumber;
    }
    
    //Sets new service number --> increase _currentIndex                                                    admin Setter       
    
    public void NextNumberToBeServeds()
    {
        if (_currentServedIndex < _inMemoryQueueList.Count)
        {
            _currentServedIndex++;
        }
        else
        {
            throw new Exception("Index out of range in list _inMemoryQueueList");
        }
        
        
        Console.WriteLine("calling NextNumberToBeServed");
        Console.WriteLine(_currentServedIndex);
    }
    
    // admin --> GetCurrentQueueNumberUser() --> GetCurrentQueueNumberAdmin()
    // user --> GetNewQueueNumber()
    // user --> GetCurrentQueueNumberAdmin()

    /// <summary>
    /// Method generates a new number and adds the number to in-memory list
    /// to represent the clients position in queue and returns the number to client.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    
    
    /*
    public int DrawQueueNumber()
    {
        //Generate a new number
        //currentNumber = 0;
        //Count number up each time
        //stars on 1 after count
        _currentQueueNumber++;
        //Add the number to the list each time its invoked.
        _inMemoryQueueList.Add(_currentQueueNumber);

        return _currentQueueNumber;
    }
    */

    
    /*
    /// <summary>
    /// Method gets number(element) in list based of what current index is.
    /// Counters up variable '_currentIndex'
    /// </summary>
    /// <returns>Element of type int ( Current number in queue )</returns>
    public void ChangeNumberToBeServed()
    {
        //admin

        //First time its called it need to be index 0
        //Which will be 1
        //Then remove the number looked at which is also 1
        //Next time method is invoked it looks at index 0 again
        //It is now the number 2 at index 0??

        if (_currentServedIndex >= _inMemoryQueueList.Count)
        {
            throw new Exception("Index out of range in list _inMemoryQueueList");
        }
        var result = _inMemoryQueueList[_currentServedIndex];

        _currentServedIndex++;
        
    }
    /// <summary>
    /// method to be wrtoe
    /// </summary>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public int GetCurrentlyServedQueueNumber()
    {
        //First time its called it need to be index 0
        //Which will be 1
        //Then remove the number looked at which is also 1
        //Next time method is invoked it looks at index 0 again
        //It is now the number 2 at index 0??

        if (_currentServedIndex >= _inMemoryQueueList.Count)
        {
            throw new Exception("Index out of range in list _inMemoryQueueList");
        }
        var result = _inMemoryQueueList[_currentServedIndex];

        return result;
    } 
    */
    
    
    public int DrawQueueNumber()
    {
        _currentQueueNumber++;
        //Add the number to the list each time its invoked.
        _inMemoryQueueList.Add(_currentQueueNumber);

        return _currentQueueNumber;
    }
    
    
    public void ChangeNumberToBeServed()
    {
        //_currentServedIndex = 0
        
        //5 entries in list
        //1,2,3,4,5 number i listen
        //0,1,2,3,4 index for listen 
        
        //Checks that the next index is higher than inMemoryList.count
        
        //0 + 1 < 5 true
        //1 + 1 < 5 true
        //2 + 1 < 5 true
        //3 + 1 < 5 true
        //4 + 1 < 5 false
        
        if (_currentServedIndex + 1 < _inMemoryQueueList.Count)
        {
            
            _currentServedIndex++;
        }
    }

    public int GetCurrentlyServedQueueNumber()
    {
        if (_currentServedIndex < 0 || _currentServedIndex >= _inMemoryQueueList.Count)
        {
            throw new Exception("Index out of range in list _inMemoryQueueList");
        }

        return _inMemoryQueueList[_currentServedIndex];
    }
    
    
}