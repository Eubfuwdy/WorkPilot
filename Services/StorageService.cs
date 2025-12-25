using System.Text.Json;
using WorkPilot.Models;

namespace WorkPilot.Services;

public class StorageService
{
    private readonly string _filePath = "Data/tasks.json";

    public List<TaskItem> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new();
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new();
    }

    public void Save(List<TaskItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions 
        { 
            WriteIndented = true 
        });

        File.WriteAllText(_filePath, json);
    }
}