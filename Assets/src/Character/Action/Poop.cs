namespace Mars.Character.Action
{
    public class Poop : Action2
    {
        public Poop(Character character) : base(character)
        {

        }

        public override bool Run()
        {
            // Reduce poop
            Character.Stats[typeof(Stat.Bowels)].Value = 100;

            new Mars.Items.ResourceContainer(Character.PosX, Character.PosY, new World.Resource(World.ResourceType.fertiliser, 1));

            return true;
        }

        public override void Cancel() { }
    }
}
 