using NetworkService.Model;
using NetworkService.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NetworkService.Views
{
    /// <summary>
    /// Interaction logic for TreeViewControl.xaml
    /// </summary>
    public partial class TreeViewControl : UserControl
    {
        public TreeViewControl()
        {
            InitializeComponent();
        }

        private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is WaterMeter selectedMeter)
            {
                DependencyObject parent = VisualTreeHelper.GetParent(this);
                while (parent != null && !(parent is GraphView))
                {
                    parent = VisualTreeHelper.GetParent(parent);
                }

                if (parent is GraphView graphView && graphView.DataContext is GraphViewModel graphVM)
                {
                    graphVM.UpdateGraph(selectedMeter);
                }
            }
        }
        }
}
