using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Application.Services;

/// <summary>
/// Handles all business logic related to reservations
/// </summary>
public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    
    public ReservationService(IReservationRepository reservationRepository)
    {
        _reservationRepository = reservationRepository;
    }
    
    //Handles reservation creation - passes boolean back to endpoint to verify reservation creation success
    public async Task<bool> CreateReservationAsync()
    {
        Reservation reservation = new Reservation();

        //Sets datetime of client-made reservation to a defined time format to ensure uniformity across timezones
        reservation.reservationDate = DateTime.UtcNow.Date;
        
        //Check if null - a false will return an error in endpoints
        if (reservation == null)
        {
            return false;
        }
        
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