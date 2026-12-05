public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points)
    : base(name, description, points)
    {
    }
/// <summary>
    /// Records the event for the negative goal and returns the penalty points.
    /// </summary>
    /// <returns>The negative points for the event.</returns>
    public override int RecordEvent()
    {
        return -Math.Abs(GetPoints());
    }

    public override bool IsComplete() => false;

    public override string GetDetailsString()
    {
        return $"[!] {GetName()} ({GetDescription()}) -- penalty: -{Math.Abs(GetPoints())} points";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetName()}|{GetDescription()}|{GetPoints}";
    }
    
    
}