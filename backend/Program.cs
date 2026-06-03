
using System.Security.Cryptography.Xml;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using Estacionamento.Data;
using Estacionamento.Services;
using Estacionamento.Seeds;


var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<AppDbContext>(options =>{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});


builder.Services.AddCors(options =>{
    
    options.AddPolicy("politica", policy =>{
        
        policy.WithOrigins(
            "https://localhost:3000",
            "http://localhost:3000",
            "http://localhost:5173",
            "https://localhost:5173",
            "http://localhost:5174",
            "https://localhost:5174",
            "http://localhost:5175",
            "https://localhost:5175"
        )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        
        var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:key"] ?? "sua-chave-secreta-aqui");

        
        options.TokenValidationParameters = new TokenValidationParameters{
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ClockSkew = TimeSpan.Zero
        };
    });


builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(s => {
    
    s.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Estacionamento",
        Version = "v1",
        Description = "API completa para gerenciamento de estacionamento",
        Contact = new OpenApiContact
        {
            Name = "Seu Nome",
            Email = "seu.email@example.com"
        }
    });

    
    s.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme{
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "Jwt",
        Description = "Insira o token JWT aqui"
    });
        
    
    s.AddSecurityRequirement(new OpenApiSecurityRequirement{{
        new OpenApiSecurityScheme{
            Reference = new OpenApiReference{
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        },
        Array.Empty<string>()
    }});

    
    var xmlFile = Path.Combine(AppContext.BaseDirectory, "Estacionamento.xml");
    if (File.Exists(xmlFile))
    {
        s.IncludeXmlComments(xmlFile);
    }
});


builder.Services.AddSingleton<TokenService>();


var app = builder.Build();


if (app.Environment.IsDevelopment()){
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Estacionamento v1");
        c.RoutePrefix = "swagger";
        c.DefaultModelsExpandDepth(2);
    });
}


app.UseHttpsRedirection();


app.UseCors("politica");

app.UseAuthentication();

app.UseAuthorization();


app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    
    await DataSeeder.SeedDataAsync(dbContext);
}


app.Run();
