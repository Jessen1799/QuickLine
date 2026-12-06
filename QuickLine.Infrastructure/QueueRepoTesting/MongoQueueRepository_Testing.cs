using NUnit.Framework;
using QuickLine.Infrastructure.Repositories;

namespace QuickLine.Infrastructure.QueueRepoTesting;

[TestFixture]
public class MongoQueueRepository_Testing
{
    [Test]
    public async Task UploadQueuelistToDB_ReturnTrueOnSuccess()
    {
        //Using triple A method to setup test.
        //Need to test if method is given a valid number "QueueList"
        //It 'uploads' to mock db and returns true.
        
        //Arrange
        MongoQueueRepository mock_repository = new MongoQueueRepository();
        //Total queue number we want to upload
        var totalQueueNumber = 89;
        
        
        //Act
        var result = await mock_repository.CreateQueuelistAsync(totalQueueNumber);

        //Assert
        Assert.That(result, Is.True);
    }
}