namespace HomePicker.Core;

/// <summary>
/// The home picked on the character screen, until the run it was picked for has its save. The game names the save file
/// before it makes the save, so the pick is tied to that name. A save with any other name never gets it.
/// </summary>
public sealed class Choice
{
    /// <summary>The survivor's own home, which needs nothing from this mod.</summary>
    public const int OwnHome = 0;

    private string? _file;
    private int _homeForFile;

    /// <summary>The home picked right now. Goes back to the survivor's own when a run starts.</summary>
    public int Home { get; private set; }

    public void Pick(int home) => Home = Homes.IsHome(home) ? home : OwnHome;

    /// <summary>The game named the file of a new run.</summary>
    /// <param name="canUse">False for a challenge run, or when no other home can be offered.</param>
    public void Bind(string? file, bool canUse)
    {
        var isUsed = Home != OwnHome && canUse && !string.IsNullOrEmpty(file);

        _file = isUsed ? file : null;
        _homeForFile = isUsed ? Home : OwnHome;
        Home = OwnHome;
    }

    /// <returns>The home, once, for the save it was picked for. <see cref="OwnHome"/> for any other.</returns>
    public int Take(string? file)
    {
        if (_file == null || _file != file) return OwnHome;

        _file = null;

        return _homeForFile;
    }
}
