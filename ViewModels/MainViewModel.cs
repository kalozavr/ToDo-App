using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using TodoApp.Commands;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.ViewModels
{
    // Connects the window to the task data and the buttons.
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

                // Refresh the Add and Update buttons when the title changes.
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
                    // Put the selected task into the form so the user can edit it.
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

        // These values are shown in the priority drop-down.
        public List<string> Priorities { get; } = new List<string> { "Low", "Medium", "High" };

        // These values are shown in the category drop-down.
        public List<string> Categories { get; } = new List<string> { "General", "Study", "Work", "Personal" };

        private readonly TaskService _taskService;
        public ObservableCollection<TaskItem> Tasks { get; set; }
        public RelayCommand AddTaskCommand { get; set; }
        public RelayCommand<TaskItem> DeleteTaskCommand { get; set; }
        public RelayCommand UpdateTaskCommand { get; set; }

        public MainViewModel()
        {
            _taskService = new TaskService();

            // Load saved tasks when the app opens.
            Tasks = _taskService.LoadTasks();

            foreach (var task in Tasks)
            {
                // Save changes made directly on a task, like the Completed checkbox.
                task.PropertyChanged += Task_PropertyChanged;
            }

            // Connect UI buttons to the methods below.
            AddTaskCommand = new RelayCommand(AddTask, CanAddTask);
            DeleteTaskCommand = new RelayCommand<TaskItem>(DeleteTask);
            UpdateTaskCommand = new RelayCommand(UpdateTask, CanUpdateTask);
        }

        private bool CanAddTask()
        {
            // A task needs at least a title before it can be added.
            return !string.IsNullOrWhiteSpace(NewTaskTitle);
        }

        private void AddTask()
        {
            // Create a new task from the values currently in the form.
            var newTask = new TaskItem
            {
                Title = NewTaskTitle,
                Description = NewTaskDescription,
                Priority = SelectedPriority,
                Category = SelectedCategory,
                DueDate = SelectedDueDate,
                IsCompleted = false
            };

            // Save later changes made directly on this task too.
            newTask.PropertyChanged += Task_PropertyChanged;
            Tasks.Add(newTask);

            _taskService.SaveTasks(Tasks);

            // Clear the form after adding the task.
            NewTaskTitle = string.Empty;
            NewTaskDescription = string.Empty;
            SelectedPriority = "Medium";
            SelectedCategory = "General";
            SelectedDueDate = null;
        }

        private void DeleteTask(TaskItem task)
        {
            if (task == null)
                return;

            // Stop listening to this task before removing it.
            task.PropertyChanged -= Task_PropertyChanged;
            Tasks.Remove(task);
            _taskService.SaveTasks(Tasks);
        }

        private bool CanUpdateTask()
        {
            // Update only works when a task is selected and the title is not empty.
            return SelectedTask != null && !string.IsNullOrWhiteSpace(NewTaskTitle);
        }

        private void UpdateTask()
        {
            if (SelectedTask == null)
                return;

            // Change the selected task instead of creating a new one.
            SelectedTask.Title = NewTaskTitle;
            SelectedTask.Description = NewTaskDescription;
            SelectedTask.Priority = SelectedPriority;
            SelectedTask.Category = SelectedCategory;
            SelectedTask.DueDate = SelectedDueDate;

            _taskService.SaveTasks(Tasks);

            // Clear the form and leave edit mode.
            NewTaskTitle = string.Empty;
            NewTaskDescription = string.Empty;
            SelectedPriority = "Medium";
            SelectedCategory = "General";
            SelectedTask = null;
            SelectedDueDate = null;
        }

        private void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Save right away when a task changes in the list.
            _taskService.SaveTasks(Tasks);
        }
    }
}
