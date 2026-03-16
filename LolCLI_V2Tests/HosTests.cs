using Microsoft.VisualStudio.TestTools.UnitTesting;
using LolCLI_V2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LolCLI_V2.Tests
{
    [TestClass()]
    public class HosTests
    {
        //10 szint 1400 HP, 1 szint 500 HP, 5 szint 900 HP, 18 szint 2200 HP
        [TestMethod()]
        [DataRow(10, 1400)]
        [DataRow(1, 500)]
        [DataRow(5, 900)]
        [DataRow(18, 2200)]
        public void HpErtekTest(int level, double expected)
        {
            Hos hos = new Hos("Parzival;a mágányos Hős;Fighter;A cél a kulcs! A cél a tojás!;500;100");
            double actual = hos.HpErtek(level);
            Assert.AreEqual(expected, actual);
        }
    }
}