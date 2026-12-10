using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrivateSchool.Data;
using System.Data;

namespace PrivateSchool.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

    private readonly IDapperConnection _dapperConnection;
        public WeatherForecastController(ILogger<WeatherForecastController> logger, IDapperConnection dapperConnection)
        {
            _logger = logger;
            this._dapperConnection = dapperConnection;

        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [HttpGet("GetDesignations")]
        [AllowAnonymous]
        public async Task<ActionResult> GetDesignations()
        {
            try
            {

                var dbparams = new DynamicParameters();

                var result = await _dapperConnection.GetAllAsync<DesignationModel>("p_GetOfficersDesignationsForSchoolAdopt", dbparams, commandType: CommandType.StoredProcedure);
                if (result != null)
                {
                    return StatusCode(200, new { status = true, response = result });
                }


                return StatusCode(400, new { status = false, response = new { }, message = "Something went wrong" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = false, message = "Server Error", response = new { msg = ex.Message } });
            }
        }
    }
    public class DesignationModel
    {
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
    }
}
