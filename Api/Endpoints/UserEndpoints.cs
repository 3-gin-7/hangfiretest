using Api.Context;
using Api.Interfaces;
using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        app.MapPost("/users", async (
            [FromBody] User user,
            [FromServices] AppDbContext db,
            [FromServices] ISchedulerService schedulerService) =>
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();

            schedulerService.SendGreetingEmail(user.Id);
            return Results.Created($"/users/{user.Id}", user);
        });

        app.MapGet("/users", async (AppDbContext db) =>
        {
            var users = await db.Users.ToListAsync();
            return Results.Ok(users);
        });
    }
}