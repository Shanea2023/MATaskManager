using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MATaskManager.Model;

namespace MATaskManager.ViewModels
{
    public partial class TasksViewModel : ObservableObject // Req #10: INotifyPropertyChanged
    {
        [ObservableProperty]
        private string newTaskTitle;

        [ObservableProperty]
        private TaskItem selectedTask; // Req #3 Support

        // Req #9: ObservableCollection
        public ObservableCollection<TaskItem> Tasks { get; } = new();

        [RelayCommand] // Req #4: Command
        private void AddTask()
        {
            if (string.IsNullOrWhiteSpace(NewTaskTitle)) return;

            Tasks.Add(new TaskItem { Title = NewTaskTitle, IsCompleted = false });
            NewTaskTitle = string.Empty;
            UpdateCounts();
        }

        [RelayCommand]
        private void DeleteTask(TaskItem task)
        {
            if (Tasks.Contains(task)) { Tasks.Remove(task); UpdateCounts(); }
        }

        [RelayCommand]
        private async Task EditTask(TaskItem task)
        {
            string newTitle = await Shell.Current.DisplayPromptAsync("Edit", "Name:", initialValue: task.Title);
            if (!string.IsNullOrWhiteSpace(newTitle)) task.Title = newTitle;
        }

        public void UpdateCounts()
        {
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(CompletedCount));
        }

        public int TotalCount => Tasks.Count;
        public int CompletedCount => Tasks.Count(t => t.IsCompleted);
    }
}