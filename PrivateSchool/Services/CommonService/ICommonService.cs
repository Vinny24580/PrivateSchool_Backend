using PrivateSchool.Models;

namespace PrivateSchool.Services.CommonService
{
    public interface ICommonService
    {
        Task<List<DrodownResponseModel>> GetStatesAsync();
        Task<List<DrodownResponseModel>> GetDistrictAsync(int StateLGDCode);
    }
}
