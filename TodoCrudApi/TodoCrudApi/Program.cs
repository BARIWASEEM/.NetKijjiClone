using Microsoft.EntityFrameworkCore;
using TodoCrudApi.Data;
using TodoCrudApi.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApiContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

// After app.UseCors("AllowAngular"); and app.MapControllers();:
app.MapHub<ListingsHub>("/hubs/listings");
}

app.UseStaticFiles();
app.UseCors("AllowAngular");

app.MapControllers();

app.Run();
