using QuickLine.Application.Interfaces;


namespace QuickLine.API.Endpoints;

/// <summary>
/// Endpoints related to reservation calls to the database
/// /// </summary>
public static class ReservationEndpoint
{
    public static IEndpointRouteBuilder MapReservation(this IEndpointRouteBuilder endpoints)
    {
        //Post reservation to the database - used by user
        endpoints.MapPost("/post/reservation", async (IReservationService reservationService) =>
        {
            //Calls service layer to create a reservation
            var result = await reservationService.CreateReservationAsync();
            
            //Validates if post was successful
            if (!result)
            {
                return Results.BadRequest("Failed to upload reservations"); 
            }

            return Results.Ok("Reservations uploaded successfully");

        });
        
        //Get today's reservations from the database - used by admin
        endpoints.MapGet("/get/reservation", async (IReservationService reservationService) =>
        {
            //Fetches reservations from the database
            var result = await reservationService.GetTodaysReservationAsync();
            return Results.Ok(result);
        });

        return endpoints;
    }
}