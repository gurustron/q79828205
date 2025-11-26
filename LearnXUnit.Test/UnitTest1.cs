namespace LearnXUnit.Test;

public class UnitTest1
{
    [Fact]
    public void Test2()
    {
        // Arrange
        int a = 2;
        int b = 3;

        // Act
        int bozo = Program.Add2(a, b);
        int bozoWithNamespace = LearnXUnit.ProgramWithNamespace.Add2(a, b);

        // Assert
        Assert.Equal(5, bozo);
        Assert.Equal(5, bozoWithNamespace);
    }
}
