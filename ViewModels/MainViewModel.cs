using CommunityToolkit.Mvvm.ComponentModel;
using NodeDash.Models;
using NodeDash.Services;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Threading;

namespace NodeDash.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly string _Rig_Path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Godot", "app_userdata", "NODE Protocol", "player_rig.json");
        private readonly string _Status_Path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Godot", "app_userdata", "NODE Protocol", "node_status.json");
        private long lastupdated = 0;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ScrollerHeight))]
        private double _windowHeight = 768;

        private StatusModel _status = new();
        private RigModel _rig = new();


        public double Btc_To_USD
        {
            get
            {
                if (Status != null)
                {
                    return Status.Btc_Total * Status.Btc_Price_Usd;
                }
                else
                {
                    return 0;
                }

            }
        }

        public string CurrentTime
        {
            get
            {
                var Time = DateTime.Now;
                string TimeString = Time.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
                return TimeString;
            }
        }

        public double BreakerUsage
        {
            get
            {
                if (Status != null && Rig != null && Rig.Location != null)
                {
                    double BreakerPercent;
                    if (Status.Rig_Power_W <= 0 || Rig.Location.Breaker_Max_Watts <= 0)
                    {
                        BreakerPercent = 0.0;
                    }else 
                    {
                        BreakerPercent = Status.Rig_Power_W / Rig.Location.Breaker_Max_Watts;
                    }
                    return BreakerPercent;
                }
                else
                {
                    return 0.0;
                }
            }
        }
        public double ThrottleTemp
        {
            get
            {
                if (Rig.Gpus != null && Rig.Gpus.Count >= 1)
                {
                    double LastTemp = 999999.99;
                    foreach (GpuItem Gpu in Rig.Gpus)
                    {
                        if (Gpu.Throttle_Temp < LastTemp)
                        {
                            LastTemp = Gpu.Throttle_Temp;
                        }
                    }
                    return LastTemp;
                }
                else
                {
                    return 0.0;
                }

            }
        }
        public double GpuThrottleTempBarValue
        {
            get
            {
                if (Rig.Gpus != null && Rig.Gpus.Count >= 1)
                {
                    double LastTemp = 999999.99;
                    foreach (GpuItem Gpu in Rig.Gpus)
                    {
                        if (Gpu.Throttle_Temp < LastTemp)
                        {
                            LastTemp = Gpu.Throttle_Temp;
                        }
                    }
                    double ThrottleTemp;
                    if (Status.Rig_Temp_C <= 0 || LastTemp <= 0)
                    {
                        ThrottleTemp = 0.0;
                    }
                    else
                    {
                        ThrottleTemp = (Status.Rig_Temp_C / LastTemp) * 100;
                    }
                    return ThrottleTemp;
                }
                else
                {
                    return 0.0;
                }

            }
        }

        public string GpuThrottleTempBarColor
        {
            get
            {
                if (Rig.Gpus != null && Rig.Gpus.Count >= 1)
                {
                    double LastTemp = 999999.99;
                    foreach (GpuItem Gpu in Rig.Gpus)
                    {
                        if (Gpu.Throttle_Temp < LastTemp)
                        {
                            LastTemp = Gpu.Throttle_Temp;
                        }
                    }
                    double ThrottleTemp;
                    if (Status.Rig_Temp_C <=0 || LastTemp <= 0)
                    {
                        ThrottleTemp = 0.0;
                    }
                    else
                    {
                        ThrottleTemp = (Status.Rig_Temp_C / LastTemp) * 100;
                    }
                    if (ThrottleTemp <= 50)
                    {
                        return "#28A745";
                    }
                    else if (ThrottleTemp > 50 && ThrottleTemp <= 80)
                    {
                        return "#FFFF8C00";
                    }
                    else if (ThrottleTemp > 80)
                    {
                        return "#FFA72828";
                    }
                    else 
                    {
                        return "#FF9A9A9A";
                    }
                }
                else
                {
                    return "#FF9A9A9A";
                }

            }
        }

        public string BreakerBarColor
        {
            get
            {
                if (Status != null && Rig.Location != null)
                {
                    double Usage;
                    if (Status.Rig_Power_W <= 0 || Rig.Location.Breaker_Max_Watts <= 0){
                        Usage = 0.0;
                    }
                    else
                    {
                        Usage  = (Status.Rig_Power_W / Rig.Location.Breaker_Max_Watts) * 100;
                    }

                    if (Usage <= 75)
                    {
                        return "#28A745";
                    }
                    else if (Usage > 75 && Usage <= 90)
                    {
                        return "#FFFF8C00";
                    }
                    else if (Usage > 90)
                    {
                        return "#FFA72828";
                    }
                    else
                    {
                        return "#FF9A9A9A";
                    }
                }
                else
                {
                    return "#FF9A9A9A";
                }
            }
        }

        public double BreakerBarValue
        {
            get
            {
                if (Status != null && Rig.Location != null) 
                {
                    double BreakerBarPercent;
                    if (Status.Rig_Power_W <= 0 || Rig.Location.Breaker_Max_Watts <= 0)
                    {
                        BreakerBarPercent = 0.0;
                    }
                    else
                    {
                        BreakerBarPercent = (Status.Rig_Power_W / Rig.Location.Breaker_Max_Watts) * 100;
                    }
                    return BreakerBarPercent;
                }
                else
                {
                    return 0.0;
                }
            }
        }

        public string CurrentConnection
        {
            get
            {
                if (Status != null)
                {
                    if (Status.Connected_Ip == "")
                    {
                        return "Not Connected";
                    }
                    else
                    {
                        return Status.Connected_Ip;
                    }
                }
                else
                {
                    return "Not Connected";
                }

            }
        }

        public string ConnectStatusText
        {
            get
            {
                if (Status != null)
                {
                    long CurrentTimeUp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 5;
                    long CurrentTimeDown = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 5;
                    if (Status.Ts >= CurrentTimeDown && Status.Ts <= CurrentTimeUp)
                    {
                        return "Connected";
                    }
                    else
                    {
                        return "Not Connected";
                    }
                }
                else
                {
                    return "Error: Not Connected";
                }

            }
        }
        public string ConnectStatusIcon
        {
            get
            {
                if (Status != null)
                {
                    long CurrentTimeUp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 5;
                    long CurrentTimeDown = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 5;
                    if (Status.Ts >= CurrentTimeDown && Status.Ts <= CurrentTimeUp)
                    {
                        return "#28A745";
                    }
                    else
                    {
                        return "#FFA72828";
                    }
                }
                else
                {
                    return "#FFA72828";
                }

            }
        }
        public string MonitorStatusText
        {
            get
            {
                if (Status != null)
                {
                    if (Status.Monitored == true)
                    {
                        return "Monitored";
                    }
                    else
                    {
                        return "Un-Monitored";
                    }
                }
                else
                {
                    return "No Data Found";
                }
            }
        }
        public string MonitorStatusColor
        {
            get
            {
                if (Status != null)
                {
                    if (Status.Monitored == true)
                    {
                        return "#FFA72828";
                    }
                    else
                    {
                        return "#28A745";
                    }
                }
                else
                {
                    return "#FF9A9A9A";
                }
            }
        }
        public string ThrottleStatusText
        {
            get
            {
                if (Status != null)
                {
                    if (Status.Rig_Throttling == false)
                    {
                        return "Not Throttled";
                    }
                    else
                    {
                        return "Throttled";
                    }
                }
                return "No Data Found";
            }
        }
        public string ThrottleStatusColor
        {
            get
            {
                if (Status != null)
                {
                    if (Status.Rig_Throttling == false)
                    {
                        return "#28A745";
                    }
                    else
                    {
                        return "#FFA72828";
                    }
                }
                else
                {
                    return "#FF9A9A9A";
                }
            }
        }
        public string RigPowerStatusText
        {
            get
            {
                if (Status != null)
                {
                    if (Status.Rig_Shutdown == false)
                    {
                        return "Online";
                    }
                    else
                    {
                        return "Offline";
                    }
                }
                else
                {
                    return "No Data Found";
                }
            }
        }
        public string RigPowerStatusColor
        {
            get
            {
                if (Status != null)
                {
                    if (Status.Rig_Shutdown == false)
                    {
                        return "#28A745";
                    }
                    else
                    {
                        return "#FFA72828";
                    }
                }
                else
                {
                    return "#FF9A9A9A";
                }
            }
        }
        public string HeatColor
        {
            get
            {
                if (Status != null)
                {
                    if(Status.Heat < 5.0)
                    {
                        return "#28A745";

                    }else if(Status.Heat < 10.0)
                    {
                        return "#FFFF8C00";
                    }
                    else
                    {
                        return "#FFA72828";
                    }
                }
                else
                {
                    return "#FF9A9A9A";
                }

            }
        }
        public string InvestigationColor
        {
            get
            {
                if (Status != null)
                {
                    if (Status.Investigations == 0)
                    {
                        return "#28A745";

                    }
                    else if (Status.Investigations >= 1 && Status.Investigations <= 4)
                    {
                        return "#FFFF8C00";
                    }
                    else
                    {
                        return "#FFA72828";
                    }
                }
                else
                {
                    return "#FF9A9A9A";
                }

            }
        }

        public string TraceDistanceText
        {
            get
            {
                if( Status != null)
                {
                    if (Status.Closest_Hops <= 0)
                    {
                        return "--";
                    }
                    else
                    {
                        return Status.Closest_Hops.ToString();
                    }
                }
                else
                {
                    return "--";
                }
            }
        }
        public string TraceDistanceColor
        {
            get
            {
                if(Status != null)
                {
                    if(Status.Closest_Hops == -1)
                    {
                        return "#FF9A9A9A";
                    }
                    else if (Status.Closest_Hops == 1)
                    {
                        return "#FFA72828";
                    }
                    else if (Status.Closest_Hops == 2)
                    {
                        return "#FFFF8C00";
                    }
                    else if (Status.Closest_Hops >= 3)
                    {
                        return "#28A745";
                    }
                    else
                    {
                        return "#FF9A9A9A";
                    }

                }
                else
                {
                    return "#FF9A9A9A";
                }
            }
        }
        public string LastUpdateTime
        {
            get
            {
                if(Status != null)
                {
                    DateTimeOffset LastSyncTimeDT = DateTimeOffset.FromUnixTimeSeconds(Status.Ts).ToLocalTime();
                    string LastSyncTime = LastSyncTimeDT.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
                    return LastSyncTime;
                }
                else
                {
                    return "00:00:00";
                }
            }
        }
        public string BotnetCSIColor
        {
            get
            {
                if (Status != null)
                {
                    double CSI;
                    if (Status.Botnet_Csi -1 <= 0 || Status.Botnet_Csi_Alert_At-1.00 <= 0 )
                    {
                        CSI = 0;
                    }
                    else
                    {
                        CSI = ((Status.Botnet_Csi - 1.00) / (Status.Botnet_Csi_Alert_At - 1.00)) * 100.00;
                    }
                    if (CSI <= 33)
                    {
                        return "#28A745";
                    }
                    else if (CSI > 33.00 && CSI <= 66.00)
                    {
                        return "#FFFF8C00";
                    }
                    else if (CSI > 66.00)
                    {
                        return "#FFA72828";
                    }
                    else
                    {
                        return "#FF9A9A9A";
                    }

                }
                else
                {
                    return "#FF9A9A9A";
                }
            }
        }

        public string C2DiColor
        {
            get
            {

                if (Status != null)
                {
                    double C2Di;
                    if (Status.C2_Di <= 0 || Status.C2_Di_Seizure_at <= 0)
                    {
                        C2Di = 0.0;
                    }
                    else
                    {
                        C2Di = (Status.C2_Di / Status.C2_Di_Seizure_at) * 100.00;
                    }
                    if (C2Di <= 33)
                    {
                        return "#28A745";
                    }
                    else if (C2Di > 33.00 && C2Di <= 66.00)
                    {
                        return "#FFFF8C00";
                    }
                    else if (C2Di > 66.00)
                    {
                        return "#FFA72828";
                    }
                    else
                    {
                        return "#FF9A9A9A";
                    }
                }
                else
                {
                    return "#FF9A9A9A";
                }
            }
        }
       
        public string TaintBarColor
        {
            get
            {
                
                if (Status != null)
                {
                    double TaintPercent = Status.Btc_Taint * 100.00;
                    if (TaintPercent <= 25.00)
                    {
                        return "#28A745";
                    }
                    else if (TaintPercent > 25.00 && TaintPercent <= 75.00)
                    {
                        return "#FFFF8C00";
                    }
                    else
                    {
                        return "#FFA72828";
                    }
                }
                else
                {
                    return "#FF9A9A9A";
                }
            }
        }
        public double WalletStorageValue
        {
            get
            {
                if(Status != null)
                {
                    double HotWalletPecent;
                    if (Status.Btc_Hot <= 0 || Status.Btc_Total <= 0) 
                    {
                        HotWalletPecent = 0.0;
                    }
                    else
                    {
                        HotWalletPecent = (Status.Btc_Hot / Status.Btc_Total) * 100.00;
                    }
                    return HotWalletPecent;
                }
                else
                {
                    return 0.0;
                }
            }
        }
        public double BotnetCSIValue
        {
            get
            {
                if (Status != null)
                {
                    double CSI;
                    if(Status.Botnet_Csi -1 <= 0 || Status.Botnet_Csi_Alert_At -1 <= 0)
                    {
                        CSI = 0.0;
                    }
                    else
                    {
                        CSI = ((Status.Botnet_Csi - 1.00) / (Status.Botnet_Csi_Alert_At - 1.00)) * 100.00;
                    }
                    return CSI;
                }
                else
                {
                    return 0.0;
                }
            }
        }
        public double C2DiValue
        {
            get
            {
                if (Status != null)
                {
                    double C2DiValuePecent;
                    if (Status.C2_Di <= 0 || Status.C2_Di_Seizure_at <= 0)
                    {
                        C2DiValuePecent = 0.0;
                    }
                    else 
                    {
                        C2DiValuePecent = (Status.C2_Di / Status.C2_Di_Seizure_at) * 100.00;
                    }
                    
                    return C2DiValuePecent;
                }
                else
                {
                    return 0.0;
                }
            }
        }
        public double ScrollerHeight
        {
            get
            {
                const double ItemsSize = 68;
                const double MarginTrim = 8;
                const double Minitems = 2;

                var HowMany = Math.Floor((WindowHeight - 768) / 64);
                var clamped = Math.Clamp(2+HowMany, Minitems,99);
                return clamped * ItemsSize - MarginTrim;
            }
        }
        public StatusModel Status
        {
            get
            {
                return _status;
            }
            set
            {
                _status = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Btc_To_USD));
                OnPropertyChanged(nameof(CurrentTime));
                OnPropertyChanged(nameof(BreakerUsage));
                OnPropertyChanged(nameof(ThrottleTemp));
                OnPropertyChanged(nameof(ConnectStatusText));
                OnPropertyChanged(nameof(ConnectStatusIcon));
                OnPropertyChanged(nameof(MonitorStatusText));
                OnPropertyChanged(nameof(MonitorStatusColor));
                OnPropertyChanged(nameof(ThrottleStatusText));
                OnPropertyChanged(nameof(ThrottleStatusColor));
                OnPropertyChanged(nameof(RigPowerStatusText));
                OnPropertyChanged(nameof(RigPowerStatusColor));
                OnPropertyChanged(nameof(HeatColor));
                OnPropertyChanged(nameof(TraceDistanceText));
                OnPropertyChanged(nameof(InvestigationColor));
                OnPropertyChanged(nameof(LastUpdateTime));
                OnPropertyChanged(nameof(TraceDistanceColor));
                OnPropertyChanged(nameof(BotnetCSIColor));
                OnPropertyChanged(nameof(C2DiColor));
                OnPropertyChanged(nameof(TaintBarColor));
                OnPropertyChanged(nameof(WalletStorageValue));
                OnPropertyChanged(nameof(C2DiValue));
                OnPropertyChanged(nameof(BotnetCSIValue));
                OnPropertyChanged(nameof(GpuThrottleTempBarValue));
                OnPropertyChanged(nameof(BreakerBarValue));
                OnPropertyChanged(nameof(BreakerBarColor));
                OnPropertyChanged(nameof(GpuThrottleTempBarColor));
                OnPropertyChanged(nameof(ScrollerHeight));
            }

        }

        public RigModel Rig
        {
            get
            {
                return _rig;
            }
            set
            {
                _rig = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ThrottleTemp));
                OnPropertyChanged(nameof(BreakerUsage));
                OnPropertyChanged(nameof(GpuThrottleTempBarValue));
                OnPropertyChanged(nameof(GpuThrottleTempBarColor));
                OnPropertyChanged(nameof(BreakerBarValue));
                OnPropertyChanged(nameof(BreakerBarColor));
            }
        }
        private void TimerSetup()
        {
                DispatcherTimer dispatcherTimer = new();
                dispatcherTimer.Tick += async (s, e) => await RefreshDataAsync(s, e);
                dispatcherTimer.Interval = TimeSpan.FromMilliseconds(250);
                dispatcherTimer.Start();

        }
        private bool _busy;
        private async Task RefreshDataAsync(object? s, EventArgs e)
        {
            if (_busy) return;
            _busy = true;
            try
            {
                var newStatus = await JsonFileReader.ReadJsonAsync<StatusModel>(_Status_Path);
                if (newStatus != null && newStatus.Ts != Status.Ts)
                {
                    Status = newStatus;
                }
                if (File.Exists(_Rig_Path))
                {
                    var Writetime = File.GetLastWriteTimeUtc(_Rig_Path);
                    if(Writetime.Ticks > lastupdated)
                    {
                        var newRig = await JsonFileReader.ReadJsonAsync<RigModel>(_Rig_Path);
                        if(newRig != null)
                        {
                            lastupdated = Writetime.Ticks;
                            Rig = newRig;
                        }
                    }

                }
            }
            catch (Exception)
            {

            }
            finally
            {
                OnPropertyChanged(nameof(CurrentTime));
                OnPropertyChanged(nameof(ConnectStatusText));
                OnPropertyChanged(nameof(ConnectStatusIcon));
                OnPropertyChanged(nameof(ScrollerHeight));
                _busy = false;
            }


        }

        public MainViewModel()
        {
                TimerSetup();
                _ = RefreshDataAsync(null, EventArgs.Empty);
        }

    }
}