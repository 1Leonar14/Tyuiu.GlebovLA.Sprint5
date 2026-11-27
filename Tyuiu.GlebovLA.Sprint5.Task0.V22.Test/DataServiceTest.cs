using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task0.V22.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task0.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            int x = 3;
            string res = ds.SaveToFileTextData(x);

            bool fileExists = File.Exists(res);
            Assert.IsTrue(fileExists);

            string fileContent = File.ReadAllText(res);
            Assert.AreEqual("-0,444", fileContent);
        }
    }
}