namespace Mars.Pathfind
{
    public class Waypoint
    {
        public int X;
        public int Y;
        public int F; // Total score of moving to target
        public int G; // movement cost of tile
        public int H; // heuristic - estimated movement cost from here to target

        public Waypoint parent; // The tile we move from to get to this tile

        public Waypoint(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Waypoint(){}

        public override bool Equals(object obj)
        {
            if (obj == null) return false;

            Waypoint objAsTile = obj as Waypoint;

            if (objAsTile == null) return false;

            else return Equals(objAsTile);
        }

        public bool Equals(Waypoint other)
        {
            if (other == null) return false;

            return (this.X.Equals(other.X) && this.Y.Equals(other.Y));
        }
    }
}