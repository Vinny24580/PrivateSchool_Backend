using PrivateSchool.DTO.Form1;
using PrivateSchool.Models;
using static PrivateSchool.Data.DapperConnection;

namespace PrivateSchool.Services.Form1Service
{
    public interface IForm1Service
    {
        Task<List<DrodownResponseModel>> LoadDropdownAsync(string operationType);
        Task<SideBarData> GetSideBarDataAsync(int appFormId);

        #region Save Form
        Task<ResultMessage<long>> SaveGeneralDetailsAsync(Form1GeneralDetailsDto model,int AppFormId, long userId,string ipAddress);
        Task<dynamic?> GetForm1SectionDetailsAsync(long appId, int appFormId, long userId, string headCode);
        Task<string> SaveMgmtCommitteeAsync(Form1PartMgmtComm model);
        Task<string> SaveMgmtCommitteeMembersAsync(MgmtCommitteeMemberDto model, int AppFormId);
        Task<List<MgmtCommitteeMemberResponse>> GetMgmtCommMemberAsync(long AppId);
        Task<string> DeleteMgmtCommMember(RemoveCommitteeMemberDto model);
        #endregion
    }
}
