namespace Mars.Character.JobOrder
{
    public abstract class JobOrder
    {
        public int PosX, PosY;

        public JobOrder(int posX, int posY)
        {
            PosX = posX;
            PosY = posY;
        }

        public abstract void Assign(Character character);

        public abstract void Cancel();
    }
}
