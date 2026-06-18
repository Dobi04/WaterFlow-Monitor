using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using NetworkService.Model;
using NetworkService.UndoableActions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NetworkService.ViewModel
{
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

            if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVM)
            {
                _allMeters = mainVM.AllWaterMeters.ToList();
                CanvasItems = mainVM.CanvasItems;
                Connections = mainVM.Connections;

                mainVM.AllWaterMeters.CollectionChanged += (s, e) =>
                {
                    _allMeters = mainVM.AllWaterMeters.ToList();
                    RefreshTree();
                };

                CanvasItems.CollectionChanged += (s, e) => RefreshTree();
            }
            else
            {
                CanvasItems = new ObservableCollection<CanvasItem>();
                Connections = new ObservableCollection<Connection>();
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

            var canvasIds = CanvasItems.Select(c => c.WaterMeter.Id).ToHashSet();

            var filtered = _allMeters
                .Where(m => !canvasIds.Contains(m.Id))  // samo oni koji NISU na canvasu
                .Where(m => string.IsNullOrEmpty(SearchText) ||
                            m.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            m.Id.ToString().Contains(SearchText))
                .GroupBy(m => m.Type?.Name ?? "Unknown");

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

            var item = new CanvasItem
            {
                WaterMeter = meter,
                X = x,
                Y = y
            };

            CanvasItems.Add(item);
            UndoService.Instance.Register(new AddCanvasItemAction(CanvasItems, item));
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

            var connection = new Connection { From = from, To = to };
            Connections.Add(connection);
            UndoService.Instance.Register(new AddConnectionAction(Connections, connection));

            return true;
        }

        public void RemoveConnection(Connection connection)
        {
            UndoService.Instance.Register(new DeleteConnectionAction(Connections, connection));
            Connections.Remove(connection);
        }
    }
}