using HelpDesk.Api.Data;
using HelpDesk.Api.Data.Mapping;
using HelpDesk.Api.Data.Models;
using HelpDesk.Api.Data.Repositories;
using HelpDesk.Api.Data.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

#region Global Variables
IConfigurationManager _configurationManager = builder.Configuration;
IWebHostEnvironment _webHostEnvironment = builder.Environment;
#endregion Global Variables

#region AppSettings Files
builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
	.AddJsonFile($"appsettings.{_webHostEnvironment.EnvironmentName}.json", optional: true)
	.AddEnvironmentVariables();
#endregion AppSettings Files

#region Global Settings
builder.Services.Configure<SqlServerConfig>(_configurationManager.GetSection("SqlServerConfig"));
builder.Services.Configure<HelpDeskApiSettings>(_configurationManager.GetSection("HelpDeskApiSettings"));
#endregion Global Settings

#region CORS
builder.Services.AddCors(options =>
{
	var helpDeskClientUrl = _configurationManager["HelpDeskApiSettings:HelpDeskClientUrl"];

	options.AddDefaultPolicy(builder =>
	{
		builder.WithOrigins(helpDeskClientUrl).AllowAnyMethod().AllowAnyHeader();
	});
});
#endregion CORS

#region HttpClient
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSingleton<HttpClient>();
#endregion HttpClient

#region Swagger
builder.Services.AddSwaggerGen(opt =>
{
	opt.SwaggerDoc("v1", new OpenApiInfo
	{
		Title = "HelpDesk.Api.UI",
		Version = "v1",
		Description = "Web API for Managing HelpDesk",
		Contact = new OpenApiContact
		{
			Name = "Alejandro Larios Acevedo",
			Email = "macdroopy@eldebugger.com",
		}
	});

	opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		BearerFormat = "JWT",
		Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
		In = ParameterLocation.Header,
		Name = "Authorization",
		Scheme = "bearer",
		Type = SecuritySchemeType.Http
	});


	opt.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
			},
			Array.Empty<string>()
		}
	});

	var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
	opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

	var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
	var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
	opt.IncludeXmlComments(xmlPath);
});
#endregion Swagger

#region Database
string connectionString = _configurationManager["SqlServerConfig:ConnectionString"];
//builder.Services.AddDbContext<HelpDeskDbContext>(opts => opts.UseSqlServer(connectionString));
//builder.Services.AddDbContext<HelpDeskDbContext>(options => options.UseSqlServer(_configurationManager["SqlServerConfig:ConnectionString"], x => x.MigrationsAssembly("HelpDesk.Api.Data")));
builder.Services.AddDbContext<HelpDeskDbContext>(options => options.UseSqlServer(_configurationManager["SqlServerConfig:ConnectionString"], x => x.MigrationsAssembly(typeof(HelpDeskDbContext).Assembly.FullName)));
#endregion Database

#region Identity Options
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
	options.Password.RequireDigit = true;
	options.Password.RequireUppercase = true;
	options.Password.RequiredLength = 7;
	options.SignIn.RequireConfirmedEmail = false;
	options.User.RequireUniqueEmail = true;
}).AddEntityFrameworkStores<HelpDeskDbContext>().AddTokenProvider<DataProtectorTokenProvider<User>>(TokenOptions.DefaultProvider);
#endregion Identity Options

#region AutoMapper
builder.Services.AddAutoMapper(typeof(UserRegistrationDtoProfile));
builder.Services.AddAutoMapper(typeof(UserDtoProfile));
#endregion AutoMapper

#region Elmah
//builder.Services.AddElmah<XmlFileErrorLog>(options =>
//{
//	options.LogPath = "~/Elmahlog";
//});
#endregion Elmah

#region JWT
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
		IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
		ValidAudience = builder.Configuration["Jwt:Audience"], 
		ValidIssuer = builder.Configuration["Jwt:Issuer"],
		ValidateAudience = true,
		ValidateIssuer = true,
		ValidateIssuerSigningKey = true,
		ValidateLifetime = true,
	};
});

builder.Services.AddAuthorization();
#endregion JWT

#region Custom Interfaces
builder.Services.AddTransient<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IUsersRepository, UsersRepository>();
// Register token service as singleton since configuration is immutable at runtime
builder.Services.AddSingleton<HelpDesk.Api.UI.Services.ITokenService, HelpDesk.Api.UI.Services.TokenService>();
#endregion Custom Interfaces

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
//HelpDeskDbContext dbcontext = app.Services.GetRequiredService<HelpDeskDbContext>();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
	
	//app.UseElmahExceptionPage();
	//dbcontext.Database.EnsureCreated();
}
else
{
	app.UseSwagger();
	app.UseSwaggerUI();
   
	//app.UseElmahExceptionPage();
	//dbcontext.Database.EnsureCreated();
}

var _loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
var currentDirectory = Directory.GetCurrentDirectory();
_loggerFactory.AddFile($"{currentDirectory}\\wwwroot\\Logs\\HelpDesk.Api.txt");

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
//app.UseElmah();
app.MapControllers();
app.Run();
//hostingModel = "inprocess"
//hostingModel = "OutOfProcess"
//dotnet nuget locals all --clear