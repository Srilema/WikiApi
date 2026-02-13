var builder = WebApplication.CreateBuilder(args);

// JWT Authentication
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = "https://cognito-idp.eu-west-1.amazonaws.com/eu-west-3_MYEylsbaB";
        options.Audience = "757v4ven0n96be0rsbq66968ev"; // Cognito App client ID
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Middlewares
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/secure", [Microsoft.AspNetCore.Authorization.Authorize] () => "Access granted");

app.Run();
