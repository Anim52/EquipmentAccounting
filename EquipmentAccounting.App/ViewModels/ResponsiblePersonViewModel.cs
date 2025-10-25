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
    public class ResponsiblePersonViewModel : BaseViewModel
    {
        public event Func<ResponsiblePerson, bool, Task<ResponsiblePerson?>>? EditRequested;

        private readonly ResponsiblePersonService _service;

        private ResponsiblePerson? _selected;
        public ResponsiblePerson? SelectedResponsible
        {
            get => _selected;
            set 
            {
                Set(ref _selected, value);
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<ResponsiblePerson> ResponsibleList { get; } = new();

        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public ResponsiblePersonViewModel(ResponsiblePersonService service)
        {
            _service = service;

            LoadCommand = new RelayCommand(async _ => await LoadAsync());
            AddCommand = new RelayCommand(async _ => await AddAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync(), _ => SelectedResponsible != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedResponsible != null);
        }

        public async Task LoadAsync()
        {
            ResponsibleList.Clear();
            var items = await _service.GetAllAsync();
            foreach (var item in items)
                ResponsibleList.Add(item);
        }

        private async Task AddAsync()
        {
            var newPerson = new ResponsiblePerson
            {
                FullName = "",
                Position = "",
                Phone = ""
            };

            if (EditRequested != null)
            {
                var result = await EditRequested.Invoke(newPerson, true);
                if (result != null)
                {
                    await _service.AddAsync(result);
                    await LoadAsync();
                }
            }
        }

        private async Task EditAsync()
        {
            if (SelectedResponsible == null) return;

            var copy = new ResponsiblePerson
            {
                Id = SelectedResponsible.Id,
                FullName = SelectedResponsible.FullName,
                Position = SelectedResponsible.Position,
                Phone = SelectedResponsible.Phone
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

        private async Task DeleteAsync()
        {
            if (SelectedResponsible == null) return;
            await _service.DeleteAsync(SelectedResponsible);
            await LoadAsync();
        }
    }
}
