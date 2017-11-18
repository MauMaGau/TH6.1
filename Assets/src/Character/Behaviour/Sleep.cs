namespace Mars.Character.Behaviour
{
    using Mars.World;
    using Action;
    using Mars.Character.Stat;
    using Mars.Building;
    using Mars.Building.Furniture;
    using UnityEngine;

    public class Sleep : Behaviour2
    {
        protected float LastSeekedBed = 0f;
        protected float SeekSleepInterval = 10f;

        public override bool AllowMultiple()
        {
            return false;
        }

        public override int Priority()
        {
            return 3;
        }

        public override void Init(Character character)
        {
            Building nearestBed = World.Instance.NearestBuilding(Character.PosX, Character.PosY, typeof(Bed));
            LastSeekedBed = Time.time;

            if (nearestBed == null)
            {
                Debug.Log("Cannot find bed");
            }

            if (character.Stats[typeof(Tiredness)].Value < 50 && character.Stats[typeof(Tiredness)].Value > 25 && nearestBed != null)
            {
                Actions.Add(new MoveTo(Character, nearestBed.PosX, nearestBed.PosY));
                Actions.Add(new FallAsleep(Character));
            } else if (character.Stats[typeof(Tiredness)].Value <= 25)
            {
                Actions.Add(new FallAsleep(Character));
            }
        }
    }
}
