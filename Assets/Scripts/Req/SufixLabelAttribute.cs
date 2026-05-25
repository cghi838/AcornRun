using UnityEngine;

public class SuffixLabelAttribute : PropertyAttribute
{
    public readonly string suffix;

    public SuffixLabelAttribute(string suffix)
    {
        this.suffix = suffix;
    }
}