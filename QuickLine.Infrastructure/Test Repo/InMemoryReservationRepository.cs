using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Infrastructure.Test_Repo;

public class InMemoryReservationRepository : IReservationRepository
{
    private readonly List<Reservation> _mockDB = new();

    /*
    //used to test date filtering by injecting "incorrect" date into mockDB on startup to see if it's being displayed
    //in the reservations list on startup
    public InMemoryReservationRepository()
    {
        Reservation mockReservation = new Reservation();
        //DateTime dateTime = DateTime.UtcNow.Date;
        DateTime dateTime = new DateTime(2023,10,10); 
        mockReservation.reservationDate = dateTime;
        _mockDB.Add(mockReservation);
    }
    */
    

    public Task<bool> PostReservationAsync(Reservation reservation)
    {
        _mockDB.Add(reservation);

        return Task.FromResult(true);
    }

    public Task<List<Reservation>> GetReservationsAsync()
    {
        var startOfToday = DateTime.UtcNow.Date;
        var endOfToday = startOfToday.AddDays(1);

        var result = _mockDB.Where(reservation =>
            reservation.reservationDate >= startOfToday && reservation.reservationDate < endOfToday).ToList();

        return Task.FromResult(result);
    }
    
}