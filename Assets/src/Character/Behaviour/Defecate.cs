namespace Mars.Character.Behaviour
{
    using Mars.World;
    using Action;
    using Mars.Character.Stat;
    using Mars.Building;
    using Mars.Building.Furniture;
    using UnityEngine;

    public class Defecate : Behaviour2
    {
        protected float LastSeekedToilet = 0f;
        protected float SeekToiletInterval = 10f;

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
            Building nearestToilet = World.Instance.NearestBuilding(Character.PosX, Character.PosY, typeof(Toilet));
            LastSeekedToilet = Time.time;

            if (nearestToilet == null)
            {
                Debug.Log("Cannot find toilet");
            } else
            {
                Actions.Add(new MoveTo(Character, nearestToilet.PosX, nearestToilet.PosY));
            }

            Actions.Add(new Poop(Character));
        }
    }
}
