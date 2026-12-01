using QuickLine.Application.Interfaces;

namespace QuickLine.API.Endpoints;

public static class ReservationEndpoint
{
    /**
- These endpoints handle all reservation calls to the server
  */
    public static IEndpointRouteBuilder MapReservation(this IEndpointRouteBuilder endpoints)
    {
        //Post reservation to the database - used by user
        endpoints.MapPost("/post/reservation", async (int reservations, IReservationService reservationService) =>
        {
            //Validate that reservations aren't less than zero
            if (reservations < 0)
            {
                return Results.BadRequest("Reservations are less than zero");
            }
            
            //Post today's reservations to the database
            var result = await reservationService.CreateReservations(reservations);
            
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
            try
            {
                var result = await reservationService.GetReservations();
                return Results.Ok(result);
            }
            //Validates if get was successful
            catch (Exception)
            {
                return Results.Problem("Couldn't fetch reservations");
            }

        });

        return endpoints;
    }
}