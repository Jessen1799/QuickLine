using QuickLine.Domain.Models;

namespace QuickLine.Application.Interfaces;

public interface IReservationService
{
    Task<bool> CreateReservationAsync(Reservation reservation);

    Task<List<Reservation>> GetTodaysReservationAsync();
}