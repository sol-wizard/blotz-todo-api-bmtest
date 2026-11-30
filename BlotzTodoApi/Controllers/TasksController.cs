using BlotzTodoApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlotzTodoApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> _tasks =
    [
        new TaskItem(1, "Buy milk"),
        new TaskItem(2, "Finish homework") { IsDone = true },
        new TaskItem(3, "Call Mum"),
    ];

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_tasks);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        return Ok(task);
    }

    [HttpPost]
    public IActionResult Create(TaskItem task)
    {
        task.Id = _tasks.Max(t => t.Id) + 1;
        _tasks.Add(task);
        return Ok(task);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem updated)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        task!.Title = updated.Title;
        task.IsDone = updated.IsDone;
        task.DueDate = updated.DueDate;
        return Ok(task);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        _tasks.Remove(task!);
        return Ok();
    }
}
