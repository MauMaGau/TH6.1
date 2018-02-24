using System;

namespace Mars.Items
{
    public class ResourceContainer : Item
    {
        protected Mars.World.Resource Resource;

        public ResourceContainer(int posX, int posY, Mars.World.Resource resource) : base(posX, posY)
        {
            Resource = resource;
        }

        public override string GetName()
        {
            return "Resource Container";
        }

        public override string GetSpriteSheet()
        {
            return "Sprites/Items/Airtank";
        }

        public override byte GetSpriteSheetValue()
        {
            return 1;
        }
    }
}
