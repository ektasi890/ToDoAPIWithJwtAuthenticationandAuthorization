using Microsoft.EntityFrameworkCore;
using ToDoApp.Contract;
using ToDoApp.Models;

namespace ToDoApp.Service
{
    public class ItemDataRepository : IItemDataRepository
    {
        private readonly ApplicationDbContext _context;

        public ItemDataRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task CreateItemDataAsync(ItemData item)
        {
            await _context.ItemDatas.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteItemDataAsync(int Id)
        {
            var item = await _context.ItemDatas.FirstOrDefaultAsync(x => x.Id == Id);
            _context.ItemDatas.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task<ItemData> GetItemAsync(int Id)
        {
            return await _context.ItemDatas.FirstOrDefaultAsync(x => x.Id == Id);
           
        }

        public async Task<IEnumerable<ItemData>> GetItemsAsync()
        {
            return await _context.ItemDatas.ToListAsync();
            
        }

        public async Task UpdateItemDataAsync(ItemData item)
        {
            _context.ItemDatas.Update(item);
            await _context.SaveChangesAsync();
        }
    }
}
