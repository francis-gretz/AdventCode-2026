using day10.Classes;
using FluentAssertions;

namespace day10_Tests;

public class ParserTests
{
    [Fact]
    public void GetMapParsesRegionsAndPairsRobotsWithSheltersInReadingOrder()
    {
        string fileName = Path.GetTempFileName();

        try
        {
            File.WriteAllText(
                fileName,
                string.Join(
                    Environment.NewLine,
                    "###################",
                    "#@#...#@....#@....#",
                    "#.#.#.#.###.#.#####",
                    "#...#.#.#.#.#.#...#",
                    "#.#####.#.#.#.#.#.#",
                    "#....S#...#S#...#S#",
                    "###################",
                    "",
                    "#####",
                    "#@S##",
                    "#####"
                )
            );

            Map map = Parser.GetMap(fileName);

            map.Regions.Should().HaveCount(2);
            map.Regions[0].Mazes.Should().HaveCount(3);
            map.Regions[1].Mazes.Should().ContainSingle();

            Maze firstMaze = map.Regions[0].Mazes[0];
            firstMaze.MaxY.Should().Be(7);
            firstMaze.MaxX.Should().Be(7);
            firstMaze.Spaces[0, 0].Should().BeTrue();
            firstMaze.Spaces[1, 1].Should().BeFalse();
            firstMaze.Robot.Should().Be(new Position(1, 1));
            firstMaze.StartingPos.Should().Be(new Position(1, 1));
            firstMaze.Shelter.Should().Be(new Position(5, 5));

            Maze secondMaze = map.Regions[0].Mazes[1];
            secondMaze.MaxX.Should().Be(7);
            secondMaze.Robot.Should().Be(new Position(1, 1));
            secondMaze.StartingPos.Should().Be(new Position(1, 1));
            secondMaze.Shelter.Should().Be(new Position(5, 5));

            Maze thirdMaze = map.Regions[0].Mazes[2];
            thirdMaze.MaxX.Should().Be(7);
            thirdMaze.Robot.Should().Be(new Position(1, 1));
            thirdMaze.Shelter.Should().Be(new Position(5, 5));
        }
        finally
        {
            File.Delete(fileName);
        }
    }
}
