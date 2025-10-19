public class XPData
{
    private float max;
    public float Max
    {
        get => max;
        set
        {
            max = value;
            GameEventsManager.TriggerOnXPUIUpdate(this);
        }
    }

    private float current;
    public float Current
    {
        get => current;
        set
        {
            current = value;
            GameEventsManager.TriggerOnXPUIUpdate(this);
        }
    }


    public XPData(float current, float max)
    {
        Current = current;
        Max = max;
    }
}