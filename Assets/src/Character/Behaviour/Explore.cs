namespace Mars.Character.Behaviour
{
    using System;
    using UnityEngine;
    using Mars.Character.Action;

    class Explore : Behaviour2
    {
        int PosX, PosY;

        public Explore() : base()
        {
            
        }

        public override void Init(Character character)
        {
            // Find an unsurveyed tile nearby
            Vector2? nearestTilen = World.World.Instance.NearestUnsurveyedTile(Character.PosX, Character.PosY);

            if (nearestTilen == null)
            {
                return;
            }

            Vector2 nearestTile = nearestTilen.GetValueOrDefault();

            PosX = (int)nearestTile.x;
            PosY = (int)nearestTile.y;

            Actions.Add(new MoveTo(character, PosX, PosY));
            Actions.Add(new SurveyLayer(Character, PosX, PosY, 0));
        }
    }
}
