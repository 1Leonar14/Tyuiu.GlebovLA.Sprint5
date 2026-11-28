using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task1.V8.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task1.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            string res = ds.SaveToFileTextData(startValue, stopValue);

            bool fileExists = File.Exists(res);
            Assert.IsTrue(fileExists);
        }
    }
}