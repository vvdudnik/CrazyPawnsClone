namespace App.Infrastructure.Extension
{
    public static class UnityExtension
    {
        public static bool IsNull(this UnityEngine.Object o)
        {
            return o == null || !o;
        }
    }
}