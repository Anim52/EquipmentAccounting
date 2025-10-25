using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using EquipmentAccounting.App.ViewModels;

namespace EquipmentAccounting.UI;

public partial class LoginView : Window
{
    public LoginView()
    {
        InitializeComponent();
    }

    private void OnRegisterClick(object? sender, RoutedEventArgs e)
    {
        var regWindow = new RegisterView
        {
            DataContext = App.Resolve<RegisterViewModel>()
        };
        regWindow.Show();
        Close();
    }
}