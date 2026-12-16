using Dapper;
using PrivateSchool.Data;
using PrivateSchool.Models;
using System.Data;

namespace PrivateSchool.Services.CommonService
{
    public class CommonService : ICommonService
    {
        private readonly IDapperConnection _dapperConnection;
        public CommonService(IDapperConnection dapperConnection)
        {
            _dapperConnection = dapperConnection;
        }
        public async Task<List<DrodownResponseModel>> GetStatesAsync()
        {
            var parameters = new DynamicParameters();
            var result = await _dapperConnection.GetAllAsync<DrodownResponseModel>(
                  "dbo.sp_GetStates",
                    parameters,
                  commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
        public async Task<List<DrodownResponseModel>> GetDistrictAsync(int StateLGDCode)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@StateLGDCode", StateLGDCode, DbType.Int32);
            var result = await _dapperConnection.GetAllAsync<DrodownResponseModel>(
                  "dbo.sp_GetDistrict",
                    parameters,
                  commandType: CommandType.StoredProcedure);

            return result.ToList();
        }

       
    }
}
