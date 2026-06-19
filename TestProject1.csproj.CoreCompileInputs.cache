using Microsoft.VisualStudio.TestTools.UnitTesting;
using zd3_PashkovMaksim;

namespace TestProject1
{
    [TestClass]
    public class UnitTest1
    {   //перегрузка1
        [TestMethod]
        public void AddTestOverride1()
        {
            RoadworksManager one = new RoadworksManager();
            
            one.Add(new Roadworks(6,67,7));
            Assert.AreEqual(1,one.List.Count);
        }
        //перегрузка2
        [TestMethod]
        public void AddTestOverride2() 
        {
            RoadworksManager two = new RoadworksManager();
            two.Add(43,83,891);
            Assert.AreEqual(1, two.List.Count);
        }
        [TestMethod]
        //public void Quality()
        //{
        //    AdventRoad one = new AdventRoad();
            
        //}
    }
}
