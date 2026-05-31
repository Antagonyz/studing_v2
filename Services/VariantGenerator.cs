using Microsoft.Extensions.Logging;
using studing.Model.Labs;

namespace studing.Services
{
    public class VariantGenerator : IVariantGenerator
    {
        private readonly ILogger<VariantGenerator>? _logger;

        public VariantGenerator(ILogger<VariantGenerator>? logger = null)
        {
            _logger = logger;
        }

        public Lab1Data GenerateLab1(int variant)
        {
            float baseValue = variant + 20;

            float r1s = VariantMath.Round2(VariantMath.NextFloat(baseValue - 5, baseValue + 10));
            float r2s = VariantMath.Round2(VariantMath.NextFloat(baseValue - 4, baseValue + 12));
            float i = VariantMath.Round2(VariantMath.NextFloat(0.35f, 0.85f));
            float e = VariantMath.Round2((r1s + r2s) * i);

            float r1p = VariantMath.Round2(VariantMath.NextFloat(baseValue - 3, baseValue + 8));
            float r2p = VariantMath.Round2(VariantMath.NextFloat(baseValue - 2, baseValue + 9));
            float ep = VariantMath.Round2(VariantMath.NextFloat(6f, 12f));

            var data = new Lab1Data
            {
                Series = new Lab1SeriesData
                {
                    E = e,
                    R1 = r1s,
                    R2 = r2s,
                    I = i
                },
                Parallel = new Lab1ParallelData
                {
                    E = ep,
                    R1 = r1p,
                    R2 = r2p
                }
            };

            _logger?.LogInformation("Сгенерирован вариант ЛР1 Variant={Variant}", variant);
            return data;
        }

        public Lab2Data GenerateLab2(int variant)
        {
            float r1 = VariantMath.Round2(VariantMath.NextFloat(68f, 150f));
            float r2 = VariantMath.Round2(VariantMath.NextFloat(100f, 220f));
            float r3 = VariantMath.Round2(VariantMath.NextFloat(10f, 120f));

            float e1 = 9f;
            float e2 = 12f;

            float i1p = VariantMath.Round2(e1 / r1);
            float i2p = VariantMath.Round2(e1 / (r2 + 15f));
            float i3p = VariantMath.Round2(i1p + i2p);

            float i1pp = VariantMath.Round2(e2 / (r1 + 12f));
            float i2pp = VariantMath.Round2(e2 / r2);
            float i3pp = VariantMath.Round2(i1pp + i2pp);

            var data = new Lab2Data
            {
                R1 = r1,
                R2 = r2,
                R3 = r3,
                E1 = e1,
                E2 = e2,

                I1Prime = i1p,
                I2Prime = i2p,
                I3Prime = i3p,

                I1DoublePrime = i1pp,
                I2DoublePrime = i2pp,
                I3DoublePrime = i3pp,

                I1 = VariantMath.Round2(i1p + i1pp),
                I2 = VariantMath.Round2(i2p + i2pp),
                I3 = VariantMath.Round2(i3p + i3pp)
            };

            _logger?.LogInformation("Сгенерирован вариант ЛР2 Variant={Variant}", variant);
            return data;
        }

        public Lab3Data GenerateLab3(int variant)
        {
            float r1 = VariantMath.Round2(VariantMath.NextFloat(47f, 100f));
            float l1mh = new[] { 60f, 70f, 80f, 90f }[variant % 4];
            float l2mh = new[] { 60f, 70f, 80f, 90f }[(variant + 1) % 4];
            float c = new[] { 32f, 47f, 57f, 69f }[variant % 4];

            var data = new Lab3Data
            {
                Elements = new List<Lab3ElementData>
                {
                    new()
                    {
                        Name = "Резистор",
                        U = 7.20f,
                        I = 0.090f,
                        P = 0.648f,
                        PhiDeg = 0f,
                        R1Nominal = r1
                    },
                    new()
                    {
                        Name = "Катушка",
                        U = 7.50f,
                        I = 0.080f,
                        P = 0.430f,
                        PhiDeg = 30f,
                        LmH = l1mh,
                        Rk = 12f
                    },
                    new()
                    {
                        Name = "Катушка 2",
                        U = 7.40f,
                        I = 0.075f,
                        P = 0.360f,
                        PhiDeg = 38f,
                        LmH = l2mh,
                        Rk2 = 15f
                    },
                    new()
                    {
                        Name = "Конденсатор",
                        U = 7.10f,
                        I = 0.110f,
                        P = 0.150f,
                        PhiDeg = -58f,
                        CMkF = c
                    }
                }
            };

            _logger?.LogInformation("Сгенерирован вариант ЛР3 Variant={Variant}", variant);
            return data;
        }

        public Lab4Data GenerateLab4(int variant)
        {
            var data = new Lab4Data();

            foreach (float i in new[] { 10f, 20f, 30f, 40f, 50f, 60f, 70f, 80f })
            {
                data.VahRows.Add(new Lab4VahRow
                {
                    I = i,
                    UNe1 = VariantMath.Round2(0.015f * i + 0.0009f * i * i),
                    UNe2 = VariantMath.Round2(1.5f + 0.028f * i),
                    UR = VariantMath.Round2(0.045f * i)
                });
            }

            data.Step2 = new Lab4Step2Data
            {
                U_Exp = 9.60f,
                U1_Exp = 4.10f,
                U2_Exp = 5.50f,
                I1_Exp = 72f,
                I2_Exp = 31f,
                I3_Exp = 41f,

                U_Graph = 9.50f,
                U1_Graph = 4.00f,
                U2_Graph = 5.50f,
                I1_Graph = 71f,
                I2_Graph = 30f,
                I3_Graph = 41f
            };

            _logger?.LogInformation("Сгенерирован вариант ЛР4 Variant={Variant}", variant);
            return data;
        }
    }
}
