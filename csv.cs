using System.Dynamic;
using System.Globalization;
namespace csv;

public class GroundhogData
{ 
    public int Year;
    
    public string PunxsutawneyPhil;

    public double FebruaryAvg;

    public double FebruaryAvgNorteast;

    public double FebAvgMidwest;

    public double FebruaryAvgpenn;

    public double MarchAvg;

    public double MarchAvgNorteast;

    public double MarchAvgPenn;


            public GroundhogData(string CsvData)
            {
                    var values = CsvData.Split(',');
                 _ = int.TryParse(values[0], out Year);
                    PunxsutawneyPhil = values[1];
                _ = double.TryParse(values[2],CultureInfo.InvariantCulture, out FebruaryAvg);
                _ = double.TryParse(values[3],CultureInfo.InvariantCulture, out FebruaryAvgNorteast);
                _ = double.TryParse(values[4],CultureInfo.InvariantCulture, out FebAvgMidwest);
                _ = double.TryParse(values[5],CultureInfo.InvariantCulture, out FebruaryAvgpenn);
                _ = double.TryParse(values[6],CultureInfo.InvariantCulture, out MarchAvg);
                _= double.TryParse(values[7], CultureInfo.InvariantCulture,out MarchAvgNorteast);
                _= double.TryParse(values[8],CultureInfo.InvariantCulture, out MarchAvgPenn);
                


            }





}

