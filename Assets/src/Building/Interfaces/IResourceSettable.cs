using Mars.World;

namespace Mars.Building.Interfaces
{
    public interface IResourceSettable
    {
        void SetResourceType(ResourceType type);

        bool WantResourceType(ResourceType type);
    }
}
