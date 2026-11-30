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
}
