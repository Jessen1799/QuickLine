using NUnit.Framework;
using QuickLine.Application.Services;


namespace QuickLine.Infrastructure.QueueServiceTesting;

[TestFixture]
public class QueueServiceTesting
{
    [Test]
    public async Task RegisterQueuelistAsync_ReturnTrueOnSuccess()
    {
        //Using triple A method to setup test.
        //Need to test if method is given a valid number "totalQueueNumber" and returns true upon success.
        
        //Arrange
        QueueService service = new QueueService();
        //Total queue number we want to upload
        var totalQueueNumber = 89;

        //Act
        var result = await service.RegisterQueuelistAsync(totalQueueNumber);

        //Assert
        Assert.That(result, Is.True);
    }
    
    [Test]
    public async Task RegisterQueuelistAsync_ReturnFalseOnFailure()
    {
        //Using triple A method to setup test.
        //Need to test if method is given a valid number "totalQueueNumber" and returns true upon success.
        
        //Arrange
        QueueService service = new QueueService();
        //Total queue number we want to upload
        var totalQueueNumber = -89;

        //Act
        var result = await service.RegisterQueuelistAsync(totalQueueNumber);

        //Assert
        Assert.That(result, Is.False);
    }
    
    [Test]
    public async Task GetNewQueueNumberAsync_ReturnsOneNewNumber()
    {
        //Using triple A method to setup test.
        //Test to see if method generates a number and returns the expected number.
        
        //Arrange
        QueueService service = new QueueService();
        
        var actualResult = 0;
        var expectedResult = 1;
        
        //Act
        actualResult = await service.GetNewQueueNumberAsync();

        //Assert
        Assert.That(actualResult, Is.EqualTo(expectedResult));
    }
    
    
    [Test]
    public async Task GetNewQueueNumberAsync_ContinuesToIncrementCorrectly()
    {
        //Using triple A method to setup test.
        //Test to see if method increments as expected.
        
        //Arrange
        QueueService service = new QueueService();
        
        var expectedResultOne = 1;
        var expectedResultTwo = 2;
        var expectedResultThree = 3;
        
        //Act
        var actualResultOne = await service.GetNewQueueNumberAsync();
        var actualResultTwo = await service.GetNewQueueNumberAsync();
        var actualResultThree = await service.GetNewQueueNumberAsync();
        
        //Assert
        Assert.That(actualResultOne, Is.EqualTo(expectedResultOne));
        Assert.That(actualResultTwo, Is.EqualTo(expectedResultTwo));
        Assert.That(actualResultThree, Is.EqualTo(expectedResultThree));
    }
    
    [Test]
    public async Task GetCurrentQueueNumberAsync_ReturnsIntOnSuccess()
    {
        //Using triple A method to setup test.
        //Test to see if method generates new queue number and adds to list correctly.
        //Also tests if list can be accessed as expected on the correct index.
        
        
        //Arrange
        QueueService service = new QueueService();
        var expectedResult = 1;
        
        //Act
        var newQueueNumber = await service.GetNewQueueNumberAsync();
        var listCurrentQueueNumber = await service.GetCurrentQueueNumberAsync();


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
        QueueService service = new QueueService();
        
        //Act & Assert
        Assert.Throws<Exception>(() =>
        {
            service.GetCurrentQueueNumberAsync();
        });
        
        return Task.CompletedTask;
    }
}