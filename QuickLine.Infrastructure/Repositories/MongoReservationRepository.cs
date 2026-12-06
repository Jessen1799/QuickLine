using Microsoft.Extensions.Options;
using MongoDB.Driver;
using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;
using QuickLine.Infrastructure.Settings;

namespace QuickLine.Infrastructure.Repositories;

public class MongoReservationRepository : IReservationRepository
{
    
    private readonly IMongoCollection<Reservation> _reservation;
    public MongoReservationRepository(IMongoClient mongoClient, IOptions<MongoSettings> quickLineDb)
    {
        var mongoDb = mongoClient.GetDatabase(quickLineDb.Value.DatabaseName);
        _reservation = mongoDb.GetCollection<Reservation>(quickLineDb.Value.ReservationsCollection);
    }  
    
    
    //Post reservation passed on by reservation service
    public async Task<bool> PostReservationAsync(Reservation reservation)
    {
        try
        {
            await _reservation.InsertOneAsync(reservation);
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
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