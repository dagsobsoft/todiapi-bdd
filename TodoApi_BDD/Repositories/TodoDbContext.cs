using Microsoft.EntityFrameworkCore;
using TodoApi_BDD.Dtos;

namespace TodoApi_BDD.Repositories;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions options) : base(options)
    {
        
    }
    public DbSet<TodoItem> TodoItems { get; set; }
}