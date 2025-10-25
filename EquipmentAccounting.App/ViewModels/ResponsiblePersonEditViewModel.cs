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
    public class ResponsiblePersonEditViewModel : BaseViewModel
    {
        private readonly ResponsiblePerson _person;

        public ResponsiblePerson Person => _person;

        public string FullName
        {
            get => _person.FullName;
            set
            {
                if (_person.FullName == value) return;
                _person.FullName = value;
                OnPropertyChanged();
            }
        }

        public string Position
        {
            get => _person.Position;
            set
            {
                if (_person.Position == value) return;
                _person.Position = value;
                OnPropertyChanged();
            }
        }

        public string? Phone
        {
            get => _person.Phone;
            set
            {
                if (_person.Phone == value) return;
                _person.Phone = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<ResponsiblePerson>? OnSave;
        public event Action? OnCancel;

        public ResponsiblePersonEditViewModel(ResponsiblePerson person)
        {
            _person = person ?? throw new ArgumentNullException(nameof(person));
            SaveCommand = new RelayCommand(_ => OnSave?.Invoke(_person));
            CancelCommand = new RelayCommand(_ => OnCancel?.Invoke());
        }
    }
}
