using Mars.World;
using System.Collections.Generic;

namespace Mars.Building.Interfaces
{
    public interface IResourceSettable
    {
        bool AllowableResourceType(ResourceType type);

        void SetResourceType(ResourceType type);

        bool WantResourceType(ResourceType type);
    }
}
