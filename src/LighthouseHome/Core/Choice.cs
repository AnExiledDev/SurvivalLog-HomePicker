namespace LighthouseHome.Core;

/// <summary>
/// The home picked on the character screen, until the run it was picked for has its save. The game names the save file
/// before it makes the save, so the pick is tied to that name. A save with any other name never gets it.
/// </summary>
public sealed class Choice
{
    private string? _file;

    /// <summary>Whether the lighthouse is picked right now. Goes back to the character's own home when a run starts.</summary>
    public bool WantsLighthouse { get; private set; }

    public void Pick(bool lighthouse) => WantsLighthouse = lighthouse;

    /// <summary>The game named the file of a new run.</summary>
    /// <param name="canUse">False for a challenge run, or when the lighthouse can't be offered.</param>
    public void Bind(string? file, bool canUse)
    {
        _file = WantsLighthouse && canUse && !string.IsNullOrEmpty(file) ? file : null;
        WantsLighthouse = false;
    }

    /// <summary>True once, for the save the lighthouse was picked for.</summary>
    public bool Take(string? file)
    {
        if (_file == null || _file != file) return false;

        _file = null;

        return true;
    }
}
