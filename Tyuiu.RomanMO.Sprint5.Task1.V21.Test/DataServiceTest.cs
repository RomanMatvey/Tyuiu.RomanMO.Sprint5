
using Tyuiu.RomanMO.Sprint5.Task1.V21.Lib;
namespace Tyuiu.RomanMO.Sprint5.Task1.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void CheckFile()
        {
            string path = ds.SaveToFileTextData(1, 3);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExist = fileInfo.Exists;
            Assert.AreEqual(true, fileExist);
        }
    }
}
