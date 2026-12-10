using Microsoft.Extensions.Options;
using MongoDB.Driver;
using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;
using QuickLine.Infrastructure.Settings;

namespace QuickLine.Infrastructure.Repositories;

public class MongoUserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _users;
    public MongoUserRepository(IMongoClient mongoClient, IOptions<MongoSettings> quickLineDb)
    {
        var mongoDb = mongoClient.GetDatabase(quickLineDb.Value.DatabaseName);
        _users = mongoDb.GetCollection<User>(quickLineDb.Value.UsersCollectionName);
    }

    public async Task CreateUserAsync(User user)
    {
        //insert user into database  
        await _users.InsertOneAsync(user);
    }

    public async Task<User?> ReadUserByEmailAsync(string userEmail)
    {
        //Find user from database using mail
        var user = await _users.Find(userDb => userDb.Email == userEmail).FirstOrDefaultAsync();
        
        //Check if user is null, throw return null
        if (user == null)
        {
            return null;
        }
        
        //return user 
        return user;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        //Get all user with an empty filter
        return await _users.Find(user => true).ToListAsync();
    }
}