using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task4.V25.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task4.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V25.txt");
            File.WriteAllText(path, "2,5");

            double res = ds.LoadFromDataFile(path);
            double wait = 22.898;

            Assert.AreEqual(wait, res);
        }
    }
}