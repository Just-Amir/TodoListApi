namespace TodoList
{
    public class CreateTodoItemDto
    {
        public string Title { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
