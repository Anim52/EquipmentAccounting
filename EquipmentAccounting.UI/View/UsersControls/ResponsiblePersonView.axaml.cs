using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using EquipmentAccounting.App.Services;
using EquipmentAccounting.App.ViewModels;
using EquipmentAccounting.Core.Context;
using EquipmentAccounting.Core.Entities;
using System.Threading.Tasks;

namespace EquipmentAccounting.UI;

public partial class ResponsiblePersonView : UserControl
{
    public ResponsiblePersonView()
    {
        InitializeComponent();
        var context = new AppDbContext();
        var service = new ResponsiblePersonService(context);

        // создаём ViewModel
        var vm = new ResponsiblePersonViewModel(service);

        // подписываемся на событие открытия окна
        vm.EditRequested += OpenEditWindowAsync;

        DataContext = vm;

        // автозагрузка списка при открытии
        _ = vm.LoadAsync();
    }

    // этот метод будет вызываться при нажатии на "Добавить" или "Изменить"
    private async Task<ResponsiblePerson?> OpenEditWindowAsync(ResponsiblePerson person, bool isNew)
    {
        var editVm = new ResponsiblePersonEditViewModel(person);
        var window = new ResponsiblePersonEditWindow
        {
            DataContext = editVm
        };

        ResponsiblePerson? result = null;
        var tcs = new TaskCompletionSource<ResponsiblePerson?>();

        editVm.OnSave += p =>
        {
            result = p;
            tcs.TrySetResult(p);
            window.Close();
        };

        editVm.OnCancel += () =>
        {
            tcs.TrySetResult(null);
            window.Close();
        };

        await window.ShowDialog((Window)this.VisualRoot!);
        return await tcs.Task;
    }
}
