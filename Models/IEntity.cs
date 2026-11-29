namespace InventorySystem.Models
{
    //Anything stored in the DataManager must have an ID
    public interface IEntity
    {
        string Id { get; }
    }
}
