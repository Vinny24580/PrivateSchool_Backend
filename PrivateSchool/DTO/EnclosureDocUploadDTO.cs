namespace PrivateSchool.DTO
{
    public class EnclosureDocUploadDTO
    {
        public long AppId { get; set; }

        public string FileKey { get; set; }
        public long DocumentId { get; set; }

        public IFormFile File { get; set; }
    }
    public class SaveEnclosureDTO
    {
        public long AppId { get; set; }
        public long UserId { get; set; }
        public int AppFormId { get; set; }
        public long DocumentId { get; set; }
        public string fileKey { get; set; }
        public string? docBase64 { get; set; }
        public string docExtn { get; set; }
        public string docType { get; set; }
        public bool isBase64 { get; set; }
        public string originalName { get; set; }
        public string updatedName { get; set; }
        public string filePath { get; set; }
    }
}
