using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using TodoApp.Models;

namespace TodoApp.Services
{
    public class TaskService
    {
        // The app keeps persistence simple by storing tasks next to the executable as JSON.
        private const string FilePath = "tasks.json";

        public void SaveTasks(ObservableCollection<TaskItem> tasks)
        {
            var json = JsonSerializer.Serialize(tasks);
            File.WriteAllText(FilePath, json);
        }

        public ObservableCollection<TaskItem> LoadTasks()
        {
            if (!File.Exists(FilePath))
                return new ObservableCollection<TaskItem>();

            var json = File.ReadAllText(FilePath);
            var tasks = JsonSerializer.Deserialize<ObservableCollection<TaskItem>>(json);

            // Fall back to an empty collection if the file exists but cannot be deserialized into tasks.
            return tasks ?? new ObservableCollection<TaskItem>();
        }
    }
}
