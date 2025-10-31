namespace App.Pool
{
    public interface IPoolable
    {
        void OnPoolOut();
        void OnPoolIn();
    }
}