using EquipmentAccounting.App.Command;
using EquipmentAccounting.App.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EquipmentAccounting.App.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private bool _isMenuOpen = false;
        private BaseViewModel _currentView;
        private string _currentSection = "Equipment";

        private readonly Dictionary<string, BaseViewModel> _viewMap;

        public bool IsMenuOpen
        {
            get => _isMenuOpen;
            set => Set(ref _isMenuOpen, value);
        }

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set => Set(ref _currentView, value);
        }

        public string CurrentSection
        {
            get => _currentSection;
            set => Set(ref _currentSection, value);
        }

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        public event Action? LogoutRequested;

        public MainViewModel(
            EquipmentViewModel equipmentVm,
            CategoryViewModel categoryVm,
            LocationViewModel locationVm,
            ResponsiblePersonViewModel responsibleVm,
            UserViewModel userVm)
        {
            _viewMap = new Dictionary<string, BaseViewModel>
            {
                ["Equipment"] = equipmentVm,
                ["Category"] = categoryVm,
                ["Location"] = locationVm,
                ["Responsible"] = responsibleVm,
                ["User"] = userVm
            };

            // По умолчанию отображаем оборудование
            _currentView = equipmentVm;

            NavigateCommand = new RelayCommand(OnNavigate);
            LogoutCommand = new RelayCommand(_ => LogoutRequested?.Invoke());
        }

        private void OnNavigate(object? parameter)
        {
            if (parameter is not string section)
                return;

            if (_viewMap.TryGetValue(section, out var viewModel))
            {
                CurrentSection = section;
                CurrentView = viewModel;
            }
        }
    }
}

