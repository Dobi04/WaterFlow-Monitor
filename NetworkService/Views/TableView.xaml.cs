using GalaSoft.MvvmLight.Command;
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
    /// Interaction logic for TableView.xaml
    /// </summary>
    public partial class TableView : UserControl
    {        
        public TableView()
        {
            InitializeComponent();

            this.PreviewKeyDown += TableView_PreviewKeyDown;
        }
        private void TableView_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.A && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                e.Handled = true;
                TxtNewId.Focus();
                TxtNewId.SelectAll();
            }
        }

        #region PreaceEnter
        private void TxtNewId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                TxtNewName.Focus();
                TxtNewName.SelectAll();
            }
        }

        private void TxtNewName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                TxtNewType.Focus();
                TxtNewType.SelectAll();
            }
        }

        private void TxtNewType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                if (this.DataContext is TableViewModel viewModel)
                {
                    if (viewModel.AddCommand != null && viewModel.AddCommand.CanExecute(null))
                    {
                        viewModel.AddCommand.Execute(null);
                    }
                }
            }
        }
        #endregion

    }

}
