using System;
using Verse;

namespace MParmorLibrary;

public class ThingWithFloat(Thing thing, float floatValue) : IComparable
{
    public readonly float floatValue = floatValue;
    public readonly Thing thing = thing;

    public float Distance => (float)Math.Sqrt(floatValue);

    public int CompareTo(object obj)
    {
        switch (obj)
        {
            case null:
                return 1;
            case float value2:
                return CompareTo(value2);
            case ThingWithFloat thingWithFloat:
                return CompareTo(thingWithFloat.floatValue);
            default:
                return 0;
        }
    }

    private int CompareTo(float value)
    {
        if (floatValue < value)
        {
            return -1;
        }

        return floatValue > value ? 1 : 0;
    }
}