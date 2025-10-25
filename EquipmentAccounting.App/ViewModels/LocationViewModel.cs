using EquipmentAccounting.App.Command;
using EquipmentAccounting.App.Services;
using EquipmentAccounting.Core.Context;
using EquipmentAccounting.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EquipmentAccounting.App.ViewModels
{
    public class LocationViewModel : BaseViewModel
    {
        public AppDbContext _context = new AppDbContext();
        public event Func<Location, bool, Task<Location?>>? EditRequested;

        private readonly LocationService _service;

        private Location? _selected;
        public Location? SelectedLocation
        {
            get => _selected;
            set 
            {
                Set(ref _selected, value);
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<Location> LocationList { get; } = new();

        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public LocationViewModel(LocationService service)
        {
            _service = service;

            LoadCommand = new RelayCommand(async _ => await LoadAsync());
            AddCommand = new RelayCommand(async _ => await AddAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync(), _ => SelectedLocation != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(SelectedLocation.Id), _ => SelectedLocation != null);
            LoadAsync();
        }

        public async Task LoadAsync()
        {
            LocationList.Clear();
            var items = await _service.GetAllAsync();
            foreach (var item in items)
                LocationList.Add(item);
        }

        private async Task AddAsync()
        {
            var newLoc = new Location
            {
                RoomName = "",
                Description = ""
            };

            if (EditRequested != null)
            {
                var result = await EditRequested.Invoke(newLoc, true);
                if (result != null)
                {
                    await _service.AddAsync(result);
                    await LoadAsync();
                }
            }
        }

        private async Task EditAsync()
        {
            if (SelectedLocation == null) return;

            var copy = new Location
            {
                Id = SelectedLocation.Id,
                RoomName = SelectedLocation.RoomName,
                Description = SelectedLocation.Description
            };

            if (EditRequested != null)
            {
                var result = await EditRequested.Invoke(copy, false);
                if (result != null)
                {
                    await _service.UpdateAsync(result);
                    await LoadAsync();
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            var loc = await _context.Locations.FindAsync(id);
            if (loc != null)
            {
                _context.Locations.Remove(loc);
                await _context.SaveChangesAsync();
                await LoadAsync();
            }
        }

    }
}
