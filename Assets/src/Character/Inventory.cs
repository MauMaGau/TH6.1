namespace Mars.Character
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Mars.Item;

    public class Inventory
    {
        protected Character Character;
        protected List<AItem> Items = new List<AItem>();

        public List<AItem> GetItems()
        {
            return Items;
        }

        public bool Add(AItem item)
        {
            Items.Add(item);

            return true;
        }

        public bool AddResource(Mars.World.Resource resource)
        {
            bool resourceAdded = false;

            // Look for existing resource containers
            foreach (AItem item in Items)
            {
                if (!item.GetType().IsSubclassOf(typeof(Mars.Item.Resource.ResourceContainer)))
                {
                    continue;
                }

                Item.Resource.ResourceContainer inventoryResource = item as Item.Resource.ResourceContainer;

                // If the container contains the same resource
                if (inventoryResource.ResourceCarried.Type == resource.Type && inventoryResource.ResourceCarried.Amount < 255)
                {
                    // Add this resource to it
                    byte leftover = inventoryResource.ResourceCarried.AddAmount(resource.Amount);

                    // If the container can't hold all the resource, create a new container
                    if (leftover > 0)
                    {
                        resource.Amount = leftover;

                        resourceAdded = AddResource(resource);
                    }
                }
            }

            // If there isn't a suitable container, create one
            if (!resourceAdded)
            {
                if (resource.IsGaseous())
                {
                    Item.Resource.ResourceContainer container = new Item.Resource.GaseousResourceContainer();
                    container.ResourceCarried = new World.Resource(resource.Type, resource.Amount);

                    Add(container);

                    byte leftover = container.ResourceCarried.AddAmount(resource.Amount);

                    if (leftover > 0)
                    {
                        resource.Amount = leftover;

                        resourceAdded = AddResource(resource);
                    }
                } else
                {
                    Item.Resource.ResourceContainer container = new Item.Resource.SolidResourceContainer();
                    container.ResourceCarried = new World.Resource(resource.Type, resource.Amount);

                    Add(container);

                    byte leftover = container.ResourceCarried.AddAmount(resource.Amount);

                    if (leftover > 0)
                    {
                        resource.Amount = leftover;

                        resourceAdded = AddResource(resource);
                    }
                }
            }

            return resourceAdded;
        }

        public bool Remove(AItem item)
        {
            return Items.Remove(item);
        }

        public bool RemoveResource(World.Resource resource)
        {
            bool resourceTaken = false;
            List<AItem> itemsToDelete = new List<AItem>();

            // Look for existing resource containers
            foreach (AItem item in Items)
            {
                if (!item.GetType().IsSubclassOf(typeof(Mars.Item.Resource.ResourceContainer)))
                {
                    continue;
                }

                Item.Resource.ResourceContainer inventoryResource = item as Item.Resource.ResourceContainer;

                // If the container contains the same resource
                if (inventoryResource.ResourceCarried.Type == resource.Type && inventoryResource.ResourceCarried.Amount < 255)
                {
                    // Remove this resource from it
                    byte leftover = inventoryResource.ResourceCarried.RemoveAmount(resource.Amount);

                    // If the container doesn't have the full amount, look for other containers
                    if (leftover > 0)
                    {
                        resource.Amount = leftover;

                        resourceTaken = RemoveResource(resource);
                    } else
                    {
                        // Destroy container
                        itemsToDelete.Add(item);
                    }
                }
            }

            foreach (AItem item in itemsToDelete)
            {
                Remove(item);
            }

            return true;
        }

        public bool Has(AItem item)
        {
            if (item.GetType() == typeof(Mars.Item.Resource.SolidResourceContainer))
            {
                foreach (AItem carriedItem in Items)
                {
                    if (carriedItem.GetType() != typeof(Mars.Item.Resource.SolidResourceContainer))
                    {
                        continue;
                    }

                    Item.Resource.SolidResourceContainer carriedResourceContainer = carriedItem as Item.Resource.SolidResourceContainer;
                    Item.Resource.SolidResourceContainer itemResource = item as Item.Resource.SolidResourceContainer;

                    if (carriedResourceContainer.ResourceCarried.Type == itemResource.ResourceCarried.Type)
                    {
                        return true;
                    }
                }

            }

            return Items.Contains(item);
        }
    }
}
