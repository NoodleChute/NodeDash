namespace NodeDash.Models
{
   public class RigModel
    {
        public List<GpuItem> Gpus { get; set; } = new();
        public List<CoolingItem> Cooling { get; set; } = new();
        public Chassis? Chassis { get; set; }
        public CPU? Cpu { get; set; }
        public Location? Location { get; set; }
        public PSU? PSU { get; set; }
    }
    public class GpuItem
    {
        public double Hashrate_Ghs { get; set; }
        public double Idle_Watts { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Tdp_Watts { get; set; }
        public double Throttle_Temp { get; set; }
        public double Wear_Degradation { get; set; }
        
    }
    public class CoolingItem
    {
        public double Cooling_Watts { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Noise_DB { get; set; }
        public double Power_Draw { get; set; }
        public double RPM { get; set; }
        public double Wear_Degradation { get; set; }
    }
    public class Chassis
    {
        public int Cooling_Slots { get; set; }
        public int Gpu_Slots { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Thermal_Mass { get; set; }
    }

    public class CPU
    {
        public double Idle_Watts { get; set; }
        public string name { get; set; } = string.Empty;
        public double Tdp_Watts { get; set; }
    }

    public class Location
    {
        public double Ambient_Temp {  get; set; }
        public double Breaker_Max_Watts { get; set; }
        public string Name { get; set; } = string.Empty;
    }
    public class PSU
    {
        public double Efficiency { get; set; }
        public double Idle_Watts { get; set; }
        public double Max_Watts { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
