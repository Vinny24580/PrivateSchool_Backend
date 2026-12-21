namespace PrivateSchool.Models
{
    public class Form1Model
    {
    }
    public class SideBarData
    {
        public int Percentage { get; set; }
        public string LastUpdated { get; set; }
        public List<SideBarHeads> SideBarHeads { get; set; }
    }

    public class SideBarHeads
    {
        public int Percentage { get; set; }
        public string LastUpdated { get; set; }
        public string HeadTitle { get; set; }
        public string HeadCode { get; set; }
        public bool isFilled { get; set; }
        public bool isLink { get; set; }
        public string LinkUrlCtrl { get; set; }
        public string LinkUrlAct { get; set; }
        public long? AppId { get; set; }
    }
}
