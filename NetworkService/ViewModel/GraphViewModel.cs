using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using NetworkService.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NetworkService.ViewModel
{
    public class GraphViewModel : ViewModelBase
    {
        #region Collections
        public ObservableCollection<WaterMeter> AllWaterMeters { get; set; }
        public ObservableCollection<MeasurementPoint> LastFiveMeasurements { get; set; }
        public ObservableCollection<object> TreeViewItems { get; set; }
        #endregion

        #region Properties
        private string _selectedDeviceHeader;           //For display a selected Watermeter
        public string SelectedDeviceHeader
        {
            get => _selectedDeviceHeader;
            set { _selectedDeviceHeader = value; RaisePropertyChanged(); }
        }

        private WaterMeter _selectedWaterMeter;
        public WaterMeter SelectedWaterMeter
        {
            get => _selectedWaterMeter;
            set
            {
                _selectedWaterMeter = value;
                RaisePropertyChanged();
                UpdateGraph(_selectedWaterMeter);
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; RaisePropertyChanged(); RefreshTree(); }
        }
        #endregion

        #region Constructor
        public GraphViewModel()
        {
            LastFiveMeasurements = new ObservableCollection<MeasurementPoint>();
            TreeViewItems = new ObservableCollection<object>();

            if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVM)          //if Data exists
            {
                AllWaterMeters = mainVM.AllWaterMeters;

                // Update a Graph when a new Flow Value comes
                foreach (var meter in AllWaterMeters)
                    SubscribeToMeter(meter);

                AllWaterMeters.CollectionChanged += (s, e) =>
                {
                    if (e.NewItems != null)
                        foreach (WaterMeter meter in e.NewItems)
                            SubscribeToMeter(meter);

                    RefreshTree();
                };
            }
            else
            {
                AllWaterMeters = new ObservableCollection<WaterMeter>();
            }

            RefreshTree();
        }

        private void SubscribeToMeter(WaterMeter meter)
        {
            meter.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(WaterMeter.Flow) && s == SelectedWaterMeter)
                {
                    UpdateGraph(SelectedWaterMeter);
                }
            };
        }
        #endregion

        #region TreeView Logic
        private void RefreshTree()
        {
            TreeViewItems.Clear();

            var filtered = AllWaterMeters
                .Where(m => string.IsNullOrEmpty(SearchText) ||         //Only WaterMeters tat you search
                            m.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||      //This is something like Contains Only it ignors Upper/Lowwer case
                            m.Id.ToString().Contains(SearchText))
                .GroupBy(m => m.Type?.Name ?? "Unknown");

            //Creating a tree
            foreach (var group in filtered)
            {
                var tvi = new TreeViewItem
                {
                    Header = group.Key,
                    IsExpanded = true
                };
                foreach (var meter in group)
                    tvi.Items.Add(meter);

                TreeViewItems.Add(tvi);
            }
        }
        #endregion

        #region Graph Logic
        public void UpdateGraph(WaterMeter meter)
        {
            if (meter == null) return;

            SelectedDeviceHeader = $"ID {meter.Id} | {meter.Name} | {meter.Type?.Name}";
            LastFiveMeasurements.Clear();

            var lastFive = meter.Measurements       //New last 5 Mesurments
                               .Skip(Math.Max(0, meter.Measurements.Count - 5))
                               .ToList();

            foreach (var m in lastFive)
            {
                //Data for creating a graph
                LastFiveMeasurements.Add(new MeasurementPoint
                {
                    Timestamp = m.Time.ToString("HH:mm:ss"),
                    Value = m.Value,
                    IsCritical = m.Value < 670 || m.Value > 735
                });
            }
        }
        #endregion
    }
}