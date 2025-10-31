using System.Runtime.CompilerServices;

namespace App.Infrastructure.AssetManagement
{
    public static class ResourceUtil
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetUid(byte resourceType, short resourceId) // шоб местами не перепутали
        {
            // [ - ] [ type ] [ id ] [ id ]
            var i = 0;
            i |= resourceType;
            i = i << 16;
            i |= (ushort) resourceId;
            return i;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string ToString(int uid)
        {
            var resourceType = uid >> 16;
            var resourceId =  uid ^ ( resourceType << 16 );
            return "resource type = " + resourceType + "; resource id = " + resourceId + ";";
        }
    }
}