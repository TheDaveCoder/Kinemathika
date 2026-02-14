public enum SvDirection
{
    North = 0,
    East = 1,
    South = 2,
    West = 3
}

public class SvPayload
{
    public float distance;
    public SvDirection direction;
    public int time;


    public SvPayload(float distance, SvDirection direction, int time)
    {
        this.distance = distance;
        this.direction = direction;
        this.time = time;
    }
}