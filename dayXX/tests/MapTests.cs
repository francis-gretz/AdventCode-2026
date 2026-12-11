using day22.Classes;
using FluentAssertions;
using NLog;
using NLog.Targets;
using System.Reflection;

namespace AdventCodeProject_22_Tests
{
    public class MapTests
    {
        [Fact]
        public void GetStartTypeFromFileInput0()
        {
            //AdventCodeProject_22.Program.InitLog();

            var map = Parser.GetMap("TestFiles/input0.txt");
            //board.ShowBoard("Before - Board");

            //var startType = board.GetStartType();

            //startType.Should().Be(PipeType.F);

            map.Print();
        }

        [Fact]
        public void Given42and15_WhenMix_ThenReturns37()
        {
            var map = new Map();
            var part1 = new Part1(map);

            //If the secret number is 42 and you were to mix 15 into the secret number, the secret number would become 37.
            var result = part1.Mix(42, 15);
            result.Should().Be(37);
        }

        [Fact]
        public void Given100000000_WhenPrune_ThenReturns16113920()
        {
            var map = new Map();
            var part1 = new Part1(map);

            //If the secret number is 100000000 and you were to prune the secret number
            //the secret number would become 16113920.
            var result = part1.Prune(100000000);
            result.Should().Be(16113920);
        }

        [Theory]
        [InlineData(123, 15887950)]
        [InlineData(15887950, 16495136)]
        [InlineData(16495136, 527345)]
        [InlineData(527345, 704524)]
        public void GetFirst10SecretValuesFrom123(int input, int expected)
        {
            var map = new Map();
            var part1 = new Part1(map);
            var secret = new Secret(input);

            //If the secret number is 100000000 and you were to prune the secret number
            //the secret number would become 16113920.
            part1.GetNextSecret(secret);
            secret.InitialValue.Should().Be(expected);
        }

        private static string? GetProjectName()
        {
            return Assembly.GetCallingAssembly().GetName().Name;
        }

        private static void InitLog()
        {
            string? projectName = GetProjectName();

            var target = (FileTarget)LogManager.Configuration.FindTargetByName("logFile");
            target.FileName = $"${{basedir}}/../../Logs/{projectName}.log";

            LogManager.ReconfigExistingLoggers();
        }
    }
}