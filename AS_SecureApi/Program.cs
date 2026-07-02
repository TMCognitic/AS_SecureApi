using Scalar.AspNetCore;
using Tools.Security.AspNet;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCustomSecurity(o =>
{
    o.EnableCors = true;
    o.AddOrigins(new Uri("https://localhost:7155"));
    //o.AddHeaders(new HeaderInfo("X-MyCustomHeader", s => Guid.TryParse(s, out _)),
    //    new HeaderInfo("User-Agent"));
    o.AllowedMethods = Methods.Get;

    o.RaterLimitEnable = true;
    o.RateLimiting.MaxRequestsPerMinute = 2;
    o.RateLimiting.BlockDurationMinutes = 2;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCustomSecurity();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
