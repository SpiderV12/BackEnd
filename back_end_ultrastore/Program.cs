using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using OpenAI.Managers;
using OpenAI.Extensions;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
        options.JsonSerializerOptions.MaxDepth = 64; 
    });
var dbcontextSetting = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>((opation) =>
{
    opation.UseLazyLoadingProxies();
    opation.UseNpgsql(dbcontextSetting);
});

builder.Services.AddSingleton<AccountConncloudinary>();
builder.Services.AddSingleton<IConnectionFactory>((sp) => {
   var Connections =   new ConnectionFactory()
   {
       HostName = "localhost",
       Password = "guest",
       UserName = "guest",
       Port = 5672,
      
        
    };
    return Connections;
});


builder.Services.AddHttpContextAccessor();


builder.Services.Configure<TwilioSettings>(builder.Configuration.GetSection("Twilio"));
builder.Services.AddScoped<TwilioOTP>();  
builder.Services.Configure<Sendgridsetting>(builder.Configuration.GetSection("Twilio_SendGrid"));
builder.Services.AddScoped<SenGridlogic>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = 401;
            return Task.CompletedTask;
        }
        else
        {
            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        }
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = 403;
            return Task.CompletedTask;
        }
        else
        {
            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        }
    };
});



builder.Services.AddIdentityCore<User>(options =>
{

 })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "http://localhost:5086";
        options.Audience = "backendapiGate";
        options.RequireHttpsMetadata = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            NameClaimType = "nameuser",
            RoleClaimType = "roleuser"
        };
    });

   

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy( policy =>
    {
 policy
             .WithOrigins("http://localhost:5173" )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddAuthorization((conf) => {
    {
        conf.AddPolicy("primary", (opation) =>
        {
            opation.RequireAuthenticatedUser();
        });
}
});

builder.Services.AddGraphQLServer()
.AddAuthorization()
    .AddQueryType<Query>()
    .ModifyRequestOptions(opt => opt.IncludeExceptionDetails = true);


var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.Use(async (context, next) =>
{
    if (context.Request.Cookies.TryGetValue("acces_token", out var token))
    {
        context.Request.Headers.Authorization = $"Bearer {token}";
    }
    await next();
});
app.UseAuthentication();
app.UseAuthorization();

app.MapGraphQL("/gql");

app.MapControllers(); 

app.Run();
