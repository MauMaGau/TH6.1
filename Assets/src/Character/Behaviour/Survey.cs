namespace Mars.Character.Behaviour
{
    using Mars.World;
    using Mars.Character.Action;
    using System.Collections.Generic;
    using UnityEngine;

    class Survey : Behaviour2
    {
        protected int PosX, PosY;
        protected List<Vector2> Path;
        protected int Layer;

        public Survey(int posX, int posY, int layer) : base()
        {
            PosX = posX;
            PosY = posY;
            Layer = layer;
        }

        public override void Init(Character character)
        {
            Vector2? endN = World.Instance.NearestWalkableNeighbour(PosX, PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

            if (endN == null)
            {
                return;
            }

            Vector2 end = endN.GetValueOrDefault();

            Actions.Add(new MoveTo(Character, (int)end.x, (int)end.y));
            Actions.Add(new SurveyLayer(Character, (int)end.x, (int)end.y, Layer));

        }
    }
}