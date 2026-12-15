using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Humanizer;

using Xunit;


namespace Humanizer.Tests
{
    public class ExerciseTests
    {
        [Fact]
        public void Titleize_KeepsSymbols()
        {
            var input = "@@";
            var expected = "@@";

            var actual = input.Titleize();

            Assert.Equal(expected, actual);
        }
    }
}
