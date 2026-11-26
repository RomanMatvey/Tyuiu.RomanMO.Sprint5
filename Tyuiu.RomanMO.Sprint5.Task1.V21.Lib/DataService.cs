using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.RomanMO.Sprint5.Task1.V21.Lib
{
    public class DataService : ISprint5Task1V21
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
            string[] values = new string[stopValue - startValue + 1];
            for (int i = startValue; i <= stopValue; i++)
            {
                double denominator = Math.Cos(i) - 2 * i;
                double res = denominator == 0 ? 0 : (2.0 * i - 3) / denominator + 5.0 * i - Math.Sin(i);
                values[i - startValue] = Convert.ToString(Math.Round(res, 2));
            }
            File.WriteAllText(path, string.Join(Environment.NewLine, values));
            return path;
        }
    }
}
