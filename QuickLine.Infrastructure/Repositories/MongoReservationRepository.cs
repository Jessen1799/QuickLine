using Microsoft.Extensions.Options;
using MongoDB.Driver;
using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;
using QuickLine.Infrastructure.Settings;

namespace QuickLine.Infrastructure.Repositories;

public class MongoReservationRepository : IReservationRepository
{
    
    //private readonly IMongoCollection<Reservation> _reservation;
    private readonly List<Reservation> _reservation = new();
    
    public MongoReservationRepository(IMongoClient mongoClient, IOptions<MongoSettings> quickLineDb)
    {
        var mongoDb = mongoClient.GetDatabase(quickLineDb.Value.DatabaseName);
        //_reservation = mongoDb.GetCollection<Reservation>(quickLineDb.Value.ReservationsCollection);
    }  
    
    
    //Post reservation objects to database passed on by reservation service - return value used as validation in service layer
    public Task<bool> PostReservationAsync(Reservation reservation)
    {
        try
        {
            //await _reservation.InsertOneAsync(reservation);
            _reservation.Add(reservation);
            
            return Task.FromResult(true);
        }
        catch (MongoException e)
        {
            Console.WriteLine(e);
            return Task.FromResult(false);
        }
    }

    //A get-all call with a filter to only list today's reservations
    public Task<List<Reservation>> GetReservationsAsync()
    {
        var startOfToday = DateTime.UtcNow.Date;
        var endOfToday = startOfToday.AddDays(1);

        var result = _reservation.Where(reservation =>
            reservation.reservationDate >= startOfToday && reservation.reservationDate < endOfToday).ToList();

        return Task.FromResult(result);
        //return await _reservation.Find(reservation => reservation.reservationDate >= startOfToday && reservation.reservationDate < endOfToday).ToListAsync();
    }
}