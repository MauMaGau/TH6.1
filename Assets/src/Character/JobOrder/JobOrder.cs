namespace Mars.Character.JobOrder
{
    public abstract class JobOrder
    {
        public int PosX, PosY;
        public Character Character;

        public JobOrder(int posX, int posY)
        {
            PosX = posX;
            PosY = posY;
        }

        public void Assign(Character character)
        {
            Character = character;

            Start();
        }

        public abstract void Start();

        public abstract void Cancel();
    }
}
