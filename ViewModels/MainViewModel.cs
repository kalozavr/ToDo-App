using System.Collections.ObjectModel;
using TodoApp.Commands;
using TodoApp.Models;
using TodoApp.Services;
using System.ComponentModel;
using System.Collections.Generic;

namespace TodoApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private string _newTaskTitle = string.Empty;
        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set
            {
                _newTaskTitle = value;
                OnPropertyChanged();
                AddTaskCommand?.RaiseCanExecuteChanged();
                UpdateTaskCommand?.RaiseCanExecuteChanged();
            }
        }

        private string _newTaskDescription = string.Empty;
        public string NewTaskDescription
        {
            get => _newTaskDescription;
            set
            {
                _newTaskDescription = value;
                OnPropertyChanged();
            }
        }

        private TaskItem? _selectedTask;
        public TaskItem? SelectedTask
        {
            get => _selectedTask;
            set
            {
                _selectedTask = value;
                OnPropertyChanged();

                if (_selectedTask != null)
                {
                    // Mirror the selected task into the form fields so the same panel can be used for editing.
                    NewTaskTitle = _selectedTask.Title;
                    NewTaskDescription = _selectedTask.Description;
                    SelectedPriority = _selectedTask.Priority;
                    SelectedCategory = _selectedTask.Category;
                    SelectedDueDate = _selectedTask.DueDate;
                }

                UpdateTaskCommand?.RaiseCanExecuteChanged();
            }
        }

        private DateTime? _selectedDueDate;
        public DateTime? SelectedDueDate
        {
            get => _selectedDueDate;
            set
            {
                _selectedDueDate = value;
                OnPropertyChanged();
            }
        }

        private string _selectedPriority = "Medium";
        public string SelectedPriority
        {
            get => _selectedPriority;
            set
            {
                _selectedPriority = value;
                OnPropertyChanged();
            }
        }

        private string _selectedCategory = "General";
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
            }
        }

        public List<string> Priorities { get; } = new List<string> { "Low", "Medium", "High" };

        public List<string> Categories { get; } = new List<string> { "General", "Study", "Work", "Personal" };

        private readonly TaskService _taskService;
        public ObservableCollection<TaskItem> Tasks { get; set; }
        public RelayCommand AddTaskCommand { get; set; }
        public RelayCommand<TaskItem> DeleteTaskCommand { get; set; }
        public RelayCommand UpdateTaskCommand { get; set; }

        public MainViewModel()
        {
            _taskService = new TaskService();
            Tasks = _taskService.LoadTasks();

            foreach (var task in Tasks)
            {
                // Persist checkbox and inline task edits immediately when an existing task changes.
                task.PropertyChanged += Task_PropertyChanged;
            }

            AddTaskCommand = new RelayCommand(AddTask, CanAddTask);
            DeleteTaskCommand = new RelayCommand<TaskItem>(DeleteTask);
            UpdateTaskCommand = new RelayCommand(UpdateTask, CanUpdateTask);
        }

        private bool CanAddTask()
        {
            return !string.IsNullOrWhiteSpace(NewTaskTitle);
        }

        private void AddTask()
        {
            var newTask = new TaskItem
            {
                Title = NewTaskTitle,
                Description = NewTaskDescription,
                Priority = SelectedPriority,
                Category = SelectedCategory,
                DueDate = SelectedDueDate,
                IsCompleted = false
            };

            newTask.PropertyChanged += Task_PropertyChanged;
            Tasks.Add(newTask);

            _taskService.SaveTasks(Tasks);

            // Reset the form after adding so the next task starts from a clean state.
            NewTaskTitle = string.Empty;
            NewTaskDescription = string.Empty;
            SelectedPriority = "Medium";
            SelectedCategory = "General";
        }

        private void DeleteTask(TaskItem task)
        {
            if (task == null)
                return;

            task.PropertyChanged -= Task_PropertyChanged;
            Tasks.Remove(task);
            _taskService.SaveTasks(Tasks);
        }

        private bool CanUpdateTask()
        {
            return SelectedTask != null && !string.IsNullOrWhiteSpace(NewTaskTitle);
        }

        private void UpdateTask()
        {
            if (SelectedTask == null)
                return;

            // Update the existing task instance so bindings refresh in place inside the list.
            SelectedTask.Title = NewTaskTitle;
            SelectedTask.Description = NewTaskDescription;
            SelectedTask.Priority = SelectedPriority;
            SelectedTask.Category = SelectedCategory;
            SelectedTask.DueDate = SelectedDueDate;

            _taskService.SaveTasks(Tasks);

            NewTaskTitle = string.Empty;
            NewTaskDescription = string.Empty;
            SelectedPriority = "Medium";
            SelectedCategory = "General";
            SelectedTask = null;
            SelectedDueDate = null;
        }

        private void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Any change on a task item should be persisted, including completion toggles from the list.
            _taskService.SaveTasks(Tasks);
        }
    }
}
