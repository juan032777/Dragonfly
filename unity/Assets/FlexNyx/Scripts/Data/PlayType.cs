namespace FlexNyx.Data
{
    /// <summary>The three ways to play, plus bosses (which mix them).</summary>
    public enum PlayType
    {
        Flying,   // 2.5D side view, Nyx scrolls right, tap to flap
        OnFoot,   // 2.5D platforming with Flex
        Flight3D, // behind-Nyx flight along a path
        Boss,     // boss fight; each boss has its own mechanic and a 3D chase phase
    }

    /// <summary>Rule set on top of the 3D flight controller (HTML: level "mode").</summary>
    public enum FlightStyle
    {
        Standard, // no mode set in the HTML game: theme-driven tunnel run
        Rings,
        Shoot,
        Outrun,
        Current,
        Fork,
        Rescue,
        Deliver,
    }
}
