using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using KartTrackBuddy.Services;

namespace KartTrackBuddy.Views
{
    public partial class SettingsPage : ContentPage
    {
        private readonly SettingsViewModel _vm = new SettingsViewModel();

        public SettingsPage()
        {
            InitializeComponent();
            BindingContext = _vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.LoadTracksFromDataStoreAsync();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//home");
        }
        private async void OnExportCsvClicked(object sender, EventArgs e)
        {
            var csvExportService = Application.Current?.Handler?.MauiContext?.Services.GetService(typeof(ICsvExportService)) as ICsvExportService;

            if (csvExportService == null)
            {
                await DisplayAlert("Export", "CSV-Export ist nicht verfügbar.", "OK");
                return;
            }

            var path = await csvExportService.ExportAsync();

            if (path == null)
            {
                await DisplayAlert("Export", "Keine Daten zum Exportieren", "OK");
                return;
            }

            await Share.RequestAsync(new ShareFileRequest
            {
                File = new ShareFile(path)
            });
        }
    }

    public class SettingsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<string> ThemeOptions { get; } = new ObservableCollection<string>
        {
            "System",
            "Hell",
            "Dunkel"
        };

        public ObservableCollection<string> Tracks { get; } = new ObservableCollection<string>();

        private string _selectedThemeOption;
        public string SelectedThemeOption
        {
            get => _selectedThemeOption;
            set
            {
                if (_selectedThemeOption == value) return;
                _selectedThemeOption = value ?? "System";
                KartTrackBuddy.App.ApplyTheme(ToStoredTheme(_selectedThemeOption));
                OnPropertyChanged();
            }
        }

        private bool _indoorDefault;
        public bool IndoorDefault
        {
            get => _indoorDefault;
            set
            {
                if (_indoorDefault == value) return;
                _indoorDefault = value;
                Preferences.Set("IndoorDefault", value);
                OnPropertyChanged();
            }
        }

        private string _defaultTrack;
        public string DefaultTrack
        {
            get => _defaultTrack;
            set
            {
                if (_defaultTrack == value) return;
                _defaultTrack = value ?? "";
                Preferences.Set("DefaultTrack", _defaultTrack);
                OnPropertyChanged();
            }
        }

        private double _textSize;
        public double TextSize
        {
            get => _textSize;
            set
            {
                if (Math.Abs(_textSize - value) < 0.01) return;
                _textSize = value;

                Preferences.Set("TextSize", value);
                KartTrackBuddy.App.ApplyUiFontSizes(value);

                OnPropertyChanged();
                OnPropertyChanged(nameof(PreviewText));
            }
        }

        public string PreviewText => $"Vorschau: So sieht Text aus ({(int)TextSize}px)";

        public SettingsViewModel()
        {
            _indoorDefault = Preferences.Get("IndoorDefault", false);
            _defaultTrack = Preferences.Get("DefaultTrack", "");
            _selectedThemeOption = ToThemeOption(Preferences.Get("AppTheme", "System"));

            double savedSize = Preferences.Get("TextSize", -1d);
            if (savedSize < 0)
            {
                savedSize = Preferences.Get("UiFontSize", 14d);
                Preferences.Set("TextSize", savedSize);
            }

            _textSize = savedSize;
        }

        public async System.Threading.Tasks.Task LoadTracksFromDataStoreAsync()
        {
            var dataStore = Application.Current?.Handler?.MauiContext?.Services.GetService(typeof(IDataStore)) as IDataStore;

            HashSet<string> tracks = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (dataStore != null)
            {
                try
                {
                    var storedTracks = await dataStore.GetTracksAsync();
                    foreach (var track in storedTracks)
                    {
                        if (track?.Name == null) continue;
                        if (!string.IsNullOrWhiteSpace(track.Name))
                            tracks.Add(track.Name.Trim());
                    }
                }
                catch
                {
                }
            }

            if (tracks.Count == 0)
            {
                tracks.Add("Nürburgring");
                tracks.Add("Hockenheimring");
                tracks.Add("Sachsenring");
                tracks.Add("Lausitzring");
            }

            var ordered = tracks.OrderBy(x => x).ToList();

            Tracks.Clear();
            foreach (var trackName in ordered)
                Tracks.Add(trackName);

            if (string.IsNullOrWhiteSpace(DefaultTrack) || !Tracks.Contains(DefaultTrack))
                DefaultTrack = Tracks.FirstOrDefault() ?? "";

            OnPropertyChanged(nameof(Tracks));
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private static string ToStoredTheme(string option) => option switch
        {
            "Hell" => "Light",
            "Dunkel" => "Dark",
            _ => "System"
        };

        private static string ToThemeOption(string storedTheme) => storedTheme switch
        {
            "Light" => "Hell",
            "Dark" => "Dunkel",
            _ => "System"
        };
    }
}
