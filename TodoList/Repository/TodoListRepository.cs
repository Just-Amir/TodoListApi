using Microsoft.EntityFrameworkCore;

namespace TodoList.Repository
{
    public class TodoListRepository(TodoListContext db) : ITodoListRepository
    {
        private readonly TodoListContext _db = db;

        public async Task<List<TodoItem>> GetAllItemsAsync(CancellationToken cancellationToken)
        {
            return await _db.TodoItems.ToListAsync(cancellationToken);
        }

        public async Task<TodoItem> GetItemById(int id, CancellationToken cancellationToken)
        {
            return await _db.TodoItems.FindAsync(id, cancellationToken);
        }

        public async Task AddAsync(TodoItem todoItem, CancellationToken cancellationToken)
        {
            await _db.TodoItems.AddAsync(todoItem, cancellationToken);
        }

        public bool DeleteItem(int id)
        {
            var todoItem = _db.TodoItems.Find(id);

            if (todoItem == null)
                return false;

            _db.TodoItems.Remove(todoItem);
            return true;
        }

        public void Update(TodoItem todoItem)
        {
            _db.TodoItems.Update(todoItem);
        }

    }
}
