using Humanizer;

using Xunit;

public class ExerciseTests
{
    [Fact]
    public void Titleize_KeepsSymbols()
    {
        var result = "@@".Titleize();
        Assert.Equal("@@", result);
    }
}
