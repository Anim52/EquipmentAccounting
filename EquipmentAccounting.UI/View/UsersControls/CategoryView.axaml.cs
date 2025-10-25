using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using EquipmentAccounting.App.ViewModels;
using EquipmentAccounting.Core.Entities;
using System.Threading.Tasks;

namespace EquipmentAccounting.UI;

public partial class CategoryView : UserControl
{
    public CategoryView()
    {
        InitializeComponent();
        this.DataContextChanged += (_, _) =>
        {
            if (DataContext is CategoryViewModel vm)
                vm.EditRequested += ShowEditWindowAsync;
        };
    }

    private async Task<Category?> ShowEditWindowAsync(Category category, bool isNew)
    {
        var vm = new CategoryEditViewModel(category);
        var window = new CategoryEditWindow { DataContext = vm };

        var tcs = new TaskCompletionSource<Category?>();

        vm.OnSave += c =>
        {
            tcs.TrySetResult(c);
            window.Close();
        };
        vm.OnCancel += () =>
        {
            tcs.TrySetResult(null);
            window.Close();
        };

        if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            await window.ShowDialog(desktop.MainWindow);

        return await tcs.Task;
    }
}
