using UnityEngine;

// Assignment2: Chosen Concept 7 (Use Property Drawer with UI Toolkit)
// walkSpeed < runSpeed (Player)
public class SpeedPairAttribute : PropertyAttribute
{
    public readonly string runFieldName;
    public readonly float minLimit;
    public readonly float maxLimit;

    public SpeedPairAttribute(string runFieldName, float minLimit = 0f, float maxLimit = 20f)
    {
        this.runFieldName = runFieldName;
        this.minLimit = minLimit;
        this.maxLimit = maxLimit;
    }
}