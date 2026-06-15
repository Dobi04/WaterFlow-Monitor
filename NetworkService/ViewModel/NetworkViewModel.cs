using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using NetworkService.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NetworkService.ViewModel
{
    public class CanvasItem : ViewModelBase
    {
        public WaterMeter WaterMeter { get; set; }

        private double _x;
        public double X
        {
            get => _x;
            set { _x = value; RaisePropertyChanged(); }
        }

        private double _y;
        public double Y
        {
            get => _y;
            set { _y = value; RaisePropertyChanged(); }
        }

        public double CenterX => X + 75;
        public double CenterY => Y + 50;
    }

    public class Connection : ViewModelBase
    {
        private CanvasItem _from;
        private CanvasItem _to;

        public CanvasItem From
        {
            get => _from;
            set { _from = value; RaisePropertyChanged(); RaisePropertyChanged(nameof(X1)); RaisePropertyChanged(nameof(Y1)); }
        }

        public CanvasItem To
        {
            get => _to;
            set { _to = value; RaisePropertyChanged(); RaisePropertyChanged(nameof(X2)); RaisePropertyChanged(nameof(Y2)); }
        }

        public double X1 => From?.CenterX ?? 0;
        public double Y1 => From?.CenterY ?? 0;
        public double X2 => To?.CenterX ?? 0;
        public double Y2 => To?.CenterY ?? 0;
    }

    public enum NetworkMode
    {
        Move,
        Connect,
        DeleteConnection
    }

    public class NetworkViewModel : ViewModelBase
    {
        private List<WaterMeter> _allMeters = new List<WaterMeter>();

        public ObservableCollection<object> TreeViewItems { get; set; }
        public ObservableCollection<CanvasItem> CanvasItems { get; set; }
        public ObservableCollection<Connection> Connections { get; set; }

        private NetworkMode _currentMode = NetworkMode.Move;
        public NetworkMode CurrentMode
        {
            get => _currentMode;
            set
            {
                _currentMode = value;
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(IsConnectMode));
                RaisePropertyChanged(nameof(IsDeleteMode));
            }
        }

        public bool IsConnectMode => CurrentMode == NetworkMode.Connect;
        public bool IsDeleteMode => CurrentMode == NetworkMode.DeleteConnection;

        public RelayCommand ConnectModeCommand { get; set; }
        public RelayCommand DeleteConnectionModeCommand { get; set; }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; RaisePropertyChanged(); RefreshTree(); }
        }

        public NetworkViewModel()
        {
            TreeViewItems = new ObservableCollection<object>();
            Connections = new ObservableCollection<Connection>();

            if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVM)
            {
                _allMeters = mainVM.AllWaterMeters.ToList();
                CanvasItems = mainVM.CanvasItems;

                mainVM.AllWaterMeters.CollectionChanged += (s, e) =>
                {
                    _allMeters = mainVM.AllWaterMeters.ToList();
                    RefreshTree();
                };
            }
            else
            {
                CanvasItems = new ObservableCollection<CanvasItem>();
            }

            ConnectModeCommand = new RelayCommand(() =>
            {
                CurrentMode = CurrentMode == NetworkMode.Connect
                    ? NetworkMode.Move
                    : NetworkMode.Connect;
            });

            DeleteConnectionModeCommand = new RelayCommand(() =>
            {
                CurrentMode = CurrentMode == NetworkMode.DeleteConnection
                    ? NetworkMode.Move
                    : NetworkMode.DeleteConnection;
            });

            RefreshTree();
        }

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
                    tvi.Items.Add(meter);

                TreeViewItems.Add(tvi);
            }
        }

        public void AddCanvasItem(WaterMeter meter, double x, double y)
        {
            if (CanvasItems.Any(c => c.WaterMeter.Id == meter.Id)) return;

            CanvasItems.Add(new CanvasItem
            {
                WaterMeter = meter,
                X = x,
                Y = y
            });
        }

        public void RemoveCanvasItem(CanvasItem item)
        {
            var toRemove = Connections.Where(c => c.From == item || c.To == item).ToList();
            foreach (var c in toRemove)
                Connections.Remove(c);

            CanvasItems.Remove(item);
        }

        public bool TryAddConnection(CanvasItem from, CanvasItem to)
        {
            if (from == null || to == null || from == to) return false;

            bool exists = Connections.Any(c =>
                (c.From == from && c.To == to) ||
                (c.From == to && c.To == from));

            if (exists) return false;

            Connections.Add(new Connection { From = from, To = to });
            return true;
        }

        public void RemoveConnection(Connection connection)
        {
            Connections.Remove(connection);
        }
    }
}