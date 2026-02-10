using Microsoft.EntityFrameworkCore;
using MoviesAPI.Data;
using MoviesAPI.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MovieContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
       var context =  services.GetRequiredService<MovieContext>();
       await context.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.ToString());
    }
}

app.MapGet("/", () => "Hello World!");

app.MapMoviesEndpoints();

app.UseSwagger();
app.UseSwaggerUI();

app.Run();
