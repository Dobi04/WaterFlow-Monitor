using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using NetworkService.Model;
using NetworkService.Views;
using System;
using System.IO;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows;

namespace NetworkService.ViewModel
{
    public class MainWindowViewModel : ViewModelBase
    {
        #region Fields

        private object _currentViewModel;       //For navigation
        public ObservableCollection<CanvasItem> CanvasItems { get; set; } = new ObservableCollection<CanvasItem>();
        public ObservableCollection<Connection> Connections { get; set; } = new ObservableCollection<Connection>();
        #endregion

        #region Properties
        //For navigation
        public object CurrentViewModel
        {
            get { return _currentViewModel; }
            set { _currentViewModel = value; RaisePropertyChanged(); }
        }

        //Global collection of all Watermeters that Exists
        public ObservableCollection<WaterMeter> AllWaterMeters { get; set; }

        #endregion

        #region Commands

        //This is for shortcut command and its exicution
        public RelayCommand OnNav_Table { get; set; }
        public RelayCommand OnNav_Network { get; set; }
        public RelayCommand OnNav_Graph { get; set; }
        public RelayCommand OnNav_Terminal { get; set; }
        public RelayCommand UndoCommand { get; set; }

        #endregion

        #region Constructor

        public MainWindowViewModel()
        {
            //Currently no Watermeters added in app (if i wanted to save instances in Database i vould put it in here)
            AllWaterMeters = new ObservableCollection<WaterMeter>();

            //This is for connection with Metring Simulator
            createListener();

            //Defaolt page while Running the app
            CurrentViewModel = new TableViewModel();

            //Navigation
            OnNav_Table = new RelayCommand(NavigationTableExicute);
            OnNav_Network = new RelayCommand(NavigateNetworkExicute);
            OnNav_Graph = new RelayCommand(NavigateGraphExicute);
            OnNav_Terminal = new RelayCommand(NavigateTerminalExicute);
            UndoCommand = new RelayCommand(() => UndoService.Instance.Undo());
        }

        #endregion

        #region Navigation Methods

        private void NavigationTableExicute()
        {
            CurrentViewModel = new TableViewModel();
        }

        private void NavigateNetworkExicute()
        {
            CurrentViewModel = new NetworkViewModel();
        }

        private void NavigateGraphExicute()
        {
            CurrentViewModel = new GraphViewModel();
        }

        private void NavigateTerminalExicute()
        {
            CurrentViewModel = new TerminalViewModel();
        }

        #endregion

        #region Log Method

        //Saving a Log into a file 
        private void LogMeasurement(int index, WaterMeter meter, double value)
        {
            string logPath = "measurements_log.txt";
            string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] | Entity index: {index} | ID: {meter.Id} | Name: {meter.Name} | Value: {value} L";
            File.AppendAllText(logPath, line + Environment.NewLine);
        }

        #endregion

        #region TCP Server (Listener) Logic
        private void createListener()
        {
            var tcp = new TcpListener(IPAddress.Any, 25675);
            tcp.Start();

            var listeningThread = new Thread(() =>
            {
                while (true)
                {
                    var tcpClient = tcp.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(param =>
                    {
                        NetworkStream stream = tcpClient.GetStream();
                        byte[] bytes = new byte[1024];
                        int i = stream.Read(bytes, 0, bytes.Length);
                        string incomming = System.Text.Encoding.ASCII.GetString(bytes, 0, i);

                        if (incomming.Equals("Need object count"))
                        {
                            int currentCount = 0;

                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                currentCount = AllWaterMeters.Count;
                            });

                            byte[] data = System.Text.Encoding.ASCII.GetBytes(currentCount.ToString());
                            stream.Write(data, 0, data.Length);
                        }
                        else
                        {
                            Console.WriteLine(incomming);

                            if (incomming.StartsWith("Entitet_"))
                            {
                                string[] parts = incomming.Split(':');
                                if (parts.Length == 2)
                                {
                                    string indexStr = parts[0].Replace("Entitet_", "");

                                    if (int.TryParse(indexStr, out int index) &&
                                        double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out double receivedFlow))
                                    {
                                        Application.Current.Dispatcher.Invoke(() =>
                                        {
                                            if (index >= 0 && index < AllWaterMeters.Count)
                                            {
                                                var meter = AllWaterMeters[index];
                                                meter.Flow = Math.Round(receivedFlow, 2);

                                                if (meter.Flow >= 670 && meter.Flow <= 735)
                                                    meter.Status = "OK";
                                                else
                                                    meter.Status = "CRITICAL";

                                                LogMeasurement(index, meter, meter.Flow);
                                            }
                                        });
                                    }
                                }
                            }
                        }

                        stream.Close();
                        tcpClient.Close();
                    }, null);
                }
            });

            listeningThread.IsBackground = true;
            listeningThread.Start();
        }

        #endregion
    }
}