using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task6.V7.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task6.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V7.txt");
            File.WriteAllText(path, "abcABC123defDEF");

            int res = ds.LoadFromDataFile(path);
            int wait = 6;

            Assert.AreEqual(wait, res);
        }
    }
}