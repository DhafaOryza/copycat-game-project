public enum PlayerActionType
{
    Move,
    Wait,
    Skill
}

[System.Serializable]
public struct PlayerActionData
{
    public PlayerActionType ActionType;
    public bool TriggerTurn;
    public GridCoordinate Coordinate;

    public PlayerActionData(PlayerActionType actionType, bool triggerTurn,GridCoordinate  coordinate)
    {
        ActionType = actionType;
        TriggerTurn = triggerTurn;
        Coordinate = coordinate;
    }
}