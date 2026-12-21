using Dapper;
using PrivateSchool.Data;
using PrivateSchool.Models;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PrivateSchool.Services.Form1Service
{
    public class Form1Service : IForm1Service
    {
        private readonly IDapperConnection _dapperConnection;
        private readonly IConfiguration _configuration;
        public Form1Service(IDapperConnection dapperConnection, IConfiguration configuration)
        {
            _dapperConnection = dapperConnection;
            _configuration = configuration;
        }

        public async Task<SideBarData> GetSideBarDataAsync(int appFormId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppFormId", appFormId, DbType.String);
            var result = (await this._dapperConnection.GetAllAsync<SideBarHeads>(
                  "dbo.SPGet_ApplicationFormHeads",
                    parameters,
                  commandType: CommandType.StoredProcedure)).ToList();

            return new SideBarData
            {
                Percentage = result.FirstOrDefault()?.Percentage ?? 0,
                LastUpdated = result.FirstOrDefault()?.LastUpdated ?? "",
                SideBarHeads = result
            };
        }

        public async Task<List<DrodownResponseModel>> LoadDropdownAsync(string operationType)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@OperationType", operationType, DbType.String);
            var result = await this._dapperConnection.GetAllAsync<DrodownResponseModel>(
                  "dbo.SP_GetDropdowns",
                    parameters,
                  commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
    }
}
