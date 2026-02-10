using TodoList.Repository;

namespace TodoList.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {

        ITodoListRepository TodoList { get; }

        Task<int> CompleteAsync(CancellationToken cancellationToken);

    }
}
