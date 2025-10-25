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
    public class CategoryEditViewModel : BaseViewModel
    {
        private readonly Category _category;

        public string Name
        {
            get => _category.Name;
            set { _category.Name = value; OnPropertyChanged(); }
        }

        public string? Description
        {
            get => _category.Description;
            set { _category.Description = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<Category>? OnSave;
        public event Action? OnCancel;

        public CategoryEditViewModel(Category category)
        {
            _category = category;
            SaveCommand = new RelayCommand(_ => OnSave?.Invoke(_category));
            CancelCommand = new RelayCommand(_ => OnCancel?.Invoke());
        }
    }
}
