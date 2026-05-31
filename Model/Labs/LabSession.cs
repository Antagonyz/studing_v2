

namespace studing.Model.Labs
{
    public class LabSession<TSourceData>
    {
        public int UserId { get; set; }
        public int LabNumber { get; set; }
        public int Variant { get; set; }

        public bool IsCompleted { get; set; }

        public TSourceData? SourceData { get; set; }

        public List<LabStepState> Steps { get; set; } = new();
    }
}