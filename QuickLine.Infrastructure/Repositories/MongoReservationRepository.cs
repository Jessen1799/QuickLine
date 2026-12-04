using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Infrastructure.Repositories;

public class MongoReservationRepository : IReservationRepository
{
    public Task<bool> PostReservationAsync(Reservation reservation)
    {
        try
        {

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        throw new NotImplementedException();
    }

    public Task<List<Reservation>> GetReservationsAsync()
    {
        try
        {

            //TODO add date filtering to only get today's reservations
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        throw new NotImplementedException();
    }
}