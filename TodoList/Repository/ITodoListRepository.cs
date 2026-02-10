namespace TodoList.Repository
{
    public interface ITodoListRepository
    {
        Task<List<TodoItem>> GetAllItemsAsync(CancellationToken cancellationToken);
        Task<TodoItem> GetItemById(int id, CancellationToken cancellationToken);
        Task AddAsync(TodoItem todoItem, CancellationToken cancellationToken);
        bool DeleteItem(int id);
        void Update(TodoItem todoItem);

    }
}
