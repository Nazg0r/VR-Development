using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using src.Data;
using src.DTOs;
using src.Mapping;

namespace src
{
    public static class Endpoints
    {
        public static IEndpointRouteBuilder AddEndpoints(this IEndpointRouteBuilder builder)
        {
            builder.MapPost("/api/quiz/pages", async (
                [FromServices] DataContext DbContext,
                QuizPageCreateDto dto) =>
            {
                await DbContext.Pages.AddAsync(dto.ToModel());
                await DbContext.SaveChangesAsync();
            });

            builder.MapPost("/api/quiz", async (
                [FromServices] DataContext DbContext,
                QuizCreateDto dto) =>
            {
                await DbContext.Quizes.AddAsync(dto.ToModel());
                await DbContext.SaveChangesAsync();
            });

            builder.MapPost("/api/team", async (
                [FromServices] DataContext db,
                TeamCreateDto dto) =>
            {
                var team = dto.ToModel();

                await db.Teams.AddAsync(team);
                await db.SaveChangesAsync();

                return Results.Created($"/api/team/{team.Id}", team);
            });

            builder.MapGet("/api/quiz/{name}", (
                [FromServices] DataContext DbContext,
                string name) =>
            {
                DbContext.Pages.Load();
                return DbContext.Quizes.FirstOrDefault(q => q.Name == name);
            });


            builder.MapGet("/api/teams", ([FromServices] DataContext DbContext) => DbContext.Teams);

            builder.MapPut("/api/team/{id}/{score}", async (Guid id,
                int score,
                [FromServices] DataContext DbContext) =>
            {
                var team = await DbContext.Teams.FindAsync(id);
                team.TotalScore = score;
                await DbContext.SaveChangesAsync();
            });

            builder.MapDelete("/api/teams", async ([FromServices] DataContext DbContext)=>
            {
                DbContext.Teams.RemoveRange(DbContext.Teams);
                await DbContext.SaveChangesAsync();
            });

            return builder;
        }
    }
}
