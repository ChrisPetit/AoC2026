namespace Runner.Viz;

/// <summary>
/// A terminal visualisation for one day. Implementations in this folder are found by reflection;
/// add a class per day, nothing needs registering.
/// </summary>
public interface IVisualization
{
    int Day { get; }

    /// <summary>One line: what you will see for this part.</summary>
    string Describe(int part);

    void Show(int part, string[] input, InputKind kind);
}
