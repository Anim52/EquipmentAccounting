using EquipmentAccounting.App.Command;
using EquipmentAccounting.App.Services;
using EquipmentAccounting.Core.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EquipmentAccounting.App.ViewModels
{
    public class EquipmentViewModel : BaseViewModel
    {
        public event Func<Equipment, bool, Task<Equipment?>>? EditRequested;

        private readonly EquipmentService _equipmentService;

        private Equipment? _selectedEquipment;
        public Equipment? SelectedEquipment
        {
            get => _selectedEquipment;
            set => Set(ref _selectedEquipment, value);
        }

        public ObservableCollection<Equipment> EquipmentList { get; } = new();

        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public EquipmentViewModel(EquipmentService equipmentService)
        {
            _equipmentService = equipmentService;

            LoadCommand = new RelayCommand(async _ => await LoadAsync());
            AddCommand = new RelayCommand(async _ => await AddAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync(), _ => SelectedEquipment != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedEquipment != null);
        }

        public async Task LoadAsync()
        {
            EquipmentList.Clear();
            var items = await _equipmentService.GetAllAsync();
            foreach (var item in items)
                EquipmentList.Add(item);
        }

        private async Task AddAsync()
        {
            var newEquipment = new Equipment
            {
                Name = "",
                InventoryNumber = "",
                PurchaseDate = DateTime.Now,
                Condition = "Исправен"
            };

            if (EditRequested != null)
            {
                var result = await EditRequested.Invoke(newEquipment, true);
                if (result != null)
                {
                    await _equipmentService.AddAsync(result);
                    await LoadAsync();
                }
            }
        }

        private async Task EditAsync()
        {
            if (SelectedEquipment == null) return;

            var copy = new Equipment
            {
                Id = SelectedEquipment.Id,
                Name = SelectedEquipment.Name,
                InventoryNumber = SelectedEquipment.InventoryNumber,
                PurchaseDate = SelectedEquipment.PurchaseDate,
                Condition = SelectedEquipment.Condition,
                CategoryId = SelectedEquipment.CategoryId,
                LocationId = SelectedEquipment.LocationId,
                ResponsiblePersonId = SelectedEquipment.ResponsiblePersonId
            };

            if (EditRequested != null)
            {
                var result = await EditRequested.Invoke(copy, false);
                if (result != null)
                {
                    await _equipmentService.UpdateAsync(result);
                    await LoadAsync();
                }
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedEquipment == null) return;
            await _equipmentService.DeleteAsync(SelectedEquipment);
            await LoadAsync();
        }
    }
}
