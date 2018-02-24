namespace Mars.Character.Stat
{
    using UnityEngine;
    using Mars.Building.Furniture;
    using Mars.World;
    using Mars.Building;

    public class Bowels : AStat
    {
        public Bowels() : base()
        {
            Label = "Bowels";
            AlarmValue = 20;
            Value = 100;
            ChangePerTick = -0.01f;
        }

        public override void Update(Character character)
        {
            if (Value < 10)
            {
                character.AddBehaviour(new Mars.Character.Behaviour.Defecate());
            }

            base.Update(character);
        }
    }
}
