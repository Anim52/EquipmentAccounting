using EquipmentAccounting.App.Command;
using EquipmentAccounting.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EquipmentAccounting.App.ViewModels
{
    public class LocationEditViewModel : BaseViewModel
    {
        private readonly Location _location;

        public Location Location => _location;

        public string RoomName
        {
            get => _location.RoomName;
            set
            {
                if (_location.RoomName == value) return;
                _location.RoomName = value;
                OnPropertyChanged();
            }
        }

        public string? Description
        {
            get => _location.Description;
            set
            {
                if (_location.Description == value) return;
                _location.Description = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<Location>? OnSave;
        public event Action? OnCancel;

        public LocationEditViewModel(Location location)
        {
            _location = location ?? throw new ArgumentNullException(nameof(location));
            SaveCommand = new RelayCommand(_ => OnSave?.Invoke(_location));
            CancelCommand = new RelayCommand(_ => OnCancel?.Invoke());
        }
    }
}
