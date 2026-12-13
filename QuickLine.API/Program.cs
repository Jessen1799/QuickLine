using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using QuickLine.API.AuthSettings;
using QuickLine.API.Endpoints;
using QuickLine.Application.Interfaces;
using QuickLine.Application.Services;
using QuickLine.Domain.Constants;
using QuickLine.Infrastructure.Repositories;
using QuickLine.Infrastructure.Settings;
using QuickLine.Infrastructure.Test_Repo;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

#region Registration of repositories in DI-container
builder.Services.AddSingleton<IUserRepository, MongoUserRepository>();
//builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<IQueueRepository, MongoQueueRepository>();
builder.Services.AddSingleton<IReservationRepository, MongoReservationRepository>();
//builder.Services.AddSingleton<IReservationRepository, InMemoryReservationRepository>();
#endregion

#region Registration of MongoDB in DI-container
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("MongoSettings"));

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});
#endregion

#region Registration of Authentication and Authorization in DI-container
//register Cookie authentication using AuthSchemes.Cookie as name and set it as default authentication scheme.
builder.Services.AddAuthentication(AuthSchemes.Cookie).AddCookie(AuthSchemes.Cookie, options =>
{
    //set lifetime of cookie
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    //let user refresh cookie
    options.SlidingExpiration = true;
});

//register Authorization policies
builder.Services.AddAuthorization(policyBuilder =>
{
    //Register policy for User
    policyBuilder.AddPolicy(AuthPolicy.UserOnly, policy =>
    {
        policy
            .RequireAuthenticatedUser()
            .RequireRole(Roles.User);
    });
    
    
    //Register policy for Admin
    policyBuilder.AddPolicy(AuthPolicy.AdminOnly, policy =>
    {
        policy
            .RequireAuthenticatedUser()
            .RequireRole(Roles.Admin);
    });
});

#endregion

#region Registration of services in DI-container
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<IReservationService, ReservationService>();
builder.Services.AddSingleton<IQueueService, QueueService>();
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => { options.SwaggerEndpoint("/openapi/v1.json", "QuickLine API V1"); });
}

//OBS: NEEDS TO RUN BEFORE ENDPOINT!
app.UseAuthentication();
app.UseAuthorization();

//Handles the mapping from our extension method
app.MapReservation();
app.MapQueue();
app.MapAuthentication();


app.Run();