using NetworkService.Model;
using NetworkService.UndoableActions;
using NetworkService.ViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NetworkService.Views
{
    public partial class NetworkView : UserControl
    {
        private bool _isDraggingCard = false;
        private CanvasItem _draggingItem = null;
        private Point _cardDragOffset;

        private double _dragStartX;
        private double _dragStartY;

        private CanvasItem _connectFrom = null;

        public NetworkView()
        {
            InitializeComponent();
            this.DataContext = new NetworkViewModel();
        }

        private NetworkViewModel VM => DataContext as NetworkViewModel;


        private void TreeViewItem_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                var tb = sender as TextBlock;
                if (tb?.DataContext is WaterMeter meter)
                    DragDrop.DoDragDrop(tb, meter, DragDropEffects.Copy);
            }
        }

        private void Canvas_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(typeof(WaterMeter))
                ? DragDropEffects.Copy
                : DragDropEffects.None;
            e.Handled = true;
        }

        private void Canvas_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(WaterMeter)))
            {
                var meter = e.Data.GetData(typeof(WaterMeter)) as WaterMeter;
                var pos = e.GetPosition(DropCanvas);
                VM?.AddCanvasItem(meter, pos.X - 75, pos.Y - 50);
            }
        }

        private void Card_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (VM == null) return;

            var border = sender as Border;
            var item = border?.Tag as CanvasItem;
            if (item == null) return;

            if (VM.IsConnectMode)
            {
                _connectFrom = item;
                TempLine.X1 = item.CenterX;
                TempLine.Y1 = item.CenterY;
                TempLine.X2 = item.CenterX;
                TempLine.Y2 = item.CenterY;
                TempLine.Visibility = Visibility.Visible;
                border.CaptureMouse();
                e.Handled = true;
            }
            else if (!VM.IsDeleteMode)
            {
                _isDraggingCard = true;
                _draggingItem = item;
                _dragStartX = item.X;
                _dragStartY = item.Y;
                _cardDragOffset = e.GetPosition(border);
                border.CaptureMouse();
                e.Handled = true;
            }
        }

        private void Card_MouseMove(object sender, MouseEventArgs e)
        {
            if (VM == null) return;

            if (VM.IsConnectMode && _connectFrom != null)
            {
                var pos = e.GetPosition(DropCanvas);
                TempLine.X2 = pos.X;
                TempLine.Y2 = pos.Y;
            }
            else if (_isDraggingCard && _draggingItem != null && e.LeftButton == MouseButtonState.Pressed)
            {
                var pos = e.GetPosition(DropCanvas);
                _draggingItem.X = pos.X - _cardDragOffset.X;
                _draggingItem.Y = pos.Y - _cardDragOffset.Y;

                NotifyConnectionsChanged();
            }
        }

        private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (VM == null) return;

            var border = sender as Border;
            var item = border?.Tag as CanvasItem;

            if (VM.IsConnectMode && _connectFrom != null)
            {
                var pos = e.GetPosition(DropCanvas);
                CanvasItem targetItem = FindCanvasItemAtPoint(pos);

                if (targetItem != null && targetItem != _connectFrom)
                {
                    VM.TryAddConnection(_connectFrom, targetItem);
                }

                TempLine.Visibility = Visibility.Collapsed;
                _connectFrom = null;
                border?.ReleaseMouseCapture();
                e.Handled = true;
            }
            else if (_isDraggingCard && _draggingItem != null)
            {
                if (_draggingItem.X != _dragStartX || _draggingItem.Y != _dragStartY)
                {
                    UndoService.Instance.Register(new MoveCanvasItemAction(_draggingItem, _dragStartX, _dragStartY));
                }
                _isDraggingCard = false;
                _draggingItem = null;
                border?.ReleaseMouseCapture();
            }
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (VM?.IsConnectMode == true && _connectFrom != null)
            {
                var pos = e.GetPosition(DropCanvas);
                TempLine.X2 = pos.X;
                TempLine.Y2 = pos.Y;
            }
        }

        private void Canvas_MouseLeftButtonUp(object sender, MouseEventArgs e)
        {
            if (VM?.IsConnectMode == true && _connectFrom != null)
            {
                TempLine.Visibility = Visibility.Collapsed;
                _connectFrom = null;
            }
        }

        private CanvasItem FindCanvasItemAtPoint(Point point)
        {
            HitTestResult result = VisualTreeHelper.HitTest(DropCanvas, point);
            if (result == null) return null;

            DependencyObject obj = result.VisualHit;

            while (obj != null)
            {
                if (obj is Border border && border.Tag is CanvasItem item)
                {
                    return item;
                }
                obj = VisualTreeHelper.GetParent(obj);
            }

            return null;
        }

        private void Connection_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (VM?.IsDeleteMode == true)
            {
                var line = sender as Line;
                var connection = line?.Tag as Connection;
                if (connection != null)
                {
                    VM.RemoveConnection(connection);
                    e.Handled = true;
                }
            }
        }

        private void RemoveCard_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem && menuItem.Tag is CanvasItem item)
            {
                VM?.RemoveCanvasItem(item);
            }
        }

        private void NotifyConnectionsChanged()
        {
            if (VM?.Connections == null) return;

            foreach (var conn in VM.Connections)
            {
                conn.RaisePropertyChanged(nameof(Connection.X1));
                conn.RaisePropertyChanged(nameof(Connection.Y1));
                conn.RaisePropertyChanged(nameof(Connection.X2));
                conn.RaisePropertyChanged(nameof(Connection.Y2));
            }
        }
    }
}