using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using TradeCapture;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<TradeDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ITradeRepository,SQLiteTradeRepository>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapGet("/trades", async (ITradeRepository repo) => 
{
    var TradeList = await repo.GetAllTrades();
    return Results.Ok(TradeList);
})
.WithName("GetAllTrades");

app.MapGet("/trades/{id}", async (int id, ITradeRepository repo) =>
{
    var result = await repo.GetTradeById(id);
    return Results.Ok(result);
});


app.MapPost("/trades", async ([FromBody] Trade trade, ITradeRepository repo) =>
{
    if(trade == null)
    {
        return Results.BadRequest("No trade found in body");
    }
    else if(trade.Quantity <= 0)
    {
        return Results.BadRequest("Quantity must be > 0");
    }
    else if(trade.Price <= 0)
    {
        return Results.BadRequest("Price must be at least 0");
    }
    else if(trade.Instrument == "" || trade.Instrument == null)
    {
        return Results.BadRequest("Instrument field can not be empty");
    }
    else if (DateTime.Compare(trade.TimeStamp, DateTime.Now) > 0) 
    {
        return Results.BadRequest("Timestamp cannot be in the future");
    }
    else
    {
        await repo.AddTrade(trade);
        return Results.Created($"/trades/{trade.Id}", trade);
    }
}).WithName("AddTrade");

app.Run();






