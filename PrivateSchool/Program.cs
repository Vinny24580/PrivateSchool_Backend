using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using NLog;
using NLog.Web;
using PrivateSchool.Data;
using PrivateSchool.Services.AccountService;
using PrivateSchool.Services.CaptchaService;
using PrivateSchool.Services.CommonService;
using PrivateSchool.Services.Form1Service;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
try
{
    var AllowSpecificOrigins = "AllowSpecificOrigins";
    // setting up wwwroot dir
    string uploadDir = "wwwroot";
    if (!Directory.Exists(uploadDir))
    {
        Directory.CreateDirectory(uploadDir);
    }
    var builder = WebApplication.CreateBuilder(args);

    ///adding logging service using third party library nlog
    // NLog: Setup NLog for Dependency injection
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy(name: AllowSpecificOrigins,
                          policy =>
                          {
                              policy.WithOrigins("https://stagingpsapi.hryedumis.gov.in","http://localhost:4200", "https://stagingps.hryedumis.gov.in")
                                          .AllowAnyHeader()
                                          .AllowAnyMethod()
                                          .AllowCredentials(); ;
                          });
    });
    builder.Services.AddMemoryCache();
    builder.Services.AddScoped<IDapperConnection, DapperConnection>();
    builder.Services.AddTransient<IAccountService, AccountService>();
    builder.Services.AddTransient<ICommonService, CommonService>();
    builder.Services.AddTransient<ICaptchaService, CaptchaService>();
    builder.Services.AddTransient<IForm1Service, Form1Service>();

    // Adding Authentication  
    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })

    // Adding Jwt Bearer  
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidAudience = builder.Configuration["JWT:ValidAudience"],
            ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"]))
        };
        // Token Revocation Check
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var tokenId = context.Principal?
                    .FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

                if (string.IsNullOrEmpty(tokenId))
                {
                    context.Fail("Token ID missing");
                    return;
                }

                var connection = context.HttpContext
                    .RequestServices
                    .GetRequiredService<IDapperConnection>();

                var parameters = new DynamicParameters();

                parameters.Add("@TokenId", tokenId);

                var isRevoked = await connection.GetAsync<bool>(
                    @"SELECT CAST(
                    CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.RevokedJWTTokens
                        WHERE TokenId = @TokenId
                    )
                    THEN 1
                    ELSE 0
                    END AS BIT)",
                    parameters,
                    commandType: CommandType.Text
                );

                if (isRevoked)
                {
                    context.Fail("Token has been revoked");
                }
            }
        };
    });


    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "PrivateSchool",
            Version = "v1"
        });

        // JWT Bearer Authentication
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "Please insert JWT wiht Bearer into field",
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });

        // Updated security requirement for Swashbuckle 10
        c.AddSecurityRequirement(document =>
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
    });
    builder.Services.Configure<CookiePolicyOptions>(options =>
    {
        options.HttpOnly = Microsoft.AspNetCore.CookiePolicy.HttpOnlyPolicy.Always;
        options.Secure = CookieSecurePolicy.Always;
        options.MinimumSameSitePolicy = SameSiteMode.Lax;
    });
    //builder.Services.AddAntiforgery(options =>
    //{
    //    options.HeaderName = "X-CSRF-Token";
    //    options.Cookie.Name = "MyPrivateSchoolApp.AntiForgery";
    //    options.Cookie.HttpOnly = true;
    //    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    //    options.Cookie.SameSite = SameSiteMode.Lax;
    //});


    var app = builder.Build();
    app.UseMiddleware<NLog.Web.NLogRequestPostedBodyMiddleware>(
        new NLog.Web.NLogRequestPostedBodyMiddlewareOptions());
    //if (app.Environment.IsDevelopment())
    //{
    //    app.UseSwagger();
    //    app.UseSwaggerUI();
    //}
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();
    app.UseRouting();
    app.UseCors(AllowSpecificOrigins);
    app.UseCookiePolicy();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseStaticFiles();
    app.MapControllers();

    app.Run();
}
catch (Exception e)
{
    logger.Error(e, "Stopped program because of exception");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}


