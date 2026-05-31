namespace studing.Model.Labs
{
    public class Lab1Data
    {
        public Lab1SeriesData Series { get; set; } = new();
        public Lab1ParallelData Parallel { get; set; } = new();
    }

    public class Lab1SeriesData
    {
        public float E { get; set; }
        public float R1 { get; set; }
        public float R2 { get; set; }
        public float I { get; set; }

        public float U1 => R1 * I;
        public float U2 => R2 * I;
        public float RvxBySource => E / I;
        public float RvxBySum => R1 + R2;
        public float Uvx => U1 + U2;

        public float P1 => R1 * I * I;
        public float P2 => R2 * I * I;
        public float Ppotr => RvxBySum * I * I;
        public float Pist => E * I;
    }

    public class Lab1ParallelData
    {
        public float E { get; set; }
        public float R1 { get; set; }
        public float R2 { get; set; }

        public float I2 => E / R1;
        public float I3 => E / R2;
        public float I1 => I2 + I3;

        public float U1 => E;
        public float U2 => E;

        public float RvxBySource => E / I1;
        public float RvxByParallel => (R1 * R2) / (R1 + R2);

        public float P1 => R1 * I2 * I2;
        public float P2 => R2 * I3 * I3;
        public float Ppotr => RvxByParallel * I1 * I1;
        public float Pist => E * I1;
    }
}