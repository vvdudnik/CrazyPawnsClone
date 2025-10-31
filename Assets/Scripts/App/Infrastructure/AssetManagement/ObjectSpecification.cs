namespace App.Infrastructure.AssetManagement
{
    public class ObjectSpecification
    {
        public readonly int Uid;
        public readonly short ResourceId;
        public readonly ResourceType ResourceType;
        public readonly int PoolSize;

        public ObjectSpecification(ResourceType resourceType, short resourceId, int poolSize)
        {
            Uid = ResourceUtil.GetUid((byte) resourceType, resourceId);
            ResourceId = resourceId;
            ResourceType = resourceType;
            PoolSize = poolSize;
        }
    }
}