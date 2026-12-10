using QuickLine.Application.Interfaces;

namespace QuickLine.API.Endpoints;

/// <summary>
/// Class handles all interactions from client with API regarding Queue actions through access points available.
/// </summary>
public static class QueueEndpoint
{
    //Extension method
    public static IEndpointRouteBuilder MapQueue(this IEndpointRouteBuilder endpoints)
    {
        //Upload queue list to database - used by admin
        endpoints.MapPost("/upload/queuelist", async (int totalQueueNumber, IQueueService queueService) =>
        {
            //We need to validate the input in HTTP request from client.
            //In this case specifically: A number which defines the total queue number for people who have been in line for the day.
            //If number sent by client is valid => Upload queue list for the day.
            /*if (totalQueueNumber < 0)
            {
                return Results.BadRequest("No queue number provided");
            }*/
            var result = await queueService.RegisterQueuelistAsync(totalQueueNumber);

            if (!result)
            {
                return Results.BadRequest("Failed to upload queue list");
            }
            
            return Results.Ok("Queue list uploaded successfully");
        });

        //Generates a new number - used by user
        endpoints.MapGet("/drawnumber", async (IQueueService queueService) =>
        {
            //Client wants to draw a number in queue.
            //queueService class handles logic
            //Returns a number
            //Responds to client with an int which is the unique number in queue.
            var result = queueService.GetNewQueueNumber();
            
            return Results.Ok(result);
        });
        
        //Gets current number getting serviced in queue - used by admin
        endpoints.MapGet("/currentnumber/admin", async (IQueueService queueService) =>
        {
            //Need to respond with current number in queue being dealt with
            try
            {
                var currentNumber = queueService.GetCurrentQueueNumberAdmin();
                return Results.Ok(currentNumber);
            }
            catch (Exception exceptionFromQueueService)
            {
                Console.WriteLine(exceptionFromQueueService.Message);
                return Results.BadRequest("Error occured while trying to get current queue number. No more queue numbers available.");
            }
            //var currentNumber = await queueService.GetCurrentQueueNumberAsync();
            
            //return Results.Ok(currentNumber);
        });
        
        //Gets current number getting serviced in queue - used by user and display screen
        endpoints.MapGet("/currentnumber/user", async (IQueueService queueService) =>
        {
            //Need to respond with current number in queue being dealt with
            try
            {
                var currentNumber = queueService.GetCurrentQueueNumberUser();
                return Results.Ok(currentNumber);
            }
            catch (Exception exceptionFromQueueService)
            {
                Console.WriteLine(exceptionFromQueueService.Message);
                return Results.BadRequest("Error occured while trying to get current queue number. No more queue numbers available.");
            }
            //var currentNumber = await queueService.GetCurrentQueueNumberAsync();
            
            //return Results.Ok(currentNumber);
        });
        
        
        return endpoints;
    }
    
}