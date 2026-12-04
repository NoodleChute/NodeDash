namespace NodeDash.Models
{
   public class StatusModel
    {
        public int Botnet_Bots {  get; set; }
        public int Botnet_Bots_Max {  get; set; }
        public double Botnet_Csi {  get; set; }
        public double Botnet_Csi_Alert_At { get; set; }
        public double Btc_Cold {  get; set; }
        public double Btc_Hot { get; set; }
        public double Btc_Price_Usd {  get; set; }
        public double Btc_Taint { get; set; }
        public double Btc_Total { get; set; }
        public int C2_Beacons { get; set; }
        public int C2_Beacons_Online { get; set; }
        public double C2_Di { get; set; }
        public double C2_Di_Seizure_at { get; set; }
        public int Closest_Hops {  get; set; }
        public string Connected_Ip { get; set; } = string.Empty;
        public double Heat { get; set; }
        public int Investigations { get; set; }
        public bool Monitored { get; set; }
        public double Rig_Power_W { get; set; }
        public bool Rig_Shutdown {  get; set; }
        public double Rig_Temp_C { get; set; }
        public bool Rig_Throttling {  get; set; }
        public int Schema { get; set; }
        public int Trust { get; set; }
        public long Ts { get; set; }
    }
}
