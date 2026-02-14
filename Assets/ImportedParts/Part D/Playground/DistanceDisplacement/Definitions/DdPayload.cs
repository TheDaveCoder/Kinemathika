public enum DdDirection
{
    TopLeft = 0,
    TopRight = 1,
    BottomLeft = 2,
    BottomRight = 3
}

public class DdPayload
{
    public float TotalDistance;
    public DdDirection Quadrant;


    public DdPayload(float totalDistance, DdDirection quadrant)
    {
        TotalDistance = totalDistance;
        Quadrant = quadrant;
    }
}