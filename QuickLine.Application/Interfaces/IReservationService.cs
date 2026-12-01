namespace QuickLine.Application.Interfaces;

public interface IReservationService
{
    public Task<bool> CreateReservations(int reservation);

    public Task<int> GetReservations();
}