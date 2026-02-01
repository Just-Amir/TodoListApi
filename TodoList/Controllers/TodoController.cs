using Microsoft.AspNetCore.Mvc;
using TodoList;
using TodoList.UnitOfWork;

namespace TodoListApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController(IUnitOfWork unitOfWork) : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        [HttpGet]
        public async Task<ActionResult<List<TodoItem>>> GetAll([FromQuery] bool? isCompleted)
        {
            var items = await _unitOfWork.TodoList.GetAllItemsAsync();

            if (isCompleted.HasValue)
            {
                items = items.Where(item => item.IsCompleted == isCompleted.Value).ToList();
            }

            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> GetById(int id)
        {
            var item = await _unitOfWork.TodoList.GetItemById(id);
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTodoItemDto todoItem)
        {
            var newItem = new TodoItem { Title = todoItem.Title, IsCompleted = todoItem.IsCompleted };
            await _unitOfWork.TodoList.AddAsync(newItem);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateTodoItemDto todoItem)
        {
            var temTodoItem = await _unitOfWork.TodoList.GetItemById(id);
            if (temTodoItem == null)
                return BadRequest();
            temTodoItem.Title = todoItem.Title;
            temTodoItem.IsCompleted = todoItem.IsCompleted;
            _unitOfWork.TodoList.Update(temTodoItem);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = _unitOfWork.TodoList.DeleteItem(id);
            if (!isDeleted)
                return NotFound();
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }
    }
}
