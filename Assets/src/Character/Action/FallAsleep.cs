namespace Mars.Character.Action
{
    using Mars.Item.Resource;

    public class FallAsleep : Action2
    {
        public FallAsleep(Character character) : base(character)
        {

        }

        public override bool Run()
        {
            // Reduce sleep
            Character.Stats[typeof(Stat.Tiredness)].Value = 100;

            // Move away from bed when woken
            UnityEngine.Vector2? neighbour = World.World.Instance.NearestWalkableNeighbour(Character.PosX, Character.PosY, Character.PosX, Character.PosY, true);

            if (neighbour != null)
            {
                Character.AddBehaviour(new Behaviour.Goto((int)neighbour.GetValueOrDefault().x, (int)neighbour.GetValueOrDefault().y));
            }

            return true;
        }

        public override void Cancel() { }
    }
}
