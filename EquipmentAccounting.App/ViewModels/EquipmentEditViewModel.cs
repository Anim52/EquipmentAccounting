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
    public class EquipmentEditViewModel : BaseViewModel
    {
        private readonly Equipment _equipment;
        private readonly bool _isNew;
        private readonly EquipmentService _equipmentService;

        public ObservableCollection<Category> Categories { get; } = new();
        public ObservableCollection<Location> Locations { get; } = new();
        public ObservableCollection<ResponsiblePerson> ResponsiblePeople { get; } = new();

        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (Set(ref _selectedCategory, value) && value != null)
                    _equipment.CategoryId = value.Id;
            }
        }

        private Location? _selectedLocation;
        public Location? SelectedLocation
        {
            get => _selectedLocation;
            set
            {
                if (Set(ref _selectedLocation, value) && value != null)
                    _equipment.LocationId = value.Id;
            }
        }

        private ResponsiblePerson? _selectedResponsible;
        public ResponsiblePerson? SelectedResponsible
        {
            get => _selectedResponsible;
            set
            {
                if (Set(ref _selectedResponsible, value) && value != null)
                    _equipment.ResponsiblePersonId = value.Id;
            }
        }

        public string Name
        {
            get => _equipment.Name;
            set { _equipment.Name = value; OnPropertyChanged(); }
        }

        public string InventoryNumber
        {
            get => _equipment.InventoryNumber;
            set { _equipment.InventoryNumber = value; OnPropertyChanged(); }
        }

        public DateTimeOffset? PurchaseDateOffset
        {
            get => _equipment.PurchaseDate;
            set
            {
                if (value.HasValue)
                {
                    _equipment.PurchaseDate = value.Value.DateTime;
                    OnPropertyChanged(nameof(PurchaseDateOffset));
                }
            }
        }

        public string Condition
        {
            get => _equipment.Condition;
            set { _equipment.Condition = value; OnPropertyChanged(); }
        }

        public EquipmentEditViewModel(
            Equipment equipment,
            EquipmentService equipmentService,
            CategoryService categoryService,
            LocationService locationService,
            ResponsiblePersonService responsibleService,
            bool isNew = false)
        {
            _equipment = equipment;
            _isNew = isNew;
            _equipmentService = equipmentService;

            LoadData(categoryService, locationService, responsibleService);

            if (equipment.CategoryId != 0)
                SelectedCategory = Categories.FirstOrDefault(c => c.Id == equipment.CategoryId);
            if (equipment.LocationId != 0)
                SelectedLocation = Locations.FirstOrDefault(l => l.Id == equipment.LocationId);
            if (equipment.ResponsiblePersonId != 0)
                SelectedResponsible = ResponsiblePeople.FirstOrDefault(r => r.Id == equipment.ResponsiblePersonId);

            SaveCommand = new RelayCommand(async _ => await SaveAsync());
            CancelCommand = new RelayCommand(_ => OnCancel?.Invoke());
        }

        private async void LoadData(CategoryService categoryService, LocationService locationService, ResponsiblePersonService responsibleService)
        {
            var cats = await categoryService.GetAllAsync();
            var locs = await locationService.GetAllAsync();
            var resps = await responsibleService.GetAllAsync();

            Categories.Clear();
            Locations.Clear();
            ResponsiblePeople.Clear();

            foreach (var c in cats) Categories.Add(c);
            foreach (var l in locs) Locations.Add(l);
            foreach (var r in resps) ResponsiblePeople.Add(r);
        }

        private async Task SaveAsync()
        {
            if (_isNew)
                await _equipmentService.AddAsync(_equipment);
            else
                await _equipmentService.UpdateAsync(_equipment);

            OnSave?.Invoke(_equipment);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<Equipment>? OnSave;
        public event Action? OnCancel;
    }
}
