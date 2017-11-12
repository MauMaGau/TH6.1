namespace Mars.Character.Behaviour
{
    using System;
    using Mars.Building;
    using Mars.Character.Action;
    using UnityEngine;

    class Build : Behaviour2
    {
        protected Building Building;

        public Build (Building building) : base(building.PosX, building.PosY)
        {
            Building = building;
        }

        public override void Init(Character character)
        {
            Actions.Add(new MoveTo(character, Building.PosX, Building.PosY));
        }

        public override void Cancel()
        {
            throw new NotImplementedException();
        }
    }
}