namespace studing.Model.Labs
{
    public class Lab3Data
    {
        public List<Lab3ElementData> Elements { get; set; } = new();
    }

    public class Lab3ElementData
    {
        public string Name { get; set; } = "";

        // опыт
        public float U { get; set; }
        public float I { get; set; }
        public float P { get; set; }
        public float PhiDeg { get; set; }

        // паспортные / заданные
        public float R1Nominal { get; set; }
        public float LmH { get; set; }
        public float Rk { get; set; }
        public float Rk2 { get; set; }
        public float CMkF { get; set; }

        // расчет
        public float Z => I == 0 ? 0 : U / I;
        public float RByCos => Z * MathF.Cos(PhiDeg * MathF.PI / 180f);
        public float XBySin => Z * MathF.Sin(PhiDeg * MathF.PI / 180f);
        public float RByPower => I == 0 ? 0 : P / (I * I);
        public float XBySqrt => MathF.Sqrt(MathF.Max(0, Z * Z - RByPower * RByPower));
        public float PhiByArctg => RByPower == 0 ? 0 : MathF.Atan(XBySqrt / RByPower) * 180f / MathF.PI;

        public string ComplexZText => $"{RByCos:F2} {(XBySin >= 0 ? "+" : "-")} j{MathF.Abs(XBySin):F2}";
    }
}