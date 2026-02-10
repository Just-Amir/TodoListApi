using Microsoft.AspNetCore.Mvc;
using TodoList;
using TodoList.UnitOfWork;

namespace TodoListApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController(IUnitOfWork unitOfWork) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<TodoItem>>> GetAll([FromQuery] bool? isCompleted, CancellationToken cancellationToken)
        {

            var items = await unitOfWork.TodoList.GetAllItemsAsync(cancellationToken);

            if (isCompleted.HasValue)
            {
                items = items.Where(item => item.IsCompleted == isCompleted.Value).ToList();
            }

            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> GetById(int id, CancellationToken cancellationToken)
        {
            var item = await unitOfWork.TodoList.GetItemById(id, cancellationToken);
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTodoItemDto todoItem, CancellationToken cancellationToken)
        {
            var newItem = new TodoItem { Title = todoItem.Title, IsCompleted = todoItem.IsCompleted };
            await unitOfWork.TodoList.AddAsync(newItem, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateTodoItemDto todoItem, CancellationToken cancellationToken)
        {
            var temTodoItem = await unitOfWork.TodoList.GetItemById(id, cancellationToken);
            if (temTodoItem == null)
                return NotFound();
            temTodoItem.Title = todoItem.Title;
            temTodoItem.IsCompleted = todoItem.IsCompleted;
            unitOfWork.TodoList.Update(temTodoItem);
            await unitOfWork.CompleteAsync(cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var isDeleted = unitOfWork.TodoList.DeleteItem(id);
            if (!isDeleted)
                return NotFound();
            await unitOfWork.CompleteAsync(cancellationToken);
            return NoContent();
        }

        [HttpGet("error-test")]
        public IActionResult TestError()
        {
            throw new Exception("این یک خطای آزمایشی برای تست میدل‌ور است!");
        }
    }
}
