namespace Mars.Character.Stat
{
    using UnityEngine;
    using Mars.Building.Furniture;
    using Mars.World;
    using Mars.Building;

    public class Tiredness : AStat
    {
        protected float LastSeekedBed = 0f;
        protected float SeekSleepInterval = 10f;

        public Tiredness() : base()
        {
            Label = "Sleep";
            AlarmValue = 20;
            Value = 100;
            ChangePerTick = -0.01f;
        }

        public override void Update(Character character)
        {
            if (Value < 50 && LastSeekedBed < Time.time - SeekSleepInterval)
            {
                Building nearestBed = World.Instance.NearestBuilding(character.PosX, character.PosY, typeof(Bed));
                LastSeekedBed = Time.time;

                character.AddBehaviour(new Mars.Character.Behaviour.Sleep());
            }

            base.Update(character);
        }
    }
}
