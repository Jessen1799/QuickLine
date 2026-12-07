using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Infrastructure.Test_Repo;

public class InMemoryReservationRepository : IReservationRepository
{
    private readonly List<Reservation> _mockDB = new();
    
    public Task<bool> PostReservationAsync(Reservation reservation)
    {
        Reservation newReservation = new Reservation();
        newReservation.reservationDate = DateTime.UtcNow;
        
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