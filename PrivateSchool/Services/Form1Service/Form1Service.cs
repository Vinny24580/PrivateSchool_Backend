using Dapper;
using PrivateSchool.Data;
using PrivateSchool.DTO.Form1;
using PrivateSchool.Models;
using PrivateSchool.Models.Response;
using System.Data;
using System.Reflection;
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
        #region Save Form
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
        public async Task<string> SaveMgmtCommitteeAsync(Form1PartMgmtComm model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@Name", model.Name, DbType.String);
            parameters.Add("@SchemeOfMgmt", model.SchemeOfMgmt, DbType.Boolean);
            parameters.Add("@RegiNo", model.RegiNo, DbType.String);
            parameters.Add("@RegiAuth", model.RegiAuth, DbType.String);
            parameters.Add("@RegiDate", model.RegiDate, DbType.String);
            parameters.Add("@IsCompoMgmtComm", model.IsCompoMgmtComm, DbType.Boolean);
            parameters.Add("@NoOfMember",model.IsCompoMgmtComm ? model.NoOfMember : 0,DbType.Int32);
            parameters.Add("@IsSocityRunningAnywhereElse",model.IsSocityRunningAnywhereElse,DbType.Boolean);
            parameters.Add("@DetailsSocityRunningAnywhereElse",model.DetailsSocityRunningAnywhereElse,DbType.String);
            var result = await this._dapperConnection.InsertAsync<ExcuteInsertUpdate>(
               "dbo.SP_SaveForm1_ManagingCommitte",
                 parameters,
               commandType: CommandType.StoredProcedure);
            return result.Result;
        }


        public async Task<string> SaveMgmtCommitteeMembersAsync(MgmtCommitteeMemberDto model,int AppFormId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AppId", model.AppId, DbType.Int64);
            parameters.Add("@AppFormId", AppFormId, DbType.Int32);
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
    }
}
