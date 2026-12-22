using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xunit;
namespace Humanizer.Tests
{
    public class ExerciseTests
    {
        [Fact]
        public void Titleize_KeepsSymbols()
        {
            var result = "@@".Titleize();
            Assert.Equal("@@", result);
        }
    }
}
