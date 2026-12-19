using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Infrastructure;
using Infrastructure.Repositories;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar Controllers para API
builder.Services.AddControllers(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.Filters.Add(new AuthorizeFilter(policy));

})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter());
});

// 2. Configurar o Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Eletricista Alexandre API",
        Version = "v1"
    });


    // XML Documentation
    var arquivoSwagger = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var caminhoXml = Path.Combine(AppContext.BaseDirectory, arquivoSwagger);

    if (File.Exists(caminhoXml))
    {
        options.IncludeXmlComments(caminhoXml);
    }


    // JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Digite: Bearer {seu_token}"
    });


    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] =
                new List<string>()
        });
});

// 3. Confugurar autenticação/autorização
var jwtSecret = builder.Configuration["JwtSettings:Secret"];
var key = Encoding.ASCII.GetBytes(jwtSecret!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JwtSettings:Audience"]
    };
});

builder.Services.AddAuthorization();

// 3. Banco de Dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4. Injeção de Dependências - Repositórios
builder.Services.AddScoped<INiveisDificuldadeRepository, NiveisDificuldadeRepository>();
builder.Services.AddScoped<IAgendaVisitasRepository, AgendaVisitasRepository>();
builder.Services.AddScoped<ICatalogoMateriaisRepository, CatalogoMateriaisRepository>();
builder.Services.AddScoped<ICatalogoServicosRepository, CatalogoServicosRepository>();
builder.Services.AddScoped<ICategoriaMateriaisRepository, CategoriaMateriaisRepository>();
builder.Services.AddScoped<IClientesRepository, ClientesRepository>();
builder.Services.AddScoped<ICustosAdicionaisRepository, CustosAdicionaisRepository>();
builder.Services.AddScoped<IEnderecosClientesRepository, EnderecosClientesRepository>();
builder.Services.AddScoped<IFaturamentoParcelasRepository, FaturamentoParcelasRepository>();
builder.Services.AddScoped<IFaturamentoRepository, FaturamentoRepository>();
builder.Services.AddScoped<IOrcamentoMateriaisRepository, OrcamentoMateriaisRepository>();
builder.Services.AddScoped<IOrcamentoServicosRepository, OrcamentoServicosRepository>();
builder.Services.AddScoped<IOrcamentosRepository, OrcamentosRepository>();
builder.Services.AddScoped<IRegrasDeslocamentoRepository, RegrasDeslocamentoRepository>();
builder.Services.AddScoped<IUsuariosRepository, UsuariosRepository>();
builder.Services.AddScoped<IResetSenhaCodigosRepository, ResetSenhaCodigosRepository>();

// 5. Injeção de Dependências - Services
builder.Services.AddScoped<INiveisDificuldadeService, NiveisDificuldadeService>();
builder.Services.AddScoped<IAgendaVisitasService, AgendaVisitasService>();
builder.Services.AddScoped<ICatalogoMateriaisService, CatalogoMateriaisService>();
builder.Services.AddScoped<ICatalogoServicosService, CatalogoServicosService>();
builder.Services.AddScoped<ICategoriaMateriaisService, CategoriaMateriaisService>();
builder.Services.AddScoped<IClientesService, ClientesService>();
builder.Services.AddScoped<ICustosAdicionaisService, CustosAdicionaisService>();
builder.Services.AddScoped<IEnderecosClientesService, EnderecosClientesService>();
builder.Services.AddScoped<IFaturamentoParcelasService, FaturamentoParcelasService>();
builder.Services.AddScoped<IFaturamentoService, FaturamentoService>();
builder.Services.AddScoped<IOrcamentoMateriaisService, OrcamentoMateriaisService>();
builder.Services.AddScoped<IOrcamentoServicosService, OrcamentoServicosService>();
builder.Services.AddScoped<IOrcamentosService, OrcamentosService>();
builder.Services.AddScoped<IRegrasDeslocamentoService, RegrasDeslocamentoService>();
builder.Services.AddScoped<IUsuariosServices, UsuariosService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<TokenService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // O endereço exato do seu Angular
              .AllowAnyHeader()  // Permite qualquer tipo de cabeçalho
              .AllowAnyMethod(); // Permite GET, POST, PUT, DELETE, etc.
    });
});

var app = builder.Build();

// ESSA LINHA É OBRIGATÓRIA para liberar o acesso à pasta wwwroot via URL
app.UseStaticFiles();

// 6. Configurar o Pipeline HTTP e o Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Minha API v1");
        c.RoutePrefix = string.Empty; // Faz o Swagger abrir direto na raiz (ex: https://localhost:xxxx/)
    });
}
app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("PermitirFrontend");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();