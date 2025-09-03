using TodoApi_BDD.Dtos;

namespace TodoApi_BDD.Repositories;

public interface ITodoRepository
{
    IEnumerable<TodoItem> GetAllTodoItems();
    Task Add(TodoItemDto todoItemDto);
    Task MarkAsCompleted(int id);
    Task UpdateTodoItem(int id, TodoItemDto todoItemDto);
    IEnumerable<TodoItem> GetAllOpenTodoItems();
}