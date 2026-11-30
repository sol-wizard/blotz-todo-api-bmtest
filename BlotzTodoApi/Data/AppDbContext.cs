using BlotzTodoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BlotzTodoApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
