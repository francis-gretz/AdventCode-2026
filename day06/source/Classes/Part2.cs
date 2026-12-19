namespace day06.Classes;

public static class Part2
{
    public static Position GetPositionLight(Map map, int target)
    {
        return map.Place(map.Orient(), target);
    }
}
