namespace PrivateSchool.Models
{
    public class Form1Response
    {
    }
    
    public class MgmtCommitteeMemberResponse
    {
        public long AppId { get; set; }
        public long PSMgmtCommListId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Qualification { get; set; }
        public string Profession { get; set; }
        public string Designation { get; set; }
    }
    public class Form1EnclosureDto
    {
        public long DocumentId { get; set; }
        public string DocName { get; set; }
        public string FileKey { get; set; }
        public bool IsUploaded { get; set; }
        public string? DocExtn { get; set; }
        public DateTime? UploadedDate { get; set; }
        public string? FileName { get; set; }
    }
    public class EnclosureDocumentDownload
    {
        public long DocumentId { get; set; }
        public string? DocBase64 { get; set; }
        public string? DocExtn { get; set; }
        public string? DocType { get; set; }
        public bool IsBase64 { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
    }
}
