using ToDoApp.Models;

namespace ToDoApp.Contract
{
    public interface IItemDataRepository
    {
        Task<IEnumerable<ItemData>> GetItemsAsync();
        Task<ItemData> GetItemAsync(int Id);
        Task CreateItemDataAsync(ItemData item);
        Task UpdateItemDataAsync(ItemData item);
        Task DeleteItemDataAsync(int Id);
    }
}
