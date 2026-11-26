

using Tyuiu.RomanMO.Sprint5.Task6.V16.Lib;
namespace Tyuiu.RomanMO.Sprint5.Task6.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void CheckFile()
        {
            string path = Path.Combine("C:", "DataSprint5", "InPutDataFileTask6V16.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExist = fileInfo.Exists;
            Assert.AreEqual(true, fileExist);
        }
        [TestMethod]
        public void Check_Num()
        {
            string path = Path.Combine("C:", "DataSprint5", "InPutDataFileTask6V16.txt");
            int res = ds.LoadFromDataFile(path);
            int wait_res = 6;
            Assert.AreEqual(res, wait_res);
        }
    }
}