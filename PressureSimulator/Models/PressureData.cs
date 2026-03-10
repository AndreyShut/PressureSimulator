using System;
using System.Collections.Generic;

namespace PressureSimulator.Models
{
    public class PressureData
    {
        public int Id { get; set; }
        public string TestName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<double> Values { get; set; } = new List<double>();
        public string Mode { get; set; }
    }
}