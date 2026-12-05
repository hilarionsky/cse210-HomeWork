public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
    : base(name,description, points)
    {
    }
/// records the event for the eternal goal and returns the points earned.
    public override int RecordEvent()
    {
        return GetPoints();
    }

    public override bool IsComplete() => false;

    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{GetName()}|{GetDescription()}|{GetPoints()}";
    }
}