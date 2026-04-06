using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDoApp.Contract;
using ToDoApp.Models;

namespace ToDoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes =JwtBearerDefaults.AuthenticationScheme)]
    public class ToDoController : ControllerBase
    {
        private readonly IItemDataRepository _dataRepository;

        public ToDoController(IItemDataRepository dataRepository)
        {
            _dataRepository = dataRepository;

        }

        [Route("Items")]
        [HttpGet]
        public async Task<ActionResult<List<ItemData>>> Get()
        {
            var items=await _dataRepository.GetItemsAsync();

            if (items == null)
            {
                return NotFound();
            }
            return Ok(items);
        }

        [Route("Item")]
        [HttpGet("{Id}")]
        public async Task<ActionResult<ItemData>> Get(int Id)
        {
            var item = await _dataRepository.GetItemAsync(Id);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [Route("CreateNewItem")]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody]ItemData item)
        {
            if (item == null)
            {
                return BadRequest();
            }

           await _dataRepository.CreateItemDataAsync(item);

            return CreatedAtAction(nameof(Get), new { Id = item.Id }, item);

        }

       
        [HttpPut("{Id}")]
        public async Task<IActionResult> Put(int Id, [FromBody]ItemData item)
        {
            if (Id == 0)
            {
                return BadRequest();
            }

            var existingItem= await _dataRepository.GetItemAsync(Id);

            if (existingItem == null)
            {
                return NotFound();
            }
            existingItem.Id = Id;
            existingItem.Name=item.Name;
            existingItem.Code=item.Code;

            await _dataRepository.UpdateItemDataAsync(existingItem);
            return NoContent();
        }

        
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(int Id)
        {
            if (Id == 0)
            {
                return BadRequest();
            }

            var existingItemDeleted=await _dataRepository.GetItemAsync(Id);
            await _dataRepository.DeleteItemDataAsync(Id);

            return Ok("Deleted Successfully...!!");
        }
    }
}
