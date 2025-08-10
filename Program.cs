using Microsoft.EntityFrameworkCore;
using AuctionApi.Persistence;
using AuctionApi.Services;
using AuctionApi.Support;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("Default")
         ?? Environment.GetEnvironmentVariable("ConnectionStrings__Default")
         ?? "Host=localhost;Port=5433;Database=DeeDeeAuction;Username=admin;Password=P@ssw0rd";

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(cs));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<AuctionService>();
builder.Services.AddScoped<BidService>();

var app = builder.Build();

if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();

app.UseExceptionHandler(errApp => errApp.Run(ProblemWriter.Write));
app.UseSwagger(); app.UseSwaggerUI();
app.MapGet("/", () => Results.Redirect("/swagger"));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await Seed.RunAsync(db);
}

app.MapGroup("/api/auctions").MapAuctionsEndpoints();
app.MapGroup("/api/bids").MapBidsEndpoints();

app.Run();
