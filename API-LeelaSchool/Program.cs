using Serilog;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Host.UseSerilog((context, loggerConfiguration) =>
    loggerConfiguration
        .WriteTo.Console()
        .WriteTo.File("logs/apischool.txt", rollingInterval: RollingInterval.Day));

// Add CORS service with proper origin handling
builder.Services.AddCors(options => {
    options.AddPolicy(MyAllowSpecificOrigins, policy => {
        policy.WithOrigins("https://leelasschool.com","https://www.leelasschool.com", "http://localhost:3000", "https://webapi.leelasschool.com")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

var app = builder.Build();
app.UseStaticFiles();

// Enable middleware in the correct order
app.UseCors(MyAllowSpecificOrigins); // ✅ Ensure CORS runs before Authorization
app.UseRouting();                    // ✅ Route handling before controllers
app.UseAuthorization();               // ✅ Authorization middleware in proper order

// Ensure preflight (`OPTIONS`) requests are handled properly
app.UseEndpoints(endpoints => {
    endpoints.MapControllers();
});

// Enable Swagger only in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();