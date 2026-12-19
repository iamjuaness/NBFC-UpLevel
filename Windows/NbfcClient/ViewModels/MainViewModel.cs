using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using GalaSoft.MvvmLight.Messaging;
using NbfcClient.Messages;
using NbfcClient.NbfcService;
using NbfcClient.Services;
using NLog;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using SettingsService = StagWare.Settings.SettingsService<NbfcClient.AppSettings>;

namespace NbfcClient.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        #region Private Fields

        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        private readonly IFanControlClient client;
        private readonly TrayIconRenderer renderer;
        private BitmapSource trayIcon;

        private string version;
        private string selectedConfig;
        private bool isServiceReadOnly;
        private bool isServiceDisabled;
        private bool isServiceEnabled;
        private bool isServiceAvailable = true;
        private int temperature;
        private string temperatureSourceName;
        private ObservableCollection<FanControllerViewModel> fanControllers;

        private RelayCommand selectConfigCommand;
        RelayCommand settingsCommand;

        #endregion

        #region Constructors

        public MainViewModel(IFanControlClient client)
        {
            this.FanControllers = new ObservableCollection<FanControllerViewModel>();
            this.renderer = new TrayIconRenderer();
            this.renderer.Color = SettingsService.Settings.TrayIconForegroundColor;
            this.client = client;
            this.client.FanControlStatusChanged += Client_FanControlStatusChanged;
            Messenger.Default.Register<ReloadFanControlInfoMessage>(this, Refresh);
            Refresh(true);
        }

        #endregion

        #region Properties

        public string Version
        {
            get
            {
                if (this.version == null)
                {
                    this.version = GetInformationalVersionString();
                }

                return version;
            }
        }

        public string SelectedConfig
        {
            get { return this.selectedConfig; }
            private set { this.Set(ref this.selectedConfig, value); }
        }

        public bool IsServiceDisabled
        {
            get { return this.isServiceDisabled; }
            set
            {
                if (Set(ref this.isServiceDisabled, value) && value)
                {
                    IsServiceReadOnly = false;
                    IsServiceEnabled = false;
                    ChangeServiceModeAsync(() => client.Stop());
                }
            }
        }

        public bool IsServiceReadOnly
        {
            get { return this.isServiceReadOnly; }
            set
            {
                if (Set(ref this.isServiceReadOnly, value) && value)
                {
                    IsServiceDisabled = false;
                    IsServiceEnabled = false;
                    ChangeServiceModeAsync(() => client.Start(true));
                }
            }
        }

        public bool IsServiceEnabled
        {
            get { return this.isServiceEnabled; }
            set
            {
                if (Set(ref this.isServiceEnabled, value) && value)
                {
                    IsServiceDisabled = false;
                    IsServiceReadOnly = false;
                    ChangeServiceModeAsync(() => client.Start(false));
                }
            }
        }

        public bool IsServiceAvailable
        {
            get { return this.isServiceAvailable; }
            private set
            {
                if (Set(ref this.isServiceAvailable, value))
                {
                    RaisePropertyChanged(nameof(IsServiceUnavailable));
                }
            }
        }

        public bool IsServiceUnavailable => !this.isServiceAvailable;

        public int Temperature
        {
            get { return this.temperature; }
            private set { this.Set(ref this.temperature, value); }
        }

        public string TemperatureSourceName
        {
            get { return this.temperatureSourceName; }
            private set { this.Set(ref this.temperatureSourceName, value); }
        }

        public ObservableCollection<FanControllerViewModel> FanControllers
        {
            get { return this.fanControllers; }
            private set { this.Set(ref this.fanControllers, value); }
        }

        public BitmapSource TrayIcon
        {
            get { return this.trayIcon; }
            private set { this.Set(ref this.trayIcon, value); }
        }

        #endregion

        #region Commands       

        public RelayCommand SelectConfigCommand
        {
            get
            {
                if (this.selectConfigCommand == null)
                {
                    this.selectConfigCommand = new RelayCommand(SendOpenSelectConfigDialogMessage);
                }

                return this.selectConfigCommand;
            }
        }

        public RelayCommand SettingsCommand
        {
            get
            {
                if (this.settingsCommand == null)
                {
                    this.settingsCommand = new RelayCommand(SendOpenSettingsDialogMessage);
                }

                return this.settingsCommand;
            }
        }

        #endregion

        #region Private Methods

        private void Refresh(ReloadFanControlInfoMessage msg)
        {
            Refresh(msg.IgnoreCache);
        }

        private void Refresh(bool ignoreCache)
        {
            FanControlInfo info = ignoreCache
                ? client.GetFanControlInfo()
                : client.FanControlInfo;

            UpdateNotifyIcon(info.Temperature);
            UpdateProperties(info);
        }

        // Runs the service call off the UI thread, then shows the state the service reports.
        private async void ChangeServiceModeAsync(Action serviceCall)
        {
            try
            {
                FanControlInfo info = await Task.Run(() =>
                {
                    serviceCall();
                    return client.GetFanControlInfo();
                });

                UpdateNotifyIcon(info.Temperature);
                UpdateProperties(info);
            }
            catch (Exception e)
            {
                logger.Error(e, "Changing the service mode failed");
            }
        }

        private void UpdateNotifyIcon(int temperature)
        {
            this.renderer.Color = SettingsService.Settings.TrayIconForegroundColor;
            TrayIcon = this.renderer.RenderIcon(temperature.ToString());
        }

        private void UpdateProperties(FanControlInfo info)
        {
            IsServiceAvailable = client.IsServiceAvailable;
            Set(ref isServiceDisabled, !info.Enabled, nameof(IsServiceDisabled));
            Set(ref isServiceReadOnly, (info.Enabled && info.ReadOnly), nameof(IsServiceReadOnly));
            Set(ref isServiceEnabled, (info.Enabled && !info.ReadOnly), nameof(IsServiceEnabled));
            Set(ref temperature, info.Temperature, nameof(Temperature));
            Set(ref selectedConfig, info.SelectedConfig, nameof(SelectedConfig));
            Set(ref temperatureSourceName, info.TemperatureSourceDisplayName, nameof(TemperatureSourceName));

            if (info.FanStatus == null)
            {
                this.fanControllers.Clear();
            }
            else if (this.fanControllers.Count != info.FanStatus.Length)
            {
                this.fanControllers.Clear();

                for (int i = 0; i < info.FanStatus.Length; i++)
                {
                    fanControllers.Add(new FanControllerViewModel(client, i));
                }
            }
        }

        private static void SendOpenSelectConfigDialogMessage()
        {
            Messenger.Default.Send(new OpenSelectConfigDialogMessage());
        }

        private static void SendOpenSettingsDialogMessage()
        {
            Messenger.Default.Send(new OpenSettingsDialogMessage());
        }

        private static string GetInformationalVersionString()
        {
            var attribute = (AssemblyInformationalVersionAttribute)Assembly.GetExecutingAssembly()
                .GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false)
                .FirstOrDefault();

            if (attribute == null)
            {
                return string.Empty;
            }
            else
            {
                return attribute.InformationalVersion;
            }
        }

        #endregion        

        #region EventHandlers

        private void Client_FanControlStatusChanged(object sender, FanControlStatusChangedEventArgs e)
        {
            Refresh(false);
        }

        #endregion
    }
}
