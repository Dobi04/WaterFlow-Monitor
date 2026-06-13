using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using NetworkService.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace NetworkService.ViewModel
{
    public class TableViewModel : ViewModelBase
    {
        //Collections
        public ObservableCollection<WaterMeter> AllWaterMeters { get; set; }
        public ICollectionView FiltratedWaterMeters { get; set; }
        public ObservableCollection<string> WaterMeterTypes { get; set; }
        public ObservableCollection<string> WaterMeterFilterTypes { get; set; }

        //Selected row in table
        private WaterMeter _selectedWaterMeter;
        public WaterMeter SelectedWaterMeter 
        { 
            get => _selectedWaterMeter; set { _selectedWaterMeter = value;  RaisePropertyChanged(); } 
        }

        //Form
        private int _newWaterMeterId;
        private string _newWaterMeterName;
        private string _newWaterMeterType;

        public int NewWaterMeterId 
        { 
            get => _newWaterMeterId; set { _newWaterMeterId = value; RaisePropertyChanged(); }
        }
        public string NewWaterMeterName 
        { 
            get => _newWaterMeterName; set { _newWaterMeterName = value; RaisePropertyChanged(); }
        }
        public string NewWaterMeterType 
        { 
            get => _newWaterMeterType; set { _newWaterMeterType = value; RaisePropertyChanged(); }
        }

        //Messages
        private string _idError;
        private string _nameError;

        public string IdError 
        { 
            get => _idError; set { _idError = value; RaisePropertyChanged(); } 
        }
        public string NameError 
        { 
            get => _nameError; set { _nameError = value; RaisePropertyChanged(); } 
        }

        //Filter
        private string _filterType = "All";
        private bool _filterL;              //Lower
        private bool _filterH;              //Higher
        private bool _filterE;              //Equals
        private string _filterValue = string.Empty;

        public string FilterType 
        { 
            get => _filterType; set { _filterType = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }
        public bool FilterL 
        { 
            get => _filterL; set { _filterL = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }
        public bool FilterH 
        { 
            get => _filterH; set { _filterH = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }
        public bool FilterE 
        { 
            get => _filterE; set { _filterE = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }
        public string FilterValue 
        { 
            get => _filterValue; set { _filterValue = value; ExicuteFiltrering(); RaisePropertyChanged(); }
        }

        //Button Commands
        public RelayCommand AddCommand { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public RelayCommand RemoveFilterCommand { get; set; }

        public TableViewModel()
        {
            WaterMeterTypes = new ObservableCollection<string> { "Zapreminski", "Turbinski", "Elektricni" };
            WaterMeterFilterTypes = new ObservableCollection<string> { "All", "Zapreminski", "Turbinski", "Elektricni" };
            NewWaterMeterType = WaterMeterTypes.FirstOrDefault();

            AllWaterMeters = new ObservableCollection<WaterMeter>
            {
                new WaterMeter { Id = 1, Name = "Main Waterflow", Flow = 720, Status = "OK"},
                new WaterMeter { Id = 2, Name = "Main Watertank", Flow = 800, Status = "CRITICAL"}
            };

            FiltratedWaterMeters = CollectionViewSource.GetDefaultView(AllWaterMeters);
            FiltratedWaterMeters.Filter = FilterLogic;

            AddCommand = new RelayCommand(AddWaterMeter);
            DeleteCommand = new RelayCommand(DeleteWaterMeter);
            RemoveFilterCommand = new RelayCommand(RemoveFilter);
        }

        //"Functions"
        private void ExicuteFiltrering()
        {
            FiltratedWaterMeters.Refresh();
        }

        private bool FilterLogic(object item)
        {
            if (!(item is WaterMeter watermeter)) return false;

            if (FilterType != "All" && watermeter.Type != FilterType) return false;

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
            {
                IdError = "* ID mora biti jedinstven!";
            }
            else if (NewWaterMeterId <= 0)
            {
                IdError = "* ID mora biti veći od 0!";
            }
            else
            {
                IdError = string.Empty; // Nema greške
            }
        }

        private void ValidateName()
        {
            if (string.IsNullOrWhiteSpace(NewWaterMeterName))
            {
                NameError = "* Naziv ne sme biti prazan!";
            }
            else
            {
                NameError = string.Empty; // Nema greške
            }
        }

        private void AddWaterMeter()
        {
            ValidateId();
            ValidateName();

            if (!string.IsNullOrEmpty(IdError) || !string.IsNullOrEmpty(NameError))
            {
                return;
            }
            
            AllWaterMeters.Add(new WaterMeter
                {Id = NewWaterMeterId, Name = NewWaterMeterName, Type = NewWaterMeterType, Flow = 0, Status = "OK"});

            bool TypeExists = WaterMeterFilterTypes.Any(t => t.Equals(NewWaterMeterType, System.StringComparison.OrdinalIgnoreCase));

            if (!TypeExists)
            {
                // Pošto korisnik može da ukuca npr. "turbinski" malim slovima, 
                // ovde dodajemo tačno onako kako je ukucao u filter listu
                WaterMeterFilterTypes.Add(NewWaterMeterType);
            }

            //Reset Form
            NewWaterMeterId = 0;
            NewWaterMeterName = string.Empty;
            IdError = string.Empty;
            NameError = string.Empty;
        }

        private void DeleteWaterMeter()
        {
            if (SelectedWaterMeter != null)
            {
                AllWaterMeters.Remove(SelectedWaterMeter);
            }
        }

        private void RemoveFilter()
        {
            FilterType = "All";
            FilterL = false;
            FilterH = false;
            FilterE = false;
            FilterValue = string.Empty;
        }
    }
}
