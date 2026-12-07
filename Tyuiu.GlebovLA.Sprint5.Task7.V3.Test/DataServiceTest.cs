using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task7.V3.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task7.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V3.txt");
            File.WriteAllText(path, "abcАБВ123приветDEFЁё");

            string res = File.ReadAllText(ds.LoadDataAndSave(path));
            string wait = "abc123DEF";

            Assert.AreEqual(wait, res);
        }
    }
}