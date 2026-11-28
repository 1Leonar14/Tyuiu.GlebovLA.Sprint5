using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task5.V14.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task5.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V14.txt");
            File.WriteAllText(path, "5 12 18 7 24 9");

            double res = ds.LoadFromDataFile(path);
            double wait = 24.0 * 23 * 22 * 21 * 20 * 19 * 18 * 17 * 16 * 15 * 14 * 13 * 12 * 11 * 10 * 9 * 8 * 7 * 6 * 5 * 4 * 3 * 2 * 1;

            Assert.AreEqual(wait, res);
        }
    }
}