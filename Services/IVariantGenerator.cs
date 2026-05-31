using studing.Model.Labs;

namespace studing.Services
{
    public interface IVariantGenerator
    {
        Lab1Data GenerateLab1(int variant);
        Lab2Data GenerateLab2(int variant);
        Lab3Data GenerateLab3(int variant);
        Lab4Data GenerateLab4(int variant);
    }
}