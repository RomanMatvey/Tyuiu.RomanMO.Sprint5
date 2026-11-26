using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.RomanMO.Sprint5.Task4.V18.Lib
{
    public class DataService : ISprint5Task4V18
    {
        public double LoadFromDataFile(string path)
        {
            string value = File.ReadAllText(path).Trim().Replace(',', '.');
            double x = double.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
            return Math.Round(Math.Cos(x) + x * x / 2, 3);
        }
    }
}
