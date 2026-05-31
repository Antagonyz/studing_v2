using studing.Models.Reports;

namespace studing.Services
{
    public interface IReportBuilder
    {
        Task<string> BuildPdfAsync(LabReportData reportData);
    }
}