using Microsoft.AspNetCore.Cors;
using MinimalAPISMovies.Entities;
using MinimalAPISMovies.Repositories;
var builder = WebApplication.CreateBuilder(args);

// Services Zone Begin

builder.Services.AddScoped<IGenresRepository, GenresRepository>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(builder.Configuration["allowedOrigins"]!).AllowAnyHeader().AllowAnyMethod();
        // policy.AllowAnyOrigin()
        //       .AllowAnyHeader()
        //       .AllowAnyMethod();
    });
    options.AddPolicy("free", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddOutputCache();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
// Services Zone End

var app = builder.Build();
// Middleware Zone Begin



app.UseSwagger();
app.UseSwaggerUI();

app.UseCors();
app.UseOutputCache();

app.MapGet("/", () => "Hello World");
app.MapGet("/genres", [EnableCors(policyName: "free")] () =>
{
    var genres = new List<Genre>()
    {
        new Genre
        {
            Id = 1,
            Name = "Drama"
        },
        new Genre
        {
            Id = 2,
            Name = "Action"
        },
        new Genre
        {
            Id = 3,
            Name = "Comedy"
        }
    };
    return genres;
}).CacheOutput(c => c.Expire(TimeSpan.FromSeconds(30)));


app.MapPost("/genres", async (Genre genre, IGenresRepository genresRepository) =>
{
    await genresRepository.Create(genre);
    return TypedResults.Created($"/genres/{genre.Id}", genre);
});
// Middleware Zone End

app.Run();
