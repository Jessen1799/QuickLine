using QuickLine.API.Endpoints;
using QuickLine.Application.Interfaces;
using QuickLine.Application.Services;
using QuickLine.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

#region Registration of repositories in DI-container
builder.Services.AddSingleton<IUserRepository, MongoUserRepository>();
builder.Services.AddSingleton<IQueueRepository, MongoQueueRepository>();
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
    app.UseSwaggerUI();
    app.MapOpenApi();
}

//Handles the mapping from our extension method
app.MapQueue();
app.MapAuthentication();
app.Run();