namespace PrivateSchool.Models
{
    public class EmailTemplateModel
    {
        public int Id { get; set; }
        public int TemplateCode { get; set; }
        public string TemplateName { get; set; }
        public string? Subject { get; set; }
        public string Body { get; set; }
        public string TemplateType { get; set; }
    }
}
