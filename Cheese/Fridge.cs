using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cheese
{
    public class Fridge
    {
        public string Type { get; set; }
        public double Capacity { get; set; }
        public bool IsOn { get; set; }
        public List<Cheese> Cheese { get; set; }
        public Fridge(string type, double capacity, bool isOn, List<Cheese> cheese)
        {
            Type = type;
            Capacity = capacity;
            IsOn = isOn;
            Cheese = cheese;
        }
        public Fridge()
        {
            Type = null;
            Capacity = 0;
            IsOn = false;
            Cheese = new List<Cheese>();    
        }
        public override string ToString()
        {
            return $"Type: {Type}, Capacity: {Capacity}kg, IsOn: {IsOn}, Cheese: {string.Join(", ", Cheese)}";
        }
    }
}
