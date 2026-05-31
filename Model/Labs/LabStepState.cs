namespace studing.Model.Labs
{
    public class LabStepState
    {
        public string StepKey { get; set; } = "";
        public string Title { get; set; } = "";

        public bool IsSchemeEnabled { get; set; }
        public bool IsCompleted { get; set; }

        public Dictionary<string, string> DisplayValues { get; set; } = new();
        public Dictionary<string, string> InputValues { get; set; } = new();
        public Dictionary<string, string> ValidationResults { get; set; } = new();
    }
}