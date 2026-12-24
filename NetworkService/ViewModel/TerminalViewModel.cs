using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using NetworkService.Model;
using NetworkService.Services;
using NetworkService.UndoableActions;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace NetworkService.ViewModel
{
    public class TerminalViewModel : ViewModelBase
    {
        #region Properties
        private string _input = string.Empty;
        public string Input
        {
            get => _input;
            set { _input = value; RaisePropertyChanged(); }
        }

        public ObservableCollection<TerminalLine> Lines { get; set; } = new ObservableCollection<TerminalLine>();
        #endregion

        #region Command History
        //This is for shortcut UpArrow to autofill previous command
        private readonly System.Collections.Generic.List<string> _history = new System.Collections.Generic.List<string>();
        private int _historyIndex = -1;
        #endregion

        #region Commands
        //For shortcuts and Command executions
        public RelayCommand ExecuteCommand { get; set; }
        public RelayCommand HistoryUpCommand { get; set; }
        public RelayCommand HistoryDownCommand { get; set; }
        #endregion

        #region Constructor
        public TerminalViewModel()
        {
            ExecuteCommand = new RelayCommand(Execute);
            HistoryUpCommand = new RelayCommand(HistoryUp);
            HistoryDownCommand = new RelayCommand(HistoryDown);


            Print("Terminal is ready. Available commands:");
            Print("  add <id> <name> <type>  — Adding new Water meter");
            Print("  delete <id>           — Delete Water meter by ID");
            Print("  show <id>             — Show Water meter by ID");
            Print("─────────────────────────────────────────────");
        }
        #endregion

        #region Command Execution
        private void Execute()
        {
            var raw = Input?.Trim();
            if (string.IsNullOrEmpty(raw)) return;

            // Show entered command
            Print($"> {raw}");

            // Save in history
            _history.Insert(0, raw);
            _historyIndex = -1;
            Input = string.Empty;

            // Get a command
            var parts = raw.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var cmd = parts[0].ToLower();

            switch (cmd)
            {
                case "add":
                    CmdAdd(parts);
                    break;
                case "delete":
                    CmdDelete(parts);
                    break;
                case "show":
                    CmdShow(parts);
                    break;
                default:
                    PrintError($"Unknown command: '{cmd}'. Available commands are: add, delete, show.");
                    break;
            }
        }
        #endregion

        #region Terminal Commands
        private void CmdAdd(string[] parts)
        {
            //Errors in syntax or semantics
            if (parts.Length < 4)
            {
                PrintError("Syntax: add <id> <name> <type>");
                return;
            }

            if (!int.TryParse(parts[1], out int id))
            {
                PrintError($"ID must be a number, not '{parts[1]}'.");
                return;
            }

            //Trying to get global data
            var mainVM = GetMainVM();
            if (mainVM == null) { PrintError("Error: can't access the data."); return; }

            //Error if WaterMeter already exists
            if (mainVM.AllWaterMeters.Any(w => w.Id == id))
            {
                PrintError($"Water meter ID={id} already exists.");
                return;
            }

            string name = parts[2];
            var type = WaterMeterType.All.FirstOrDefault(w =>
                w.Name.Equals(parts[3], StringComparison.OrdinalIgnoreCase));

            if (type == null)
            {
                PrintError($"Unknown type '{parts[3]}'. Available: Volumetric, Turbine, Electrical.");
                return;
            }

            var meter = new WaterMeter
            {
                Id = id,
                Name = name,
                Type = type,
                Flow = 0,
                Status = "OK"
            };

            Application.Current.Dispatcher.Invoke(() =>
            {
                mainVM.AllWaterMeters.Add(meter);
                UndoService.Instance.Register(new AddWatermeterAction(mainVM.AllWaterMeters, meter));
                NotificationService.Instance.Success($"Added: ID={meter.Id} | {meter.Name} | {meter.Type}");
            });

            Print($"✓ Successfully added new Water meter: ID={id}, Name={name}, Type={type}");
        }

        private void CmdDelete(string[] parts)
        {
            if (parts.Length < 2)
            {
                PrintError("Syntax: delete <id>");
                return;
            }

            if (!int.TryParse(parts[1], out int id))
            {
                PrintError($"ID must be a number, not '{parts[1]}'.");
                return;
            }

            //Trying to get global data
            var mainVM = GetMainVM();
            if (mainVM == null) { PrintError("Error: can't access the data."); return; }

            var meter = mainVM.AllWaterMeters.FirstOrDefault(w => w.Id == id);
            if (meter == null)
            {
                PrintError($"Water meter ID={id} doesn't exist.");
                return;
            }

            Application.Current.Dispatcher.Invoke(() =>
            {
                int index = mainVM.AllWaterMeters.IndexOf(meter);
                UndoService.Instance.Register(new DeleteWaterMeterAction(mainVM.AllWaterMeters, meter, index));
                NotificationService.Instance.Error($"Deleted: ID={meter.Id} | {meter.Name} | {meter.Type}");
                mainVM.AllWaterMeters.Remove(meter);
            });

            Print($"✓ Successfully deleted Water meter: ID={id}, Name={meter.Name}");
        }

        private void CmdShow(string[] parts)
        {
            if (parts.Length < 2)
            {
                PrintError("Syntax: show <id>");
                return;
            }

            if (!int.TryParse(parts[1], out int id))
            {
                PrintError($"ID must be a number, not '{parts[1]}'.");
                return;
            }

            //trying to get global data
            var mainVM = GetMainVM();
            if (mainVM == null) { PrintError("Error: can't access the data."); return; }

            var meter = mainVM.AllWaterMeters.FirstOrDefault(w => w.Id == id);
            if (meter == null)
            {
                PrintError($"Water meter ID={id} doesn't exist.");
                return;
            }

            Print($"┌─ Water meter ID={meter.Id}");
            Print($"│  Name:      {meter.Name}");
            Print($"│  Type:      {meter.Type}");
            Print($"│  Last Flow: {meter.Flow} L");
            Print($"└─ Status:    {meter.Status}");
        }
        #endregion

        #region History
        private void HistoryUp()
        {
            if (_history.Count == 0) return;
            _historyIndex = Math.Min(_historyIndex + 1, _history.Count - 1);
            Input = _history[_historyIndex];
        }

        private void HistoryDown()
        {
            if (_history.Count == 0) return;
            _historyIndex = Math.Max(_historyIndex - 1, -1);
            Input = _historyIndex == -1 ? string.Empty : _history[_historyIndex];
        }
        #endregion

        #region Terminal Output
        private void Print(string text)
        {
            Lines.Add(new TerminalLine { Text = text, IsError = false });
        }

        private void PrintError(string text)
        {
            Lines.Add(new TerminalLine { Text = $"✗ {text}", IsError = true });
        }
        #endregion

        #region Helpers
        private MainWindowViewModel GetMainVM()
        {
            return Application.Current.MainWindow?.DataContext as MainWindowViewModel;
        }
        #endregion
    }
}