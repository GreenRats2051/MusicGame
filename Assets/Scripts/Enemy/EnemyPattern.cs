using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "EnemyPattern", menuName = "Game/Enemy Pattern")]
public class EnemyPattern : ScriptableObject
{
    public List<EnemyAction> actions = new List<EnemyAction>();

    public static EnemyPattern CreateDefaultPattern()
    {
        var pattern = CreateInstance<EnemyPattern>();

        pattern.actions = new List<EnemyAction>
        {
            new EnemyAction { type = EnemyAction.ActionType.Shoot, beatNumber = 1 },
            new EnemyAction { type = EnemyAction.ActionType.None, beatNumber = 2 },
            new EnemyAction { type = EnemyAction.ActionType.Shoot, beatNumber = 3 },
            new EnemyAction { type = EnemyAction.ActionType.Shield, beatNumber = 4, shieldDuration = 0.5f }
        };

        return pattern;
    }
}