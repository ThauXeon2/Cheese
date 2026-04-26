using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cheese
{
    public class FileManager
    {
        public static Fridge LoadFile(string filePath)
        {
            try
            {
                int counter = 0;
                var fridgeData = new Fridge();
                var cheeseList = new List<Cheese>();
                foreach (var line in File.ReadLines(filePath, Encoding.UTF8))
                {
                    if (counter != 1 && counter != 2)
                    {
                        var data = line.Split(';', ':');
                        if (data.Length == 4)
                        {
                            cheeseList.Add(new Cheese(data));
                        }
                        if (data.Length == 6)
                        {
                            bool isOn = false;
                            if (data[5].Trim().ToLower() == "igen")
                            {
                                isOn = true;
                            }
                            data[3] = data[3].Trim().Replace("kg", "");
                            fridgeData = new Fridge(data[1].Trim(), double.Parse(data[3]), isOn, cheeseList);
                        }
                    }
                    counter++;
                }
                return fridgeData;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
