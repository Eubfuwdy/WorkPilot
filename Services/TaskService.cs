using WorkPilot.Models;

namespace WorkPilot.Services;

public class TaskService
{
    private readonly StorageService _storageService;
    private List<TaskItem> _tasks;

    public TaskService()
    {
        _storageService = new StorageService();
        _tasks = _storageService.Load();
    }

    public List<TaskItem> GetAllTasks()
    {
        return _tasks;
    }

    public void AddTask(TaskItem task)
    {
        var id = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;

        _tasks.Add(new TaskItem
        {
            Id = id,
            Title = task.Title,
            IsCompleted = false
        });
    }

    public void ToggleStatus(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return;

        task.IsCompleted = !task.IsCompleted;
       _storageService.Save(_tasks);
    }

    public void Remove(int id)
    {
        _tasks.RemoveAll(t => t.Id == id);
        _storageService.Save(_tasks);
    }
}
