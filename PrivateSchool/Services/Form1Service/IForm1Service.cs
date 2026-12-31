using PrivateSchool.DTO.Form1;
using PrivateSchool.Models;
using static PrivateSchool.Data.DapperConnection;

namespace PrivateSchool.Services.Form1Service
{
    public interface IForm1Service
    {
        #region Common Form1
        Task<List<DrodownResponseModel>> LoadDropdownAsync(string operationType);
        Task<SideBarData> GetSideBarDataAsync(int appFormId);
        #endregion

        #region General Detail
        Task<ResultMessage<long>> SaveGeneralDetailsAsync(Form1GeneralDetailsDto model,int AppFormId, long userId,string ipAddress);
        Task<dynamic?> GetForm1SectionDetailsAsync(long appId, int appFormId, long userId, string headCode);

        #endregion

        #region Mgmt Committe
        Task<string> SaveMgmtCommitteeAsync(Form1PartMgmtComm model);
        Task<string> SaveMgmtCommitteeMembersAsync(MgmtCommitteeMemberDto model, int AppFormId);
        Task<List<MgmtCommitteeMemberResponse>> GetMgmtCommMemberAsync(long AppId);
        Task<string> DeleteMgmtCommMember(RemoveCommitteeMemberDto model);
        #endregion

        #region Property Details
        Task<string> SaveLandDetailsAsync(Form1LandDetailDto model);
        Task<string> SaveBuildingDetailsAsync(Form1BuildingDetailDto model);

        #endregion
        #region Class Rooms Details
        Task<string> SaveClassRoomsAsync(ClassRoomDetailsDTO model);
        Task<string> DeleteClassRoomsAsync(RemoveRoomDetailsDto model);
        #endregion

        #region Staff
        Task<string> SaveStaffStatementAsync(Form1StaffStatementDTO model);
        Task<string> SaveStaffDetailsAsync(Form1StaffDetailsDTO model);
        Task<string> DeleteStaffDetailsAsync(RemoveStaffDetailsDto model);

        #endregion
    }
}
