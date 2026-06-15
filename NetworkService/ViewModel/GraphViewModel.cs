using GalaSoft.MvvmLight;
using NetworkService.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NetworkService.ViewModel
{
    public class GraphViewModel : ViewModelBase
    {
        #region Collections
        private List<WaterMeter> _allMeters = new List<WaterMeter>();
        public ObservableCollection<MeasurementPoint> LastFiveMeasurements { get; set; }
        public ObservableCollection<object> TreeViewItems { get; set; }
        #endregion

        #region Properties
        private string _selectedDeviceHeader;
        public string SelectedDeviceHeader
        {
            get => _selectedDeviceHeader;
            set { _selectedDeviceHeader = value; RaisePropertyChanged(); }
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

            if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVM)
            {
                _allMeters = mainVM.AllWaterMeters.ToList();

                mainVM.AllWaterMeters.CollectionChanged += (s, e) =>
                {
                    _allMeters = mainVM.AllWaterMeters.ToList();
                    RefreshTree();
                };
            }

            RefreshTree();
        }
        #endregion

        #region TreeView Logic
        private void RefreshTree()
        {
            TreeViewItems.Clear();

            var filtered = _allMeters
                .Where(m => string.IsNullOrEmpty(SearchText) ||
                            m.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            m.Id.ToString().Contains(SearchText))
                .GroupBy(m => m.Type);

            foreach (var group in filtered)
            {
                var tvi = new TreeViewItem
                {
                    Header = group.Key,
                    IsExpanded = true
                };

                foreach (var meter in group)
                {
                    tvi.Items.Add(meter);
                }

                TreeViewItems.Add(tvi);
            }
        }
        #endregion

        #region Graph Logic
        public void UpdateGraph(WaterMeter selectedMeter)
        {
            if (selectedMeter == null) return;

            SelectedDeviceHeader = $"ID {selectedMeter.Id} | {selectedMeter.Name} | {selectedMeter.Type}";
            LastFiveMeasurements.Clear();

            var lastFiveRaw = selectedMeter.Measurements
                                           .Skip(Math.Max(0, selectedMeter.Measurements.Count - 5))
                                           .ToList();

            foreach (var measurement in lastFiveRaw)
            {
                bool critical = measurement.Value < 670 || measurement.Value > 735;

                LastFiveMeasurements.Add(new MeasurementPoint
                {
                    Timestamp = measurement.Time.ToString("HH:mm:ss"),
                    Value = measurement.Value,
                    IsCritical = critical
                });
            }
        }
        #endregion
    }
}