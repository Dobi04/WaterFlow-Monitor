using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using NetworkService.Model;
using NetworkService.Services;
using NetworkService.UndoableActions;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace NetworkService.ViewModel
{
    public class TableViewModel : ViewModelBase
    {
        #region Collections
        public ObservableCollection<WaterMeter> AllWaterMeters { get; set; }
        public ICollectionView FiltratedWaterMeters { get; set; }
        public ObservableCollection<WaterMeterType> WaterMeterTypes { get; set; }
        public ObservableCollection<string> WaterMeterFilterTypes { get; set; }

        private WaterMeter _selectedWaterMeter;
        public WaterMeter SelectedWaterMeter
        {
            get => _selectedWaterMeter;
            set { _selectedWaterMeter = value; RaisePropertyChanged(); }
        }
        #endregion

        #region Form
        private int _newWaterMeterId;
        private string _newWaterMeterName;
        private WaterMeterType _newWaterMeterType;

        public int NewWaterMeterId
        {
            get => _newWaterMeterId;
            set { _newWaterMeterId = value; RaisePropertyChanged(); }
        }
        public string NewWaterMeterName
        {
            get => _newWaterMeterName;
            set { _newWaterMeterName = value; RaisePropertyChanged(); }
        }
        public WaterMeterType NewWaterMeterType
        {
            get => _newWaterMeterType;
            set { _newWaterMeterType = value; RaisePropertyChanged(); }
        }
        #endregion

        #region Error
        private string _idError;
        private string _nameError;

        public string IdError
        {
            get => _idError;
            set { _idError = value; RaisePropertyChanged(); }
        }
        public string NameError
        {
            get => _nameError;
            set { _nameError = value; RaisePropertyChanged(); }
        }
        #endregion

        #region Filter
        private string _filterType = "All";
        private bool _filterL;
        private bool _filterH;
        private bool _filterE;
        private string _filterValue = string.Empty;

        public string FilterType
        {
            get => _filterType;
            set { _filterType = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }
        public bool FilterL
        {
            get => _filterL;
            set { _filterL = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }
        public bool FilterH
        {
            get => _filterH;
            set { _filterH = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }
        public bool FilterE
        {
            get => _filterE;
            set { _filterE = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }
        public string FilterValue
        {
            get => _filterValue;
            set { _filterValue = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }
        #endregion

        #region Commands
        public RelayCommand AddCommand { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public RelayCommand RemoveFilterCommand { get; set; }
        #endregion

        #region Constructor
        public TableViewModel()
        {
            WaterMeterTypes = new ObservableCollection<WaterMeterType>(WaterMeterType.All);
            WaterMeterFilterTypes = new ObservableCollection<string> { "All", "Volumetric", "Turbine", "Electromagnetic" };
            NewWaterMeterType = WaterMeterTypes.First();

            if (Application.Current.MainWindow != null && Application.Current.MainWindow.DataContext is MainWindowViewModel mainVM)
            {
                AllWaterMeters = mainVM.AllWaterMeters;
            }
            else
            {
                AllWaterMeters = new ObservableCollection<WaterMeter>();
            }

            FiltratedWaterMeters = CollectionViewSource.GetDefaultView(AllWaterMeters);
            FiltratedWaterMeters.Filter = FilterLogic;

            AddCommand = new RelayCommand(AddWaterMeter);
            DeleteCommand = new RelayCommand(DeleteWaterMeter);
            RemoveFilterCommand = new RelayCommand(RemoveFilter);
        }
        #endregion

        #region "Functions"
        private void ExicuteFiltrering()
        {
            FiltratedWaterMeters.Refresh();
        }

        private bool FilterLogic(object item)
        {
            if (!(item is WaterMeter watermeter)) return false;

            if (FilterType != "All" && watermeter.Type?.Name != FilterType) return false;

            if (int.TryParse(FilterValue, out int EnteredIdValue))
            {
                if (FilterL && !(watermeter.Id < EnteredIdValue)) return false;
                if (FilterH && !(watermeter.Id > EnteredIdValue)) return false;
                if (FilterE && !(watermeter.Id == EnteredIdValue)) return false;
            }
            return true;
        }

        private void ValidateId()
        {
            if (AllWaterMeters.Any(v => v.Id == NewWaterMeterId))
                IdError = "* ID mora biti jedinstven!";
            else if (NewWaterMeterId <= 0)
                IdError = "* ID mora biti veći od 0!";
            else
                IdError = string.Empty;
        }

        private void ValidateName()
        {
            if (string.IsNullOrWhiteSpace(NewWaterMeterName))
                NameError = "* Naziv ne sme biti prazan!";
            else
                NameError = string.Empty;
        }

        private void AddWaterMeter()
        {
            ValidateId();
            ValidateName();

            if (!string.IsNullOrEmpty(IdError) || !string.IsNullOrEmpty(NameError))
            {
                NotificationService.Instance.Error($"Failed to add new Water meter");
                return;
            }

            var metre = new WaterMeter
            {
                Id = NewWaterMeterId,
                Name = NewWaterMeterName,
                Type = NewWaterMeterType,
                Flow = 0,
                Status = "OK"
            };

            AllWaterMeters.Add(metre);
            UndoService.Instance.Register(new AddWatermeterAction(AllWaterMeters, metre));
            NotificationService.Instance.Success($"Added: ID={metre.Id} | {metre.Name} | {metre.Type}");

            bool typeExists = WaterMeterFilterTypes.Any(t =>
                t.Equals(NewWaterMeterType.Name, StringComparison.OrdinalIgnoreCase));

            if (!typeExists)
                WaterMeterFilterTypes.Add(NewWaterMeterType.Name);

            // Reset forme
            NewWaterMeterId = 0;
            NewWaterMeterName = string.Empty;
            IdError = string.Empty;
            NameError = string.Empty;
        }

        private void DeleteWaterMeter()
        {
            if (SelectedWaterMeter == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{SelectedWaterMeter.Name}' (ID: {SelectedWaterMeter.Id})?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            int index = AllWaterMeters.IndexOf(SelectedWaterMeter);
            UndoService.Instance.Register(new DeleteWaterMeterAction(AllWaterMeters, SelectedWaterMeter, index));
            NotificationService.Instance.Error($"Deleted: ID={SelectedWaterMeter.Id} | {SelectedWaterMeter.Name} | {SelectedWaterMeter.Type}");
            AllWaterMeters.Remove(SelectedWaterMeter);
        }

        private void RemoveFilter()
        {
            FilterType = "All";
            FilterL = false;
            FilterH = false;
            FilterE = false;
            FilterValue = string.Empty;
        }
        #endregion
    }
}