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
    public class CategoryViewModel : BaseViewModel
    {
        private readonly CategoryService _service;
        public ObservableCollection<Category> Categories { get; } = new();

        private Category? _selected;
        public Category? Selected
        {
            get => _selected;
            set 
            {
                Set(ref _selected, value, nameof(Selected));
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            } 

        }

        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public event Func<Category, bool, Task<Category?>>? EditRequested;

        public CategoryViewModel(CategoryService service)
        {
            _service = service;
            LoadCommand = new RelayCommand(async _ => await LoadAsync());
            AddCommand = new RelayCommand(async _ => await AddAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync(), _ => Selected != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => Selected != null);
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            Categories.Clear();
            foreach (var c in await _service.GetAllAsync())
                Categories.Add(c);
        }

        private async Task AddAsync()
        {
            var newCategory = new Category { Name = "", Description = "" };
            if (EditRequested != null)
            {
                var result = await EditRequested.Invoke(newCategory, true);
                if (result != null)
                {
                    await _service.AddCategoryAsync(result);
                    await LoadAsync();
                }
            }
        }

        private async Task EditAsync()
        {
            if (Selected == null) return;
            var copy = new Category { Id = Selected.Id, Name = Selected.Name, Description = Selected.Description };
            if (EditRequested != null)
            {
                var result = await EditRequested.Invoke(copy, false);
                if (result != null)
                {
                    await _service.UpdateCategoryAsync(result);
                    await LoadAsync();
                }
            }
        }

        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _service.DeleteCategoryAsync(Selected.Id);
            await LoadAsync();
        }
    }
}
