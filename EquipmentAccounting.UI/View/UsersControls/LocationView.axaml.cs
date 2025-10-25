using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using EquipmentAccounting.App.Services;
using EquipmentAccounting.App.ViewModels;
using EquipmentAccounting.Core.Context;
using System.Threading.Tasks;
using EntityLocation = EquipmentAccounting.Core.Entities.Location;

namespace EquipmentAccounting.UI;

public partial class LocationView : UserControl
{
    public LocationView()
    {
        InitializeComponent();
        var context = new AppDbContext();
        var service = new LocationService(context);

        // Создаём ViewModel
        var vm = new LocationViewModel(service);

        // Подписываем событие для открытия окна
        vm.EditRequested += OpenEditWindowAsync;

        DataContext = vm;
    }

    private async Task<EntityLocation?> OpenEditWindowAsync(EntityLocation location, bool isNew)
    {
        var editVm = new LocationEditViewModel(location);

        var window = new LocationEditWindow
        {
            DataContext = editVm
        };

        EntityLocation? result = null;
        var tcs = new TaskCompletionSource<EntityLocation?>();

        editVm.OnSave += loc =>
        {
            result = loc;
            tcs.TrySetResult(loc);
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
