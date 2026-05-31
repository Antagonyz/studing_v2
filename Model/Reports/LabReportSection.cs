namespace studing.Models.Reports
{
    public class LabReportSection
    {
        public string Title { get; set; } = "";
        public List<LabReportRow> Rows { get; set; } = new();
    }
}