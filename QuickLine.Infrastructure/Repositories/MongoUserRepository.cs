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
        
        ConfigureIndexes();
    }
    
    private void ConfigureIndexes()
    {
        
        //Index Emails in Ascending order, Make Email look up faster
        var indexKeys = Builders<User>.IndexKeys.Ascending(user => user.Email);
        
        //Make Email unique, no duplicates allowed 
        var indexOptions = new CreateIndexOptions
        {
            Unique = true
        };
        
        //Combine indexKey and option to one model
        var indexModel = new CreateIndexModel<User>(indexKeys, indexOptions);

        //Create the index in the Mongo User collection
        _users.Indexes.CreateOne(indexModel);
    }
    

    public async Task<bool> CreateUserAsync(User user)
    {
        try
        {
            //insert user into database 
            await _users.InsertOneAsync(user);
            return true;
            
            //Throws MongoWriteException if Email is duplicated
        }
        catch (MongoWriteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    public async Task<User?> ReadUserByEmailAsync(string userEmail)
    {
        //Check for null or whitespace
        if (string.IsNullOrWhiteSpace(userEmail))
        {
            return null;
        }
        
        // normalize mail
        var normMail = userEmail.ToLowerInvariant();
        
        //Find user from database using mail
        var user = await _users.Find(userDb => userDb.Email == normMail).FirstOrDefaultAsync();
        
        //return user 
        return user;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        //Get all user with an empty filter
        return await _users.Find(user => true).ToListAsync();
    }
}