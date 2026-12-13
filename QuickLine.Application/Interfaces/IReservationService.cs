using QuickLine.Domain.Models;

namespace QuickLine.Application.Interfaces;

public interface IReservationService
{
    Task<bool> CreateReservationAsync();

    Task<List<Reservation>> GetTodaysReservationAsync();
}