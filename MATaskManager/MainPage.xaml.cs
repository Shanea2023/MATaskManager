using MATaskManager.ViewModels;

namespace MATaskManager;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new TasksViewModel();
    }
}
