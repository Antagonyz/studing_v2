namespace studing.Models.Reports
{
    public class LabReportData
    {
        public string Title { get; set; } = "";
        public int LabNumber { get; set; }
        public int Variant { get; set; }
        public string StudentName { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<LabReportSection> Sections { get; set; } = new();
    }
}