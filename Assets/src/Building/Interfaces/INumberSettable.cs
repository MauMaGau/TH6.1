using Mars.World;

namespace Mars.Building.Interfaces
{
    public interface INumberSettable
    {
        void SetNumber(string key, float number);

        float GetNumber(string key);
    }
}
