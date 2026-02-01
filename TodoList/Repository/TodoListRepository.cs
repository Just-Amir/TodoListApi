using Microsoft.EntityFrameworkCore;

namespace TodoList.Repository
{
    public class TodoListRepository(TodoListContext db) : ITodoListRepository
    {
        private readonly TodoListContext _db = db;

        public async Task<List<TodoItem>> GetAllItemsAsync()
        {
            return await _db.TodoItems.ToListAsync();
        }

        public async Task<TodoItem> GetItemById(int id)
        {
            return await _db.TodoItems.FindAsync(id);
        }

        public async Task AddAsync(TodoItem todoItem)
        {
            await _db.TodoItems.AddAsync(todoItem);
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
