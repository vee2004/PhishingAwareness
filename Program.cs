var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Register the DBManager for SQL Server connections
builder.Services.AddScoped<PhishingAwareness.DataAccess.DBManager>();
builder.Services.AddScoped<PhishingAwareness.DataAccess.PhishingAwarenessDataAccess>();
builder.Services.AddScoped<PhishingAwareness.BusinessLogic.PhishingAwarenessBusinessLogic>();
builder.Services.AddScoped<PhishingAwareness.Services.PhishingAwarenessService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();