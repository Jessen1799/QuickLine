using QuickLine.API.AuthSettings;
using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;
using static System.DateTime;

namespace QuickLine.API.Endpoints;
    /**
     * These endpoints handle all reservation calls to the database
    */
public static class ReservationEndpoint
{
    public static IEndpointRouteBuilder MapReservation(this IEndpointRouteBuilder endpoints)
    {
        //Post reservation to the database - used by user
        endpoints.MapPost("/post/reservation", async (IReservationService reservationService) =>
        {
            Reservation reservation = new Reservation();

            //Sets datetime of client-made reservation to a defined time format to ensure uniformity across timezones
            reservation.reservationDate = UtcNow.Date;
            
            //Passes today's reservation to service layer
            var result = await reservationService.CreateReservationAsync(reservation);
            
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