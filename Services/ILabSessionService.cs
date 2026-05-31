using studing.Model.Labs;

namespace studing.Services
{
    public interface ILabSessionService
    {
        LabSession<T>? Get<T>(int userId, int labNumber);
        void Save<T>(LabSession<T> session);
        void Clear(int userId, int labNumber);
    }
}