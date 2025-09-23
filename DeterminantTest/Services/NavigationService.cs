

using DeterminantTest.Core;

namespace DeterminantTest.Services
{
 
    public interface INavigationService
    {
        ViewModel CurrentView {  get; }
        void NavigateTo<T>() where T: ViewModel;
    }
    internal class NavigationService : ObservableObject, INavigationService
    {
        private ViewModel _currentView;
        private readonly Func<Type, ViewModel> viewModelFactory;

        public ViewModel CurrentView 
        {
            get => _currentView;
            private set { 
                _currentView = value;
                OnPropertyChanged();
            }
        }


        public NavigationService(Func<Type, ViewModel> viewModelFactory)
        {
            this.viewModelFactory = viewModelFactory;
        }
        public void NavigateTo<TViewModel>() where TViewModel : ViewModel
        {
            ViewModel viewModel = this.viewModelFactory.Invoke(typeof(TViewModel));
            CurrentView = viewModel;
        }
    }
}
