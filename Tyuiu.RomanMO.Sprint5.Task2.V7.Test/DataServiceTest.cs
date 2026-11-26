
using Tyuiu.RomanMO.Sprint5.Task2.V7.Lib;
namespace Tyuiu.RomanMO.Sprint5.Task2.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void CheckFile()
        {
            int[,] matrix = { { 9, 2, 8 }, { 7, 1, 2 }, { 5, 5, 1 } };
            string path = ds.SaveToFileTextData(matrix);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExist = fileInfo.Exists;
            Assert.AreEqual(true, fileExist);
        }
    }
}

