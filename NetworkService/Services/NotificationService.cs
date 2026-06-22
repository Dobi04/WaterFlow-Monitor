using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ToastNotifications;
using ToastNotifications.Lifetime;
using ToastNotifications.Messages;
using ToastNotifications.Position;

namespace NetworkService.Services
{
    public class NotificationService
    {
        private static NotificationService _instance;
        public static NotificationService Instance => _instance ?? (_instance = new NotificationService());

        private Notifier _notifier;

        //Singleton Toas Notifications Shablon
        private NotificationService()
        {
            _notifier = new Notifier(cfg =>
            {
                //Where is a Nitification on the window
                cfg.PositionProvider = new WindowPositionProvider(
                    parentWindow: Application.Current.MainWindow,
                    corner: Corner.BottomRight,
                    offsetX: 10,
                    offsetY: 10);
                //How log would it be there and how many
                cfg.LifetimeSupervisor = new TimeAndCountBasedLifetimeSupervisor(
                    notificationLifetime: System.TimeSpan.FromSeconds(3),
                    maximumNotificationCount: MaximumNotificationCount.FromCount(3));

                cfg.Dispatcher = Application.Current.Dispatcher;
            });
        }

        public void Success(string message) =>
            _notifier.ShowSuccess(message);

        public void Error(string message) =>
            _notifier.ShowError(message);

        public void Warning(string message) =>
            _notifier.ShowWarning(message);

        public void Info(string message) =>
            _notifier.ShowInformation(message);
    }
}
