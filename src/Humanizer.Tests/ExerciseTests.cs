using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Humanizer;

using Xunit;

namespace Humanizer.Tests
{
    public  class ExerciseTests
    {
        [Fact]
        public void TestName()
        {
        }
        [Fact]
        public void Titleize_KeepsSymbols()
        {
            var result = "@@".Titleize();
            Assert.Equal("@@", result);
        }
        [Fact]
      
     
        public void Pascalize_RemovesDashes()
        {
            var result = "some-title".Pascalize();
           

            Assert.Equal("SomeTitle", result);
        }
    }
}
