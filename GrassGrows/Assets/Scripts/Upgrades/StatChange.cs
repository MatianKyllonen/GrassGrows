using UnityEngine;

[System.Serializable]
public class StatChange
{
    public Stat stat;
    [Tooltip("Positive = good for the player, negative = bad. Time stats are fractions (0.2 = 20%).")]
    public float amount = 0.2f;

}