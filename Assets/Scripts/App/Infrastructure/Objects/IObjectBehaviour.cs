using App.Pool;

namespace App.Infrastructure.Objects
{
    public interface IObjectBehaviour : IPoolable
    {
        // void Init();
        void Create();
        void Destroy();
    }
}