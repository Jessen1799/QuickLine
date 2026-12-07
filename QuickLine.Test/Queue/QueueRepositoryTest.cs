using QuickLine.Application.Interfaces;
using QuickLine.Infrastructure.Test_Repo;

namespace QuickLine.Test.Queue;

/// <summary>
/// Class contains tests for MongoQueueRepository against a mock db.
/// </summary>
public class QueueRepositoryTest
{
    //Mock-repository in which we test the method against.
    private IQueueRepository _mockRepository;
    
    [SetUp]
    public void Setup()
    {
        _mockRepository = new InMemoryQueueRepository();
    }
    
    [Test]
    public async Task UploadQueuelistToDB_ReturnTrueOnSuccess()
    {
        //Using triple A method to setup test.
        //Need to test if method is given a valid number "QueueList"
        //It 'uploads' to mock db and returns true.
        
        //Arrange
        //Total queue number we want to upload
        var totalQueueNumber = 89;
        
        //Act
        var result = await _mockRepository.CreateQueuelistAsync(totalQueueNumber);

        //Assert
        Assert.That(result, Is.True);
    }
}