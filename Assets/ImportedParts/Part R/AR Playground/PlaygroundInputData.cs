[System.Serializable]
public struct PlaygroundInputData
{
    public float velocity;
    public float acceleration;
    public float time;

    public PlaygroundInputData(float v, float a, float t)
    {
        velocity = v;
        acceleration = a;
        time = t;
    }
}
