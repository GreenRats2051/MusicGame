using System;

[Serializable]
public class EnemyAction
{
    public enum ActionType { None, Shoot, Shield }
    public ActionType type;
    public int beatNumber;
    public float shieldDuration = 0.5f;
}