using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task3.V26.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task3.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            int x = 2;
            string res = ds.SaveToFileTextData(x);

            bool fileExists = File.Exists(res);
            Assert.IsTrue(fileExists);

            using (BinaryReader reader = new BinaryReader(File.Open(res, FileMode.Open)))
            {
                double fileContent = reader.ReadDouble();
                Assert.AreEqual(11.68, fileContent);
            }
        }
    }
}