using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Messaging;
using NbfcClient.Messages;
using NbfcClient.NbfcService;
using NbfcClient.Services;
using System;
using System.Threading.Tasks;

namespace NbfcClient.ViewModels
{
    public class FanControllerViewModel : ViewModelBase
    {
        #region Private Fields

        private float currentFanSpeed;
        private float targetFanSpeed;
        private float currentFanSpeedLevel;
        private int fanSpeedSteps;
        private bool isAutoFanControlEnabled;
        private string fanDisplayName;
        private bool isCriticalModeEnabled;

        private IFanControlClient client;
        private int fanIndex;

        private readonly object sendLock = new object();
        private float? pendingSpeed;
        private bool sending;

        #endregion

        #region Constructors

        public FanControllerViewModel(IFanControlClient client, int fanIndex)
        {
            this.fanIndex = fanIndex;
            this.client = client;
            this.client.FanControlStatusChanged += Client_FanControlStatusChanged;
            Messenger.Default.Register<ReloadFanControlInfoMessage>(this, Refresh);

            Refresh(true);
        }        

        #endregion

        #region Properties        

        public float CurrentFanSpeedLevel
        {
            get { return this.currentFanSpeedLevel; }
            set
            {
                if (Set(ref this.currentFanSpeedLevel, value))
                {
                    QueueTargetFanSpeed(GetFanSpeedPercentage(value));
                }
            }
        }

        public int FanIndex
        {
            get { return this.fanIndex; }
            private set { this.Set(ref this.fanIndex, value); }
        }

        public string FanDisplayName
        {
            get { return this.fanDisplayName; }
            private set { this.Set(ref this.fanDisplayName, value); }
        }

        public float TargetFanSpeed
        {
            get { return this.targetFanSpeed; }
            private set { this.Set(ref this.targetFanSpeed, value); }
        }

        public float CurrentFanSpeed
        {
            get { return this.currentFanSpeed; }
            private set { this.Set(ref this.currentFanSpeed, value); }
        }

        public bool IsAutoFanControlEnabled
        {
            get { return this.isAutoFanControlEnabled; }
            private set { this.Set(ref this.isAutoFanControlEnabled, value); }
        }

        public bool IsCriticalModeEnabled
        {
            get { return this.isCriticalModeEnabled; }
            private set { this.Set(ref this.isCriticalModeEnabled, value); }
        }

        public int FanSpeedSteps
        {
            get { return this.fanSpeedSteps; }
            private set { this.Set(ref this.fanSpeedSteps, value); }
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

            UpdateProperties(info);
        }

        private void UpdateProperties(FanControlInfo info)
        {
            FanStatus status = null;

            if ((info.FanStatus == null) || (info.FanStatus.Length <= fanIndex))
            {
                status = new FanStatus();
            }
            else
            {
                status = info.FanStatus[fanIndex];
            }

            Set(ref currentFanSpeed, status.CurrentFanSpeed, nameof(CurrentFanSpeed));
            Set(ref targetFanSpeed, status.TargetFanSpeed, nameof(TargetFanSpeed));
            Set(ref fanDisplayName, status.FanDisplayName, nameof(FanDisplayName));
            Set(ref fanSpeedSteps, status.FanSpeedSteps, nameof(FanSpeedSteps));
            Set(ref isAutoFanControlEnabled, status.AutoControlEnabled, nameof(IsAutoFanControlEnabled));
            Set(ref isCriticalModeEnabled, status.CriticalModeEnabled, nameof(IsCriticalModeEnabled));

            // Do not move the slider back while a change of the user is still on its way to the service
            lock (sendLock)
            {
                if (sending)
                {
                    return;
                }
            }

            if (status.AutoControlEnabled)
            {
                // set the current speed level to (highest possible value) + 1 to indicate autmatic control
                Set(ref currentFanSpeedLevel, status.FanSpeedSteps + 1, nameof(CurrentFanSpeedLevel));
            }
            else
            {
                int level = (int)Math.Round((status.TargetFanSpeed / 100.0) * status.FanSpeedSteps);
                Set(ref currentFanSpeedLevel, level, nameof(CurrentFanSpeedLevel));
            }
        }

        // The slider fires many changes. Send them in order from one worker, and send only the latest
        // value if newer ones arrive while a call is running, so the UI thread never waits for the service.
        private void QueueTargetFanSpeed(float speed)
        {
            lock (sendLock)
            {
                pendingSpeed = speed;

                if (sending)
                {
                    return;
                }

                sending = true;
            }

            Task.Run(() =>
            {
                while (true)
                {
                    float next;

                    lock (sendLock)
                    {
                        if (pendingSpeed == null)
                        {
                            sending = false;
                            return;
                        }

                        next = pendingSpeed.Value;
                        pendingSpeed = null;
                    }

                    client.SetTargetFanSpeed(next, fanIndex);
                }
            });
        }

        private float GetFanSpeedPercentage(float sliderValue)
        {
            if (this.fanSpeedSteps == 0)
            {
                return 0;
            }
            else
            {
                return (sliderValue / this.fanSpeedSteps) * 100.0f;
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
