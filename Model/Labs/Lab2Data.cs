namespace studing.Model.Labs
{
    public class Lab2Data
    {
        public float R1 { get; set; }
        public float R2 { get; set; }
        public float R3 { get; set; }

        public float E1 { get; set; }
        public float E2 { get; set; }

        // обе ЭДС
        public float I1 { get; set; }
        public float I2 { get; set; }
        public float I3 { get; set; }

        // только E1
        public float I1Prime { get; set; }
        public float I2Prime { get; set; }
        public float I3Prime { get; set; }

        // только E2
        public float I1DoublePrime { get; set; }
        public float I2DoublePrime { get; set; }
        public float I3DoublePrime { get; set; }

        public float UR1 => I1 * R1;
        public float UR2 => I2 * R2;
        public float UR3 => I3 * R3;
    }
}