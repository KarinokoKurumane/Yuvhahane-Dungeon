public class HPData
{
    private float max;
    public float Max
    {
        get => max;
        set
        {
            max = value;
            GameEventsManager.TriggerOnHPUIUpdate(this);
        }
    }
    private float current;
    public float Current
    {
        get => current;
        set
        {
            current = value;
            GameEventsManager.TriggerOnHPUIUpdate(this);
        }
    }


    public HPData(float current, float max)
    {
        Current = current;
        Max = max;
    }
}