using NLog;
using NLog.Web;
using Microsoft.OpenApi;
using PrivateSchool.Data;
using PrivateSchool.Services.AccountService;
using PrivateSchool.Services.CommonService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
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


    builder.Services.AddCors(options =>
    {
        options.AddPolicy(name: AllowSpecificOrigins,
                          policy =>
                          {
                              policy.WithOrigins("https://stagingpsapi.hryedumis.gov.in","https://localhost:44389")
                                          .AllowAnyHeader()
                                          .AllowAnyMethod()
                                          .AllowCredentials(); ;
                          });
    });
    builder.Services.AddScoped<IDapperConnection, DapperConnection>();
    builder.Services.AddTransient<IAccountService, AccountService>();
    builder.Services.AddTransient<ICommonService, CommonService>();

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
            Description = "Enter your JWT token here.",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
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


