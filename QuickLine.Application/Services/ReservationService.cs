using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Application.Services;

/**
 * Handles all business logic related to reservations
 */
public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    
    public ReservationService(IReservationRepository reservationRepository)
    {
        _reservationRepository = reservationRepository;
    }
    
    //Handles reservation creation - passes boolean back to endpoint to verify reservation creation success
    public async Task<bool> CreateReservationAsync(Reservation reservation)
    {
        //Check if null - a false will return an error in endpoints
        if (reservation == null)
        {
            return false;
        }
        
        //Set reservation date and time to current date and time
        reservation.reservationDate = DateTime.UtcNow;
        
        return await _reservationRepository.PostReservationAsync(reservation);
    }

    //Handles fetched reservations from repository
    public async Task<List<Reservation>> GetTodaysReservationAsync()
    {
        //Fetches reservation from repo 
        List<Reservation> todaysReservations = await _reservationRepository.GetReservationsAsync();

        return todaysReservations;
    }
}