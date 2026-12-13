using Microsoft.Extensions.Options;
using MongoDB.Driver;
using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;
using QuickLine.Infrastructure.Settings;

namespace QuickLine.Infrastructure.Repositories;

/// <summary>
/// Handles all reservation fetching and posting to database
/// </summary>
public class MongoReservationRepository : IReservationRepository
{
    
    private readonly IMongoCollection<Reservation> _reservation;
    
    public MongoReservationRepository(IMongoClient mongoClient, IOptions<MongoSettings> quickLineDb)
    {
        var mongoDb = mongoClient.GetDatabase(quickLineDb.Value.DatabaseName);
        _reservation = mongoDb.GetCollection<Reservation>(quickLineDb.Value.ReservationsCollection);
    }  
    
    
    //Post reservation objects to database passed on by reservation service - return value used as validation in service layer
    public async Task<bool> PostReservationAsync(Reservation reservation)
    {
        try
        {
            await _reservation.InsertOneAsync(reservation);
            
            return true;
        }
        catch (MongoException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    //A get-all call with a filter to only list today's reservations based on a timespan from 00:00 -> 23:59
    public async Task<List<Reservation>> GetReservationsAsync()
    {
        
        var startOfToday = DateTime.UtcNow.Date;
        var endOfToday = startOfToday.AddDays(1); ;
        
        return await _reservation.Find(reservation => reservation.reservationDate >= startOfToday && reservation.reservationDate < endOfToday).ToListAsync();
    }
}