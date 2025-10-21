using Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

// -------------------- CORS --------------------
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins(
                              "http://localhost:5500",
                              "http://127.0.0.1:5501",
                              "http://127.0.0.1:5500",
                              "http://127.0.0.1:3000",
                              "https://tu-frontend-produccion.vercel.app"
                          )
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                      });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var ConetionString = builder.Configuration["ConectionString"];
builder.Services.AddDbContext<AppDbContext>(option => option.UseSqlServer(ConetionString));

// -------------------- JWT Placeholder --------------------
// Cuando tengamos el microservicio de usuarios, descomentar y configurar JWT
// var jwtSecretKey = builder.Configuration["Jwt:secretKey"];
// var key = Encoding.UTF8.GetBytes(jwtSecretKey);
// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.RequireHttpsMetadata = true;
//     options.SaveToken = true;
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuerSigningKey = true,
//         IssuerSigningKey = new SymmetricSecurityKey(key),
//         ValidateIssuer = false,
//         ValidateAudience = false,
//         ValidateLifetime = true,
//         ClockSkew = TimeSpan.Zero
//     };
// });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors(MyAllowSpecificOrigins);

// -------------------- JWT Placeholder --------------------
// app.UseAuthentication();

app.UseAuthorization();

// Manejo global de excepciones
//app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.Run();

