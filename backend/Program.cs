// ============================================================================
// ARQUIVO: Program.cs - Configuração Principal da API ASP.NET Core
// ============================================================================
// Este arquivo configura toda a pipeline da aplicação ASP.NET Core:
// - Dependency Injection (injeção de dependências)
// - Configuração do banco de dados
// - Autenticação e Autorização
// - CORS (Cross-Origin Resource Sharing)
// - Swagger/OpenAPI para documentação
// - Middleware (processadores de requisição)
// ============================================================================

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

// Criar o builder da aplicação (responsável por configurar a aplicação)
var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// 1. CONFIGURAÇÃO DO BANCO DE DADOS
// ============================================================================
// Obtém a string de conexão do arquivo appsettings.json
// A string de conexão contém informações de host, usuário, senha e banco de dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registra o DbContext (classe que gerencia a comunicação com o banco)
// UseMySql especifica que vamos usar MySQL como banco de dados
// Especificamos a versão do MySQL manualmente para evitar tentativa de conexão durante inicialização
builder.Services.AddDbContext<AppDbContext>(options =>{
    options.UseMySql(connectionString, new MariaDbServerVersion(new Version(10, 5, 0)));
});

// ============================================================================
// 2. CONFIGURAÇÃO DE CORS (Cross-Origin Resource Sharing)
// ============================================================================
// CORS permite que aplicações de outras origens acessem nossa API
// Sem CORS, o navegador bloquearia requisições entre domínios diferentes
builder.Services.AddCors(options =>{
    // Criamos uma política chamada "politica" que será usada globalmente
    options.AddPolicy("politica", policy =>{
        // Defina as origens permitidas (onde a aplicação frontend pode estar)
        policy.WithOrigins(
            "https://localhost:3000",      // React em produção HTTPS
            "http://localhost:3000",       // React em desenvolvimento HTTP
            "http://localhost:5173",       // Vite em desenvolvimento HTTP
            "https://localhost:5173",      // Vite em produção HTTPS
            "http://localhost:5174",       // Vite porta alternativa
            "https://localhost:5174"       // Vite porta alternativa HTTPS
        )
            .AllowAnyHeader()              // Permite qualquer header (Content-Type, Authorization, etc)
            .AllowAnyMethod()              // Permite qualquer método HTTP (GET, POST, PUT, DELETE)
            .AllowCredentials();           // Permite envio de cookies e credenciais
    });
});

// ============================================================================
// 3. CONFIGURAÇÃO DE AUTENTICAÇÃO JWT (JSON Web Token)
// ============================================================================
// JWT é um padrão de token criptografado para autenticação segura
// O usuário faz login recebendo um token e usa esse token em requisições futuras
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        // Obtém a chave secreta do arquivo de configuração
        // Essa chave é usada para assinar e validar o token
        var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:key"] ?? "sua-chave-secreta-aqui");

        // Configurar como validar os tokens recebidos
        options.TokenValidationParameters = new TokenValidationParameters{
            ValidateIssuer = false,            // Não valida quem emitiu o token (poderia validar)
            ValidateAudience = false,          // Não valida para quem é o token (poderia validar)
            ValidateIssuerSigningKey = true,   // IMPORTANTE: valida se o token foi assinado com nossa chave
            IssuerSigningKey = new SymmetricSecurityKey(key), // Nossa chave para validar
            ClockSkew = TimeSpan.Zero          // Exatidão de tempo (sem tolerância)
        };
    });

// ============================================================================
// 4. REGISTRO DE SERVIÇOS (Dependency Injection)
// ============================================================================
// AddControllers: registra todos os controllers para processar requisições
builder.Services.AddControllers();

// AddEndpointsApiExplorer: permite que o Swagger encontre todos os endpoints
builder.Services.AddEndpointsApiExplorer();

// ============================================================================
// 5. CONFIGURAÇÃO DO SWAGGER/OpenAPI
// ============================================================================
// Swagger gera documentação interativa automaticamente a partir do código
// É como um "manual vivo" que mostra todos os endpoints e como usá-los
builder.Services.AddSwaggerGen(s => {
    // Defini informações básicas do Swagger
    s.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "API Estacionamento",           // Nome da API
        Version = "v1",                         // Versão da API
        Description = "API completa para gerenciamento de estacionamento", // Descrição
        Contact = new OpenApiContact            // Informações de contato
        {
            Name = "Seu Nome",
            Email = "seu.email@example.com"
        }
    });

    // Configurar segurança JWT no Swagger
    // Isso permite fazer login e testar endpoints protegidos dentro do Swagger
    s.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme{
        Type = SecuritySchemeType.Http,        // Tipo de segurança HTTP
        Scheme = "bearer",                     // Esquema Bearer
        BearerFormat = "Jwt",                  // Formato JWT
        Description = "Insira o token JWT aqui" // Descrição
    });
        
    // Adicionar o requisito de segurança em todos endpoints protegidos
    s.AddSecurityRequirement(new OpenApiSecurityRequirement{{
        new OpenApiSecurityScheme{
            Reference = new OpenApiReference{
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        },
        Array.Empty<string>()
    }});

    // Incluir comentários XML se o arquivo de documentação existir
    // Os comentários ///<summary> aparecem no Swagger
    var xmlFile = Path.Combine(AppContext.BaseDirectory, "Estacionamento.xml");
    if (File.Exists(xmlFile))
    {
        s.IncludeXmlComments(xmlFile);
    }
});

// ============================================================================
// 6. REGISTRO DO TOKENSERVICE (Serviço de Geração de Token)
// ============================================================================
// AddSingleton = cria uma única instância durante toda vida da aplicação
// TokenService gera tokens JWT quando usuário faz login
builder.Services.AddSingleton<TokenService>();

// ============================================================================
// 7. BUILD DA APLICAÇÃO
// ============================================================================
// Constrói a aplicação com todas as configurações feitas acima
var app = builder.Build();

// ============================================================================
// 8. CONFIGURAÇÃO DO PIPELINE HTTP (Middleware)
// ============================================================================
// Pipeline = sequência de processadores que tratam cada requisição
// Ordem importa! Autenticação deve vir antes de Autorização, etc

// Em ambiente de desenvolvimento, ativar Swagger
if (app.Environment.IsDevelopment()){
    app.UseSwagger();                         // Ativa o gerador de especificação Swagger
    app.UseSwaggerUI(c =>                     // Ativa a UI (interface visual) do Swagger
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Estacionamento v1"); // URL da especificação
        c.RoutePrefix = "swagger";            // Swagger fica em /swagger
        c.DefaultModelsExpandDepth(2);        // Mostrar schemas (modelos) com 2 níveis de profundidade
    });
}

// HTTPS Redirection: força usar HTTPS em vez de HTTP (segurança)
app.UseHttpsRedirection();

// Aplicar a política CORS configurada anteriormente
// Sem isso, requisições de outras origens seriam bloqueadas
app.UseCors("politica");

// ============================================================================
// 9. AUTENTICAÇÃO E AUTORIZAÇÃO
// ============================================================================
// UseAuthentication: valida o token JWT recebido
// DEVE VIR ANTES de UseAuthorization!
app.UseAuthentication();

// UseAuthorization: verifica se o usuário tem permissão para acessar o recurso
app.UseAuthorization();

// ============================================================================
// 10. MAPEAMENTO DE CONTROLLERS
// ============================================================================
// Registra todos os controllers e suas rotas
// Cada método com [HttpGet], [HttpPost], etc vira um endpoint
app.MapControllers();

// ============================================================================
// 11. DATA SEEDING (População de Dados Iniciais)
// ============================================================================
// Essa seção executa o DataSeeder quando a aplicação inicia
// Cria dados de teste automaticamente (usuários, vagas, etc)
using (var scope = app.Services.CreateScope())  // Criar um escopo de serviços (isolado)
{
    // Obter o DbContext do service provider
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // Executar o seeding de forma assíncrona
    // Isso verifica se dados já existem, se não, cria usuários e vagas de teste
    await DataSeeder.SeedDataAsync(dbContext);
}

// ============================================================================
// 12. EXECUTAR A APLICAÇÃO
// ============================================================================
// Inicia a aplicação e começa a escutar requisições HTTP
app.Run();
