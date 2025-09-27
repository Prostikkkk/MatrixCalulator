using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeterminantTest.Core;
using DeterminantTest.MVVM.View;
using DeterminantTest.Services;

namespace DeterminantTest.MVVM.ModelView
{
    class MainViewModel:Core.ViewModel
    {

        private INavigationService _navigation;
        public INavigationService Navigation 
        {
            get => _navigation;
            set
            {
                _navigation = value;
                OnPropertyChanged();
            }
        }

        public  RelayCommand NavigateToHomeCommand{ get; set; }
        public RelayCommand NavigateToSettingsCommand {  get; set; }

        
        public MainViewModel(INavigationService navService)
        {
            Navigation = navService;
            NavigateToHomeCommand = new RelayCommand(execute:o => { Navigation.NavigateTo<HomeViewModel>(); }, canExecute:o=> true);
            NavigateToSettingsCommand = new RelayCommand(execute:o => { Navigation.NavigateTo<SettingsViewModel>(); },
                canExecute:o=> true);

        }
    }
}
