using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Threading.Tasks.Dataflow;
using Microsoft.VisualBasic;

namespace csv;

class Program
{
    static void Main(string[] args)
    {
        var CsvData = File.ReadAllLines("./Groundhound.csv");
        var groundHogs = CsvData.Skip(1).Select(CsvData => new GroundhogData(CsvData));
       foreach (var groundHog in groundHogs) Console.WriteLine($"Year: {groundHog.Year}  Phil has {groundHog.PunxsutawneyPhil} the temperatur in northeast was {groundHog.MarchAvgNorteast} °F in March");
        var Years = groundHogs.Select(r => r.Year).ToList();
        Console.WriteLine("=== Alle år ===");
        Console.WriteLine(string.Join(",", Years));
        var ColdShadowYears = groundHogs
        .Where(r => r.PunxsutawneyPhil == "Full Shadow" &&
                    r.FebruaryAvgpenn < 23)
        .ToList();

        Console.WriteLine("\n === Years With Full Shadow and Avg tempratur under 23 °F february in pennsylvania ( < 23°F) === ");
        foreach (var r in ColdShadowYears)
        {
            Console.WriteLine($"{r.Year}: {r.FebruaryAvgpenn}°F");
        }
              
            

                
    }

}



    
        
       

    
    
    
        
    

