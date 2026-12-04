using QuickLine.Domain.Models;

namespace QuickLine.Application.Interfaces;

public interface IReservationRepository
{
    public Task<bool> PostReservationAsync(Reservation reservation);

    public Task<List<Reservation>> GetReservationsAsync();
}