using QuickLine.API.Endpoints.DTO;
using QuickLine.Application.Interfaces;

namespace QuickLine.API.Endpoints;

public static class AuthEndpoint
{
    public static IEndpointRouteBuilder MapAuthentication(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/register/user", async (UserDTO user, IUserService userService) =>
        {
            var result = await userService.RegisterUserAsync(user.Email, user.Password);
            if (result == false)
            {
                return Results.BadRequest("Failed to register user");
            }
            return Results.Ok("Register successful");
        });
        
    }
    
    
}