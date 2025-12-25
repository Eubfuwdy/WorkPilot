using WorkPilot.Services;

namespace WorkPilot.UI;

public class Menu
{
    private readonly TaskService _service = new();

    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== WorkPilot ===");
            Console.WriteLine("1 - Lista de Tarefas");
            Console.WriteLine("2 - Adicionar Tarefa");   
            Console.WriteLine("3 - Concluir Tarefa");
            Console.WriteLine("4 - Remover Tarefa");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            var option = Console.ReadLine();    

            switch (option)
            {
                case "1": List(); break;
                case "2": Add();break;   
                case "3": Toggle(); break; 
                case "4": Remove(); break;    
                case "0": return;
                default:
                    Console.WriteLine("Opção inválida. Pressione Enter para continuar...");
                    Console.ReadLine();
                    break;
            }                
        }
    }

    private void List()
    {
        Console.Clear();
        foreach (var task in _service.GetAllTasks())
        {
            var status = task.IsCompleted ? "[X]" : "[ ]";
            Console.WriteLine($"{task.Id}. {status} {task.Title}");
        }
    }

    private void Add()
    {
        Console.Write("Titulo: ");
        var title = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(title))
        {
            _service.AddTask(new Models.TaskItem { Title = title });
        }
    }

    private void Toggle()
    {
        Console.Write("ID da Tarefa para concluir: ");
        if (int.TryParse(Console.ReadLine(), out var id))
        {
            _service.ToggleStatus(id);
        }
    }

    private void Remove()
    {
        Console.Write("ID da tarefa: ");
        if (int.TryParse(Console.ReadLine(), out int id))
            _service.Remove(id);
    }

    private void Pause()
    {
        Console.WriteLine("\nPressione ENTER para continuar...");
        Console.ReadLine();
    }
}

        