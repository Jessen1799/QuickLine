using QuickLine.Application.Services;
using QuickLine.Infrastructure.Test_Repo;

namespace QuickLine.Test.Queue;

public class QueueServiceTesting
{
    private InMemoryQueueRepository _queueRepository;
    private QueueService _service;
    
    [SetUp]
    public void SetUp()
    {
        _queueRepository = new InMemoryQueueRepository();
        _service = new QueueService(_queueRepository);
    }
    [Test]
    public async Task RegisterQueuelistAsync_ReturnTrueOnSuccess()
    {
        //Using triple A method to setup test.
        //Need to test if method is given a valid number "totalQueueNumber" and returns true upon success.
        
        //Arrange
        var totalQueueNumber = 89;

        //Act
        var result = await _service.RegisterQueuelistAsync(totalQueueNumber);

        //Assert
        Assert.That(result, Is.True);
    }
    
    [Test]
    public async Task RegisterQueuelistAsync_ReturnFalseOnFailure()
    {
        //Using triple A method to setup test.
        //Need to test if method is given a valid number "totalQueueNumber" and returns true upon success.
        
        //Arrange
        //Total queue number we want to upload
        var totalQueueNumber = -89;

        //Act
        var result = await _service.RegisterQueuelistAsync(totalQueueNumber);

        //Assert
        Assert.That(result, Is.False);
    }
    
    [Test]
    public void GetNewQueueNumber_ReturnsOneNewNumber()
    {
        //Using triple A method to setup test.
        //Test to see if method generates a number and returns the expected number.
        
        //Arrange
        
        
        var actualResult = 0;
        var expectedResult = 1;
        
        //Act
        actualResult = _service.GetNewQueueNumber();

        //Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult));
    }
    
    
    [Test]
    public void GetNewQueueNumber_ContinuesToIncrementCorrectly()
    {
        //Using triple A method to setup test.
        //Test to see if method increments as expected.
        
        //Arrange
        
        var expectedResultOne = 1;
        var expectedResultTwo = 2;
        var expectedResultThree = 3;
        
        //Act
        var actualResultOne = _service.GetNewQueueNumber();
        var actualResultTwo = _service.GetNewQueueNumber();
        var actualResultThree = _service.GetNewQueueNumber();
        
        //Assert
        Assert.That(actualResultOne, Is.EqualTo(expectedResultOne));
        Assert.That(actualResultTwo, Is.EqualTo(expectedResultTwo));
        Assert.That(actualResultThree, Is.EqualTo(expectedResultThree));
    }
    
    [Test]
    public void GetCurrentQueueNumber_ReturnsIntOnSuccess()
    {
        //Using triple A method to setup test.
        //Test to see if method generates new queue number and adds to list correctly.
        //Also tests if list can be accessed as expected on the correct index.
        
        
        //Arrange
        var expectedResult = 1;
        
        //Act
        var newQueueNumber = _service.GetNewQueueNumber();
        var listCurrentQueueNumber = _service.GetCurrentQueueNumber();


        //Assert
        //Want to see if method generates a new number by incrementing correctly and adds it to the list.
        Assert.That(newQueueNumber, Is.EqualTo(expectedResult));
        Assert.That(listCurrentQueueNumber, Is.EqualTo(expectedResult));
        
    }
    
    [Test]
    public Task GetCurrentQueueNumberAsync_ThrowsExceptionWhenListContainsNoElements()
    {
        //Using triple A method to setup test.
        //Test to see if method throws an exception when list doesn't contain any elements.
        //Arrange
        //Act & Assert
        Assert.Throws<Exception>(() =>
        {
            _service.GetCurrentQueueNumber();
        });
        
        return Task.CompletedTask;
    }
}