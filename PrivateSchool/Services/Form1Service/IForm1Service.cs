using PrivateSchool.Models;

namespace PrivateSchool.Services.Form1Service
{
    public interface IForm1Service
    {
     Task<List<DrodownResponseModel>> LoadDropdownAsync(string operationType);
     Task<SideBarData> GetSideBarDataAsync(int appFormId);
    }
}
