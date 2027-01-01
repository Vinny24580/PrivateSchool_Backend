using PrivateSchool.DTO;
using PrivateSchool.DTO.Form1;
using PrivateSchool.Models;
using static PrivateSchool.Data.DapperConnection;

namespace PrivateSchool.Services.Form1Service
{
    public interface IForm1Service
    {
        #region Common Form1
        Task<List<DrodownResponseModel>> LoadDropdownAsync(string operationType);
        Task<SideBarData> GetSideBarDataAsync(int appFormId, long appId, long userId);
        #endregion

        #region General Detail
        Task<ResultMessage<long>> SaveGeneralDetailsAsync(Form1GeneralDetailsDto model,int AppFormId, long userId,string ipAddress);
        Task<dynamic?> GetForm1SectionDetailsAsync(long appId, int appFormId, long userId, string headCode);

        #endregion

        #region Mgmt Committe
        Task<string> SaveMgmtCommitteeAsync(Form1PartMgmtComm model, long userId, string ipAddress);
        Task<string> SaveMgmtCommitteeMembersAsync(MgmtCommitteeMemberDto model, int AppFormId, long userId, string ipAddress);
        Task<List<MgmtCommitteeMemberResponse>> GetMgmtCommMemberAsync(long AppId);
        Task<string> DeleteMgmtCommMember(RemoveCommitteeMemberDto model);
        #endregion

        #region Property Details
        Task<string> SaveLandDetailsAsync(Form1LandDetailDto model, long userId, string ipAddress);
        Task<string> SaveBuildingDetailsAsync(Form1BuildingDetailDto model, long userId, string ipAddress);

        #endregion
        #region Class Rooms Details
        Task<string> SaveClassRoomsAsync(ClassRoomDetailsDTO model, long userId, string ipAddress);
        Task<string> DeleteClassRoomsAsync(RemoveRoomDetailsDto model);
        #endregion

        #region Staff
        Task<string> SaveStaffStatementAsync(Form1StaffStatementDTO model, long userId, string ipAddress);
        Task<string> SaveStaffDetailsAsync(Form1StaffDetailsDTO model, long userId, string ipAddress);
        Task<string> DeleteStaffDetailsAsync(RemoveStaffDetailsDto model);

        #endregion
        #region Fee Structure
        Task<string> SaveFeeStructureAsync(FeeStructureDTO model,long userId, string ipAddress);
        Task<string> SaveFeeDetailsAsync(FeeDetailDTO model, long userId,string ipAddress);
        Task<string> DeleteFeeDetailsAsync(RemoveFeeDetailsDto model);
        #endregion
        #region Enclosures
        Task<IEnumerable<Form1EnclosureDto>>GetEnclosureDetailsAsync(long appId, long userId);
        Task<string> SaveEnclosureAsync(SaveEnclosureDTO model);
        Task<EnclosureDocumentDownload> DownloadEnclosureAsync(long appId,long userId,long documentId, int AppFormId);
        #endregion
    }
}
