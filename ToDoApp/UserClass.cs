using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ToDoApp
{
    public class UserClass : INotifyPropertyChanged
    {
        int    _user_id;
        string _first_name;
        string _last_name;
        string _email;
        string _time_modified;

        public int user_id
        {
            get => _user_id;
            set { _user_id = value; OnPropertyChanged(); }
        }

        public string first_name
        {
            get => _first_name;
            set { _first_name = value; OnPropertyChanged(); }
        }

        public string last_name
        {
            get => _last_name;
            set { _last_name = value; OnPropertyChanged(); }
        }

        public string email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string time_modified
        {
            get => _time_modified;
            set { _time_modified = value; OnPropertyChanged(); }
        }

        /// <summary>Full display name derived from first + last.</summary>
        public string full_name => $"{first_name} {last_name}".Trim();

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
