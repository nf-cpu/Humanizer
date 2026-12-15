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

    [Fact]
    public void Pascalize_RemovesDashes()
    {
        var result = "some-title".Pascalize();
        Assert.Equal("SomeTitle", result);
    }

}
