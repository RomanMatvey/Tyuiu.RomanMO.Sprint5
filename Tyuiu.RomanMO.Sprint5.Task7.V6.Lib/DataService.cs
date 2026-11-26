using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.RomanMO.Sprint5.Task7.V6.Lib
{
    public class DataService : ISprint5Task7V6
    {
        public string LoadDataAndSave(string path)
        {
            string PathSave = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V6.txt");
            string text = File.ReadAllText(path);
            System.Text.StringBuilder res = new System.Text.StringBuilder(text.Length);
            foreach (char symbol in text)
            {
                if ((symbol >= 'A' && symbol <= 'Z') || (symbol >= 'a' && symbol <= 'z')) res.Append('#');
                else res.Append(symbol);
            }
            File.WriteAllText(PathSave, res.ToString());
            return PathSave;
        }
    }
}
