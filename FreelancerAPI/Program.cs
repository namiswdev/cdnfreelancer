using Microsoft.EntityFrameworkCore;
using FreelancerAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel to use specific port
builder.WebHost.ConfigureKestrel(options => {
    options.ListenAnyIP(5050);
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddAuthorization();

builder.Services.AddScoped<FreelancerAPI.Domain.Interfaces.IFreelancerRepository, FreelancerAPI.Infrastructure.Repositories.FreelancerRepository>();
builder.Services.AddScoped<FreelancerAPI.Application.Services.FreelancerService>();

// Configure MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Comment out HTTPS redirection since we haven't configured SSL certificates
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
