namespace Mars.UI
{
    using Mars.Building;

    public interface Selectable
    {
        // Add to Reference.Selectables
        void AddToSelectables();

        Building GetBuilding();

        void Select();
    }
}
