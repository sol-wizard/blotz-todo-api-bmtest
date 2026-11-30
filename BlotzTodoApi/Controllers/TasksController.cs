using BlotzTodoApi.Data;
using BlotzTodoApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlotzTodoApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(AppDbContext db) : ControllerBase
{
    // GetById, Update and Delete still use this list. Backend Module 2 changes them.
    private static readonly List<TaskItem> _tasks =
    [
        new TaskItem(1, "Buy milk") { Description = "Two bottles, low fat." },
        new TaskItem(2, "Finish homework") { IsDone = true, Description = "Maths pages 10 to 12." },
        new TaskItem(3, "Call Mum") { Description = "Ask about the weekend." },
    ];

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(db.Tasks.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }
        return Ok(task);
    }

    [HttpPost]
    public IActionResult Create(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            return BadRequest("Title is required.");
        }
        task.Id = 0;
        task.CreatedAt = DateTime.UtcNow;
        db.Tasks.Add(task);
        db.SaveChanges();
        return StatusCode(201, task);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem updated)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }
        task.Title = updated.Title;
        task.Description = updated.Description;
        task.IsDone = updated.IsDone;
        task.DueDate = updated.DueDate;
        return Ok(task);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }
        _tasks.Remove(task);
        return Ok();
    }
}
