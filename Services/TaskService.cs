using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using TodoApp.Models;

namespace TodoApp.Services
{
    public class TaskService
    {
        // Tasks are saved in a simple JSON file.
        private const string FilePath = "tasks.json";

        public void SaveTasks(ObservableCollection<TaskItem> tasks)
        {
            // Save the current list to the file.
            var json = JsonSerializer.Serialize(tasks);
            File.WriteAllText(FilePath, json);
        }

        public ObservableCollection<TaskItem> LoadTasks()
        {
            if (!File.Exists(FilePath))
                return new ObservableCollection<TaskItem>();

            // Load the saved file back into a task list.
            var json = File.ReadAllText(FilePath);
            var tasks = JsonSerializer.Deserialize<ObservableCollection<TaskItem>>(json);

            // If the file cannot be read as tasks, start with an empty list.
            return tasks ?? new ObservableCollection<TaskItem>();
        }
    }
}
