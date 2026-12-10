using UnityEngine;
using System;

public static class PlayerActionSystem
{
    public static event Action<PlayerActionData> OnActionCommitted;

    public static void CommitAction(PlayerActionType actionType, bool triggerTurn, GridCoordinate coordinate)
    {
        Debug.Log($"<color=white>[PlayerAction]</color> Committed: {actionType} | TriggerTurn: {triggerTurn} | Coord: {coordinate}");
        OnActionCommitted?.Invoke(new PlayerActionData(actionType, triggerTurn, coordinate));
    }
}