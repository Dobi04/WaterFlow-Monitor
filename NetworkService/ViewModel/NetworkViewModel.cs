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
    #region Enums
    public enum NetworkMode
    {
        Move,
        Connect,
        DeleteConnection
    }
    #endregion

    public class NetworkViewModel : ViewModelBase
    {
        #region Collections
        private List<WaterMeter> _allMeters = new List<WaterMeter>();

        public ObservableCollection<object> TreeViewItems { get; set; }
        public ObservableCollection<CanvasItem> CanvasItems { get; set; }
        public ObservableCollection<Connection> Connections { get; set; }
        #endregion

        #region Modes
        //What am I doing curently (earlyer Enum as options)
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
        #endregion

        #region Commands
        public RelayCommand ConnectModeCommand { get; set; }
        public RelayCommand DeleteConnectionModeCommand { get; set; }
        #endregion

        #region SearchText for TreeView
        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; RaisePropertyChanged(); RefreshTree(); }
        }
        #endregion

        #region Constructor
        public NetworkViewModel()
        {
            TreeViewItems = new ObservableCollection<object>();     //By default empty (if addind Database this will change)

            if (Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVM)      //When opening a window if exists getting thise items (saving while navigating)
            {
                _allMeters = mainVM.AllWaterMeters.ToList();            //Showing AllWatermeters (fore treeView and for cards)
                CanvasItems = mainVM.CanvasItems;                       //Showing Positions of the cards
                Connections = mainVM.Connections;                       //Showing Connections

                mainVM.AllWaterMeters.CollectionChanged += (s, e) =>    //Following changes
                {
                    _allMeters = mainVM.AllWaterMeters.ToList();
                    RefreshTree();
                };

                CanvasItems.CollectionChanged += (s, e) => RefreshTree();       //Updating treeView after drag and drop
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
        #endregion

        #region "Functions"
        private void RefreshTree()
        {
            TreeViewItems.Clear();

            var canvasIds = CanvasItems.Select(c => c.WaterMeter.Id).ToHashSet();

            var filtered = _allMeters
                .Where(m => !canvasIds.Contains(m.Id))              //Only Watermeters that are not on Canvas
                .Where(m => string.IsNullOrEmpty(SearchText) ||     //Only Whatermeters that are searched
                            m.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            m.Id.ToString().Contains(SearchText))
                .GroupBy(m => m.Type?.Name ?? "Unknown");

            //Making TreeView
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
            if (CanvasItems.Any(c => c.WaterMeter.Id == meter.Id)) return;          //This wnt happen anymore since you remoze Watermeters from TreeView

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
            var toRemove = Connections.Where(c => c.From == item || c.To == item).ToList();         //For removing connections when removing a card
            foreach (var c in toRemove)
                Connections.Remove(c);

            CanvasItems.Remove(item);
        }

        public bool TryAddConnection(CanvasItem from, CanvasItem to)
        {
            if (from == null || to == null || from == to) return false;         //Bad connections wont drow

            bool exists = Connections.Any(c =>                                  //Wont make multiple connecitons betweend 2 same cards
                (c.From == from && c.To == to) ||
                (c.From == to && c.To == from));

            if (exists) return false;

            var connection = new Connection { From = from, To = to };
            Connections.Add(connection);
            UndoService.Instance.Register(new AddConnectionAction(Connections, connection));
            //Could do a Notification here but it would be anoying (I alrady find those Notifications Anoying)

            return true;
        }

        public void RemoveConnection(Connection connection)
        {
            UndoService.Instance.Register(new DeleteConnectionAction(Connections, connection));
            Connections.Remove(connection);
        }
        #endregion
    }
}