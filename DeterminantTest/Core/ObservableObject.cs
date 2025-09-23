
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DeterminantTest.Core
{


    public class ObservableObject:INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string?  propertyName = null)
        {
            PropertyChanged?.Invoke(this, e:new PropertyChangedEventArgs(propertyName));
        }
    }
}
