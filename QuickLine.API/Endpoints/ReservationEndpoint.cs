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
        endpoints.MapPost("/post/reservation", async (Reservation reservation, IReservationService reservationService) =>
        {
            
            //Validate that reservation is made today
            if (reservation.reservationDate.Date != Today)
            {
                return Results.BadRequest("Old reservation");
            }
            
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