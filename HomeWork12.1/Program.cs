using System.Threading.Tasks;

namespace ToDoList
{
    class Program
    {
        static List<string> tasks = new List<string>();
        static List<bool> completed = new List<bool>();
        static string filePath = "tasks.txt";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Task List =====");
                Console.WriteLine("1. Add task");
                Console.WriteLine("2. Show all tasks");
                Console.WriteLine("3. Mark as done");
                Console.WriteLine("4. Delete task");
                Console.WriteLine("5. Show saved list:");
                Console.WriteLine("0. exit");
                Console.Write("\nchoose option: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;
                    case "2":
                        ShowAllTasks();
                        break;
                    case "3":
                        MarkAsCompleted();
                        break;
                    case "4":
                        DeleteTask();
                        break;
                    case "5":
                        LoadSavedTasks();
                        break;
                    case "0":
                        SaveTasksToFile();
                        Console.WriteLine("List saved.");
                        return;
                    default:
                        Console.WriteLine("Incorrect choose! press enter");
                        break;
                }

                Console.WriteLine("\nPress enter to continue");
                Console.ReadKey();
            }
        }
    static void AddTask()
{
    Console.Write("Write new task name: ");
    string task = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(task))
    {
        Console.WriteLine("Name can`t be null!");
        return;
    }

    tasks.Add(task);
    completed.Add(false);
    SaveTasksToFile();
    Console.WriteLine("Added succes!");
}

static void ShowAllTasks()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Task list is null!");
        return;
    }

    Console.WriteLine("Your Tasks:");
    for (int i = 0; i < tasks.Count; i++)
    {
        string status = completed[i] ? "[✓]" : "[ ]";
        Console.WriteLine($"{i + 1}. {status} {tasks[i]}");
    }
}

static void MarkAsCompleted()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("There no tasks to mark!");
        return;
    }

    ShowAllTasks();
    Console.Write("\nWrite num of task to mark: ");

    if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= tasks.Count)
    {
        if (!completed[index - 1])
        {
            completed[index - 1] = true;
            SaveTasksToFile();
            Console.WriteLine("Task marked like done!");
        }
        else
        {
            Console.WriteLine("This task ia already marked.");
        }
    }
    else
    {
        Console.WriteLine("incorrec number!");
    }
}

static void DeleteTask()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("There no tasks to delete!");
        return;
    }

    ShowAllTasks();
    Console.Write("\nWrite task num to delete: ");

    if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= tasks.Count)
    {
        Console.WriteLine($"Task \"{tasks[index - 1]}\" deleted.");
        tasks.RemoveAt(index - 1);
        completed.RemoveAt(index - 1);
        SaveTasksToFile();
    }
    else
    {
        Console.WriteLine("incorrec number!");
    }
}

static void LoadSavedTasks()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Task list is null.Nothing to save.");
    }
    else
    {
        Console.WriteLine("Saved tasks:");
        ShowAllTasks();
    }
}

static void SaveTasksToFile()
{
    try
    {
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                writer.WriteLine($"{tasks[i]}|{completed[i]}");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error while saving: {ex.Message}");
    }
}

static void LoadTasksFromFile()
{
    if (!File.Exists(filePath)) return;

    try
    {
        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] parts = line.Split('|');
            if (parts.Length == 2)
            {
                tasks.Add(parts[0]);
                completed.Add(bool.Parse(parts[1]));
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error while loading: {ex.Message}");
    }
}
    }
}