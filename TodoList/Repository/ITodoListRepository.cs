namespace TodoList.Repository
{
    public interface ITodoListRepository
    {
        Task<List<TodoItem>> GetAllItemsAsync();
        Task<TodoItem> GetItemById(int id);
        Task AddAsync(TodoItem todoItem);
        bool DeleteItem(int id);
        void Update(TodoItem todoItem);

    }
}
