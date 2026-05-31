namespace studing.Services
{
    public static class VariantMath
    {
        public static float NextFloat(float min, float max)
        {
            return min + (float)Random.Shared.NextDouble() * (max - min);
        }

        public static float Round2(float value)
        {
            return MathF.Round(value, 2);
        }
    }
}