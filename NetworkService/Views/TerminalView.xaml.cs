using NetworkService.ViewModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace NetworkService.Views
{
    public partial class TerminalView : UserControl
    {
        public TerminalView()
        {
            InitializeComponent();
            this.DataContext = new TerminalViewModel();

            // Scrole downt after adding new line
            (this.DataContext as TerminalViewModel).Lines.CollectionChanged += (s, e) =>
            {
                OutputScroll.ScrollToBottom();
            };

            this.Loaded += (s, e) => InputBox.Focus();
        }

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            var vm = DataContext as TerminalViewModel;
            if (vm == null) return;

            if (e.Key == Key.Enter)
            {
                vm.ExecuteCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == Key.Up)
            {
                vm.HistoryUpCommand.Execute(null);
                InputBox.CaretIndex = InputBox.Text.Length;
                e.Handled = true;
            }
            else if (e.Key == Key.Down)
            {
                vm.HistoryDownCommand.Execute(null);
                InputBox.CaretIndex = InputBox.Text.Length;
                e.Handled = true;
            }

        }
    }
}