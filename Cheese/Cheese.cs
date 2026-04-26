using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cheese
{
    public class Cheese
    {
        public string CheeseType { get; set; }
        public string CheeseColor { get; set; }
        public string CheeseTexture { get; set; }
        public double CheeseWeight { get; set; }
        public Cheese(string[] data)
        {
            CheeseType = data[0];
            CheeseColor = data[1];
            CheeseTexture = data[2];
            CheeseWeight = double.Parse(data[3]);
        }
        public override string ToString()
        {
            return $"\nType: {CheeseType}, Color: {CheeseColor}, Texture: {CheeseTexture}, Weight: {CheeseWeight}kg";
        }
    }
}
