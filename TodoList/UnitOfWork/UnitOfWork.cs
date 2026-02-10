using TodoList.Repository;

namespace TodoList.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TodoListContext _db;

        public ITodoListRepository TodoList { get; }

        public UnitOfWork(TodoListContext db)
        {
            _db = db;

            TodoList = new TodoListRepository(_db);
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<int> CompleteAsync(CancellationToken cancellationToken)
        {
            return await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
