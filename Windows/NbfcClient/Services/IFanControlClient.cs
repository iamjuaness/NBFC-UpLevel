using NbfcClient.NbfcService;
using System;

namespace NbfcClient.Services
{
    public interface IFanControlClient : IFanControlService
    {
        event EventHandler<FanControlStatusChangedEventArgs> FanControlStatusChanged;
        FanControlInfo FanControlInfo { get; }

        /// <summary>False if the last call to the service failed.</summary>
        bool IsServiceAvailable { get; }
    }
}
