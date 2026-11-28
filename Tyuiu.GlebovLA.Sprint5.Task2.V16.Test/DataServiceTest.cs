using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task2.V16.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task2.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            int[,] array = new int[,] {
                { 2, -4, -8 },
                { 3, -7, -2 },
                { 3, 8, 6 }
            };

            string res = ds.SaveToFileTextData(array);

            bool fileExists = File.Exists(res);
            Assert.IsTrue(fileExists);

            string[] lines = File.ReadAllLines(res);
            Assert.AreEqual("1;0;0", lines[0]);
            Assert.AreEqual("1;0;0", lines[1]);
            Assert.AreEqual("1;1;1", lines[2]);
        }
    }
}