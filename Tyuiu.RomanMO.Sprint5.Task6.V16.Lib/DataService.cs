using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.RomanMO.Sprint5.Task6.V16.Lib
{
    public class DataService : ISprint5Task6V16
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            return System.Text.RegularExpressions.Regex.Matches(text, @"\b[A-Za-z]+\b").Count;
        }
    }
}
