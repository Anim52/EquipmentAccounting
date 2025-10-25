using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using EquipmentAccounting.App.Services;
using EquipmentAccounting.App.ViewModels;
using EquipmentAccounting.Core.Entities;
using System.Threading.Tasks;

namespace EquipmentAccounting.UI;

public partial class EquipmentView : UserControl
{
    public EquipmentView()
    {
        InitializeComponent();
        if (DataContext is EquipmentViewModel vm)
        {
            vm.EditRequested += ShowEquipmentEditAsync;
        }

        this.DataContextChanged += (_, _) =>
        {
            if (DataContext is EquipmentViewModel vm)
            {
                vm.EditRequested += ShowEquipmentEditAsync;
            }
        };
    }

    private async Task<Equipment?> ShowEquipmentEditAsync(Equipment equipment, bool isNew)
    {
        // Получаем все сервисы
        var equipmentService = App.Resolve<EquipmentService>();
        var categoryService = App.Resolve<CategoryService>();
        var locationService = App.Resolve<LocationService>();
        var responsibleService = App.Resolve<ResponsiblePersonService>();

        // Создаём VM
        var editVm = new EquipmentEditViewModel(
            equipment,
            equipmentService,
            categoryService,
            locationService,
            responsibleService,
            isNew);

        // Подписываемся на события
        var tcs = new TaskCompletionSource<Equipment?>();

        editVm.OnSave += eq =>
        {
            tcs.SetResult(eq);   // Возвращаем equipment при сохранении
        };

        

        // Создаём окно
        var window = new EquipmentEditWindow { DataContext = editVm };

        var parent = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        await window.ShowDialog(parent);

        return await tcs.Task;
    }
}
