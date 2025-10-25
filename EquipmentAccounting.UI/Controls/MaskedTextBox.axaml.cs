using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using EquipmentAccounting.App.Command;
using System.Windows.Input;

namespace EquipmentAccounting.UI;

public partial class MaskedTextBox : UserControl
{
    public static readonly StyledProperty<string?> PasswordProperty =
       AvaloniaProperty.Register<MaskedTextBox, string?>(nameof(Password));

    public static readonly StyledProperty<bool> IsPasswordVisibleProperty =
        AvaloniaProperty.Register<MaskedTextBox, bool>(nameof(IsPasswordVisible));

    public string? Password
    {
        get => GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    public bool IsPasswordVisible
    {
        get => GetValue(IsPasswordVisibleProperty);
        set => SetValue(IsPasswordVisibleProperty, value);
    }

    public ICommand ToggleVisibilityCommand { get; }

    public MaskedTextBox()
    {
        InitializeComponent();

        ToggleVisibilityCommand = new RelayCommand(_ =>
        {
            IsPasswordVisible = !IsPasswordVisible;
        });
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}