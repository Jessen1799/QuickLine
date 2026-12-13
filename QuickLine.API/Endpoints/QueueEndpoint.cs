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
        endpoints.MapPost("/queuelist", async (IQueueService queueService) =>
        {
            //We need to validate the input in HTTP request from client.
            //In this case specifically: A number which defines the total queue number for people who have been in line for the day.
            //If number sent by client is valid => Upload queue list for the day.
            var result = await queueService.RegisterQueuelistAsync();

            if (!result)
            {
                return Results.BadRequest("Failed to upload queue list");
            }
            
            return Results.Ok("Queue list uploaded successfully");
        });

        //Generates a new number - used by user
        endpoints.MapGet("/queuenumber", async (IQueueService queueService) =>
        {
            //Client wants to draw a number in queue.
            //queueService class handles logic
            //Returns a number
            //Responds to client with an int which is the unique number in queue.
            var result = queueService.GetNewQueueNumber();

            if (result <= 0)
            {
                return Results.BadRequest("Error occured while trying to get new queue number");
            }
            
            return Results.Ok(result);
        });
        
        //Gets current number getting serviced in queue - used by admin
        endpoints.MapGet("/admin/currentnumber", async (IQueueService queueService) =>
        {
            //Invoke service layer to get the current queue number specifically for admin
            //Store for return purpose and check
            //return the number to client
            
            var currentNumber = queueService.GetCurrentQueueNumberAdmin();
            
            if (currentNumber <= 0)
            {
                return Results.BadRequest("Error occured while trying to get current queue number");
            }
            return Results.Ok(currentNumber);
        });
        
        //Gets current number getting serviced in queue - used by user and display screen
        endpoints.MapGet("/user/currentnumber", async (IQueueService queueService) =>
        {
            //Invoke service layer to get the current queue number for user
            //Store for return purpose and check
            //return the number to client
            var currentNumber = queueService.GetCurrentQueueNumberUser();

            if (currentNumber <= 0)
            {
                return Results.BadRequest("Error occured while trying to get current queue number");
            }
            
            return Results.Ok(currentNumber);
        });
        
        
        return endpoints;
    }
    
}