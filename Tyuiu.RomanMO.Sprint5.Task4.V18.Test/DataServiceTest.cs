
using Tyuiu.RomanMO.Sprint5.Task4.V18.Lib;
namespace Tyuiu.RomanMO.Sprint5.Task4.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void CheckFile()
        {
            string path = Path.Combine("C:", "DataSprint5", "InPutDataFileTask4V18.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExist = fileInfo.Exists;
            Assert.AreEqual(true, fileExist);
        }
        [TestMethod]
        public void CheckNum()
        {
            string path = Path.Combine("C:", "DataSprint5", "InPutDataFileTask4V18.txt");
            double res_wait = 1.79;
            double res = double.Parse(File.ReadAllText(path).Trim(), System.Globalization.CultureInfo.InvariantCulture);
            Assert.AreEqual(res, res_wait);
        }
    }
}
