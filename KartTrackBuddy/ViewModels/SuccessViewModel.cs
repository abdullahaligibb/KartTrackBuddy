using System.Collections.Generic;
using KartTrackBuddy.Models;
using Microsoft.Maui.Controls;

namespace KartTrackBuddy.ViewModels
{
    public class SuccessViewModel : BaseViewModel, IQueryAttributable
    {
        private LapTimeEntry? _entry;

        public LapTimeEntry? Entry
        {
            get => _entry;
            set
            {
                _entry = value;
                OnPropertyChanged();
            }
        }

        public Command AddAnotherCommand { get; }
        public Command GoToOverviewCommand { get; }

        public SuccessViewModel()
        {
            AddAnotherCommand = new Command(async () => await Shell.Current.GoToAsync("//addlap"));
            GoToOverviewCommand = new Command(async () => await Shell.Current.GoToAsync("//times"));
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("entry", out var obj) && obj is LapTimeEntry e)
            {
                Entry = e;
            }
        }
    }
}
