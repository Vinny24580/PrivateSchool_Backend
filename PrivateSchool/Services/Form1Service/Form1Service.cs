using Dapper;
using PrivateSchool.Data;
using PrivateSchool.DTO;
using PrivateSchool.DTO.Form1;
using PrivateSchool.Models;
using PrivateSchool.Models.Response;
using System.Buffers.Text;
using System.Data;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text.Json;
using static PrivateSchool.Data.DapperConnection;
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


        #region Common Form1
        public async Task<SideBarData> GetSideBarDataAsync(int appFormId,long appId ,long userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppFormId", appFormId, DbType.String);
            parameters.Add("@AppId", appId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            var result = (await this._dapperConnection.GetAllAsync<SideBarHeads>(
                  "dbo.SPGet_ApplicationFormHeads",
                    parameters,
                  commandType: CommandType.StoredProcedure)).ToList();

            return new SideBarData
            {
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
        #endregion

        #region General Detail
        public async Task<ResultMessage<long>> SaveGeneralDetailsAsync(Form1GeneralDetailsDto model, int AppFormId, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@AppFormId", AppFormId, DbType.Int32);
            parameters.Add("@IPAddress", ipAddress,DbType.String);
            parameters.Add("@PriSchoolEstbType", model.PriSchoolEstbType, DbType.Int32);
            parameters.Add("@NameOfSchool", model.NameOfSchool, DbType.String);
            parameters.Add("@Stage", model.Stage, DbType.Int32);
            parameters.Add("@ClassRange",model.ClassRangeId, DbType.Int32);
            parameters.Add("@Streams", model.Streams, DbType.String);
            parameters.Add("@ProvisionalRecoGrantBy", model.ProvisionalRecoGrantBy, DbType.Int32);
            parameters.Add("@ProvisionalRecoOrderNo", model.ProvisionalRecoOrderNo, DbType.String);
            parameters.Add("@ProvisionalRecoOrderDate", model.ProvisionalRecoOrderDate, DbType.String);
            parameters.Add("@CdBlock", model.CdBlock, DbType.String);
            parameters.Add("@AssembConstituency", model.AssembConstituency, DbType.String);
            parameters.Add("@Mobile", model.Mobile, DbType.String);
            parameters.Add("@TeleNum", model.TeleNum, DbType.String);
            parameters.Add("@Email", model.Email, DbType.String);
            parameters.Add("@Address", model.Address, DbType.String);
            parameters.Add("@SectorMohalla", model.SectorMohalla, DbType.String);
            parameters.Add("@CityTownVillage", model.CityTownVillage, DbType.String);
            parameters.Add("@AreaType", model.AreaType, DbType.Int32);
            parameters.Add("@AreaPlotNo", model.AreaPlotNo, DbType.String);
            parameters.Add("@DistrictLgdId", model.DistrictLgdId, DbType.Int32);
            parameters.Add("@TypeOfSchool", model.TypeOfSchool, DbType.Int32);
            parameters.Add("@NoOfStudents", model.NoOfStudents, DbType.Int64);

            parameters.Add("@CurriType_Class_1_8", model.CurriType_Class_1_8, DbType.Int32);
            parameters.Add("@CurriType_Class_9_10", model.CurriType_Class_9_10, DbType.Int32);
            parameters.Add("@CurriType_Class_9_12", model.CurriType_Class_9_12, DbType.Int32);
            parameters.Add("@CurriType_Class_1_12", model.CurriType_Class_1_12, DbType.Int32);
            parameters.Add("@CurriType_Class_1_10", model.CurriType_Class_1_10, DbType.Int32);

            parameters.Add("@AffiliatingBoard", model.AffiliatingBoard, DbType.Int32);
            parameters.Add("@Moi", model.Moi, DbType.Int32);
            parameters.Add("@IsSchoolDayOrResidential",model.IsSchoolDayOrResidential, DbType.Int32);
            parameters.Add("@IsSchoolUnderMinority", model.IsSchoolUnderMinority, DbType.Int32);
            var result = await this._dapperConnection.InsertAsyncMes<long>(
                  "dbo.SP_Save_Form1_GeneralDetails",
                    parameters,
                  commandType: CommandType.StoredProcedure);
            return result;

        }
        public async Task<dynamic?> GetForm1SectionDetailsAsync(long appId, int appFormId, long userId, string headCode)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", appId, DbType.Int64);
            parameters.Add("@AppFormId", appFormId, DbType.Int32);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@Form1HeadCode", headCode, DbType.String);
            var result = await this._dapperConnection.GetAsync<dynamic>(
              "dbo.SP_GetForm1AllSectionDetails",
                parameters,
              commandType: CommandType.StoredProcedure);
            return result;
        }

        #endregion

        #region Mgmt Committe
        public async Task<string> SaveMgmtCommitteeAsync(Form1PartMgmtComm model, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@IpAddress", ipAddress, DbType.String);
            parameters.Add("@Name", model.Name, DbType.String);
            parameters.Add("@SchemeOfMgmt", model.SchemeOfMgmt, DbType.Boolean);
            parameters.Add("@RegiNo", model.RegiNo, DbType.String);
            parameters.Add("@RegiAuth", model.RegiAuth, DbType.String);
            parameters.Add("@RegiDate", model.RegiDate, DbType.String);
            parameters.Add("@IsCompoMgmtComm", model.IsCompoMgmtComm, DbType.Boolean);
            parameters.Add("@NoOfMember", model.IsCompoMgmtComm ? model.NoOfMember : 0, DbType.Int32);
            parameters.Add("@IsSocityRunningAnywhereElse", model.IsSocityRunningAnywhereElse, DbType.Boolean);
            parameters.Add("@DetailsSocityRunningAnywhereElse", model.DetailsSocityRunningAnywhereElse, DbType.String);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
               "dbo.SP_SaveForm1_ManagingCommitte",
                 parameters,
               commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> SaveMgmtCommitteeMembersAsync(MgmtCommitteeMemberDto model, int AppFormId, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@AppFormId", AppFormId, DbType.Int32);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@IpAddress", ipAddress, DbType.String);
            parameters.Add("@Name", model.Name, DbType.String);
            parameters.Add("@Age", model.Age, DbType.Int32);
            parameters.Add("@Qualification", model.Qualification, DbType.String);
            parameters.Add("@Profession", model.Profession, DbType.String);
            parameters.Add("@Designation", model.Designation, DbType.String);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
              "dbo.SP_Add_ManagingCommitteeMember",
                parameters,
              commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<List<MgmtCommitteeMemberResponse>> GetMgmtCommMemberAsync(long AppId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", AppId, DbType.Int64);
            var result = await this._dapperConnection.GetAllAsync<MgmtCommitteeMemberResponse>(
              "dbo.SPGet_ManagingCommitteeMembers",
                parameters,
              commandType: CommandType.StoredProcedure);
            return result.ToList();
        }
        public async Task<string> DeleteMgmtCommMember(RemoveCommitteeMemberDto model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@PSMgmtCommListId", model.PSMgmtCommListId, DbType.Int64);
            var result = await this._dapperConnection.UpdateAsync<ExcuteInsertUpdate>(
             "dbo.SP_RemoveCommitteeMember",
               parameters,
             commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        #endregion

        #region Land Details
        public async Task<string> SaveLandDetailsAsync(Form1LandDetailDto model, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@IpAddress", ipAddress, DbType.String);
            parameters.Add("@TotalArea", model.TotalArea, DbType.Decimal);
            parameters.Add("@IsPlayground", model.IsPlayground, DbType.Boolean);
            parameters.Add("@PlaygroundArea", model.PlaygroundArea, DbType.Decimal);
            parameters.Add("@PlaygroundDistance", model.PlaygroundDistance, DbType.Decimal);

            parameters.Add("@OwnerType", model.OwnerType, DbType.Int32);
            parameters.Add("@OwnerName", model.OwnerName, DbType.String);
            parameters.Add("@IsOwnerhipDocAttached", model.IsOwnerhipDocAttached, DbType.Boolean);

            parameters.Add("@LessorName", model.LessorName, DbType.String);
            parameters.Add("@Address1", model.Address1, DbType.String);
            parameters.Add("@Address2", model.Address2, DbType.String);
            parameters.Add("@Address3", model.Address3, DbType.String);

            parameters.Add("@Country", model.Country, DbType.Int64);
            parameters.Add("@LessorState", model.LessorState, DbType.Int64);
            parameters.Add("@LessorDistrict", model.LessorDistrict, DbType.Int64);
            parameters.Add("@LessorZipCode", model.LessorZipCode, DbType.String);

            parameters.Add("@LesseeName", model.LesseeName, DbType.String);
            parameters.Add("@IsAuhorized", model.IsAuhorized, DbType.Boolean);
            parameters.Add("@IsResolutionAttached", model.IsResolutionAttached, DbType.Boolean);

            parameters.Add("@Khewat", model.Khewat, DbType.String);
            parameters.Add("@KhasraNo", model.KhasraNo, DbType.String);
            parameters.Add("@Killa", model.Killa, DbType.String);
            parameters.Add("@PlotNo", model.PlotNo, DbType.String);

            parameters.Add("@IsOnePatch", model.IsOnePatch, DbType.Boolean);
            parameters.Add("@NoOfPatch", model.NoOfPatch, DbType.Int32);
            parameters.Add("@IsSizraAttached", model.IsSizraAttached, DbType.Boolean);
            parameters.Add("@IsEaslyApproachable", model.IsEaslyApproachable, DbType.Boolean);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
             "dbo.SP_SaveForm1_LandDetails",
               parameters,
             commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> SaveBuildingDetailsAsync(Form1BuildingDetailDto model, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@IpAddress", ipAddress, DbType.String);
            parameters.Add("@IsPlanAttached", model.IsPlanAttached, DbType.Boolean);
            parameters.Add("@CoveredArea", model.CoveredArea, DbType.Decimal);
            parameters.Add("@GroundCoverage", model.GroundCoverage, DbType.Decimal);
            parameters.Add("@CoveredPercentage", model.CoveredPercentage, DbType.Decimal);
            parameters.Add("@TotalCoveredArea", model.TotalCoveredArea, DbType.Decimal);
            parameters.Add("@FAR", model.FAR, DbType.String);

            parameters.Add("@TotalRooms", model.TotalRooms, DbType.Int32);
            parameters.Add("@NoOfClassRooms", model.NoOfClassRooms, DbType.Int32);

            parameters.Add("@SizeNewSchool", model.SizeNewSchool, DbType.String);
            parameters.Add("@SizeExistingSchool", model.SizeExistingSchool, DbType.String);

            parameters.Add("@IsStairsNewSchool", model.IsStairsNewSchool, DbType.Boolean);
            parameters.Add("@StairSizeNewSchool", model.StairSizeNewSchool, DbType.String);

            parameters.Add("@IsStairsExistingSchool", model.IsStairsExistingSchool, DbType.Boolean);
            parameters.Add("@StairSizeExistingSchool", model.StairSizeExistingSchool, DbType.String);

            parameters.Add("@IsRampNewSchool", model.IsRampNewSchool, DbType.Boolean);
            parameters.Add("@RampSizeNewSchool", model.RampSizeNewSchool, DbType.String);

            parameters.Add("@IsRampExistingSchool", model.IsRampExistingSchool, DbType.Boolean);
            parameters.Add("@RampSizeExistingSchool", model.RampSizeExistingSchool, DbType.String);

            parameters.Add("@Laboratory", model.Laboratory, DbType.String);

            parameters.Add("@IsDirinkingWaterFacility",model.IsDirinkingWaterFacility, DbType.Boolean);

            parameters.Add("@ModeOfSupply", model.ModeOfSupply, DbType.String);

            parameters.Add("@IsSeparateToilets", model.IsSeparateToilets, DbType.Boolean);
            parameters.Add("@NoOfToiletsGirls", model.NoOfToiletsGirls, DbType.Int32);
            parameters.Add("@NoOfToiletsBoys", model.NoOfToiletsBoys, DbType.Int32);

            parameters.Add("@IsLibraryProvision", model.IsLibraryProvision, DbType.Int32);
            parameters.Add("@NoOfBooks", model.NoOfBooks, DbType.Int32);

            // Dynamic Other Rooms
            var dt = new DataTable();

            dt.Columns.Add("RoomType", typeof(string));
            dt.Columns.Add("Lentered", typeof(bool));
            dt.Columns.Add("Length", typeof(string));
            dt.Columns.Add("Breadth", typeof(string));
            dt.Columns.Add("Height", typeof(string));
            foreach (var room in model.OtherRooms)
            {
                dt.Rows.Add(
                    room.RoomType,
                    room.Lentered,
                    (object?)room.Length ?? DBNull.Value,
                    (object?)room.Breadth ?? DBNull.Value,
                    (object?)room.Height ?? DBNull.Value
                );
            }
            parameters.Add(
            "@OtherRooms",
            dt.AsTableValuedParameter("dbo.OtherRoomTableType")
            );
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
            "dbo.SP_SaveForm1_BuildingDetails",
              parameters,
            commandType: CommandType.StoredProcedure);
            return result.Result;
        }

        #endregion

        #region Class Rooms Details
        public async Task<string> SaveClassRoomsAsync(ClassRoomDetailsDTO model, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@IpAddress", ipAddress, DbType.String);
            parameters.Add("@Total_Rooms", model.Total_Rooms, DbType.Int32);
            parameters.Add("@Lentered", model.Lentered, DbType.Boolean);
            parameters.Add("@Length", model.Length, DbType.String);
            parameters.Add("@Breadth", model.Breadth, DbType.String);
            parameters.Add("@Height", model.Height, DbType.String);
            parameters.Add("@Area_SqFtEeachRoom", model.Area_SqFtEeachRoom, DbType.String);
            parameters.Add("@NoOfStudentsToBeAdjustment",
                model.NoOfStudentsToBeAdjustment, DbType.Int32);
            parameters.Add("@TotalNoOfStudents", model.TotalNoOfStudents, DbType.Int32);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
            "dbo.SP_SaveForm1_ClassRooms",
             parameters,
           commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> DeleteClassRoomsAsync(RemoveRoomDetailsDto model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@PSClassRoomId", model.PSClassRoomId, DbType.Int64);
            var result = await this._dapperConnection.UpdateAsync<ExcuteInsertUpdate>(
             "dbo.SP_RemoveClassRoomDetails",
               parameters,
             commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        #endregion

        #region Staff
        public async Task<string> SaveStaffStatementAsync(Form1StaffStatementDTO model, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@IpAddress", ipAddress, DbType.String);
            parameters.Add("@IsPayScaleAsAppendixA", model.IsPayScaleAsAppendixA, DbType.Boolean);
            parameters.Add("@IsRuleUnder162", model.IsRuleUnder162, DbType.Boolean);
            parameters.Add("@PayHeadOfInsti", model.PayHeadOfInsti, DbType.Decimal);
            parameters.Add("@PayLecturer", model.PayLecturer, DbType.Decimal);
            parameters.Add("@PayMaster", model.PayMaster, DbType.Decimal);
            parameters.Add("@PayTeacher", model.PayTeacher, DbType.Decimal);
            parameters.Add("@PayNonTeach", model.PayNonTeach, DbType.Decimal);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
             "dbo.SP_SaveForm1_StaffStatement",
               parameters,
             commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> SaveStaffDetailsAsync(Form1StaffDetailsDTO model, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@IpAddress", ipAddress, DbType.String);
            parameters.Add("@StaffName", model.StaffName, DbType.String);
            parameters.Add("@DateOfBirth", model.DateOfBirth, DbType.String);
            parameters.Add("@Gender", model.Gender,DbType.Int32);
            parameters.Add("@Qualification", model.Qualification, DbType.String);
            parameters.Add("@Designation", model.Designation, DbType.String);
            parameters.Add("@Subject", model.Subject, DbType.String);
            parameters.Add("@Salary", model.Salary, DbType.Decimal);
            parameters.Add("@StaffType", model.StaffType, DbType.Int32);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
            "dbo.SP_SaveForm1_StaffDetails",
              parameters,
            commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> DeleteStaffDetailsAsync(RemoveStaffDetailsDto model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@PSStaffStatementId", model.PSStaffStatementId, DbType.Int64);
            var result = await this._dapperConnection.UpdateAsync<ExcuteInsertUpdate>(
             "dbo.SP_RemoveStaffDetails",
               parameters,
             commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        #endregion
        #region Fee Structure
        public async Task<string> SaveFeeStructureAsync(FeeStructureDTO model, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@AppId", model.AppId,DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@IsClassWiseFee", model.IsClassWiseFee, DbType.Boolean);
            parameters.Add("@IsDisplayedOnNoticeBoard", model.IsDisplayedOnNoticeBoard, DbType.Boolean);
            parameters.Add("@IsIssueFeeReceipt", model.IsIssueFeeReceipt, DbType.Boolean);
            parameters.Add("@IsChargeAsRule", model.IsChargeAsRule, DbType.Boolean);
            parameters.Add("@IpAddress", ipAddress, DbType.String);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
            "dbo.SP_SaveForm1_FeeStructure",
              parameters,
            commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> SaveFeeDetailsAsync(FeeDetailDTO model, long userId, string ipAddress)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@ClassName", model.ClassName, DbType.String);
            parameters.Add("@Stream", model.Stream, DbType.String);
            parameters.Add("@TotalStrength", model.TotalStrength, DbType.Int32);
            parameters.Add("@AdmissionFeesPerStudent",
                model.AdmissionFeesPerStudent, DbType.Decimal);
            parameters.Add("@AnnualChargesPerStudent",
                model.AnnualChargesPerStudent, DbType.Decimal);
            parameters.Add("@TuitionFeesPerStudent",
                model.TuitionFeesPerStudent, DbType.Decimal);
            parameters.Add("@AnyOtherFeesPerStudent",
                model.AnyOtherFeesPerStudent, DbType.Decimal);
            parameters.Add("@FeeType", model.FeeType, DbType.Int32);
            parameters.Add("@IpAddress", ipAddress, DbType.String);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
            "dbo.SP_SaveForm1_FeeDetails",parameters,commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<string> DeleteFeeDetailsAsync(RemoveFeeDetailsDto model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@PSFeeDetailId", model.PSFeeDetailId, DbType.Int64);
            var result = await this._dapperConnection.UpdateAsync<ExcuteInsertUpdate>(
             "dbo.SP_RemoveFeeDetails",
               parameters,
             commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        #endregion
        #region Enclosures
        public async Task<IEnumerable<Form1EnclosureDto>> GetEnclosureDetailsAsync(long appId, long userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", appId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            var result = await this._dapperConnection.GetAllAsync<Form1EnclosureDto>(
            "dbo.SP_GetForm1_Enclosure",
              parameters,
            commandType: CommandType.StoredProcedure);
            return result;

        }
        public async Task<string> SaveEnclosureAsync(SaveEnclosureDTO model)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@AppId",model.AppId, DbType.Int64);
            parameters.Add("@UserId", model.UserId, DbType.Int64);
            parameters.Add("@AppFormId", model.AppFormId, DbType.Int32);
            parameters.Add("@DocumentId", model.DocumentId, DbType.Int64);
            parameters.Add("@FileKey", model.fileKey,DbType.String);
            parameters.Add("@DocBase64", model.docBase64, DbType.String);
            parameters.Add("@DocExtn", model.docExtn, DbType.String);
            parameters.Add("@DocType", model.docType, DbType.String);
            parameters.Add("@IsBase64", model.isBase64, DbType.Boolean);
            parameters.Add("@OriginalName", model.originalName, DbType.String);
            parameters.Add("@UpdatedName", model.updatedName, DbType.String);
            parameters.Add("@FilePath", model.filePath, DbType.String);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
           "dbo.SP_SaveForm1_Enclosure",
             parameters,
           commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public async Task<EnclosureDocumentDownload> DownloadEnclosureAsync(long appId, long userId, long documentId,int AppFormId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", appId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@DocumentId", documentId, DbType.Int64);
            parameters.Add("@AppFormId", AppFormId, DbType.Int32);
            var result = await this._dapperConnection.GetAsync<EnclosureDocumentDownload>(
            "dbo.SP_GetEnclosureDocument",
            parameters,
            commandType: CommandType.StoredProcedure);
            return result;
        }
        #endregion
    }
}
