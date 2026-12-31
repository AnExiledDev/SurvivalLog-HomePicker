using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace LighthouseHome.Core;

/// <summary>One of the game's lines, and what a normal run at the lighthouse shows instead.</summary>
/// <param name="GameKey">The key the game asks for.</param>
/// <param name="Key">The mod's own key for the line.</param>
public sealed record HomeText(string GameKey, string Key, Phrase Phrase);

/// <summary>
/// The game has its own lines for the lighthouse, written for the challenge. The ones about the broken signal station
/// don't fit a normal run, and a few endless lines talk about a street the lighthouse doesn't have.
/// </summary>
public static class HomeTexts
{
    private static readonly Phrase MorningSky = new(
        "You've picked up a new habit: first thing every morning, you check the sky and the sea. You need to know what this house is up against today.",
        "你养成了个新习惯：每天早上先看一眼窗外的天色和海面。得提前知道，今天这屋子要对付什么。");

    private static readonly Phrase LastLight = new(
        "Looking out the window, there isn't a single light left on the far shore. Yours is the only one still lit.",
        "从窗户望出去，对岸一盏灯都没有了，只有你这儿还亮着。");

    private static readonly Phrase LastPlace = new(
        "The last place worth going fell off the map last week. Now there's only this island.",
        "地图上最后一个还能去的地方，上周也没了。现在只剩这座岛。");

    /// <summary>Lighthouse lines a normal run goes without, so the game's normal line shows. They all belong to "Station Down".</summary>
    public static readonly IReadOnlyList<string> NormalLines = new[]
    {
        "Event_Name_48000", "Event_EventDes_48000", "Event_Info_48000", "Event_OKDes_48000", "Event_EventDesTaskEnd_48000",
    };

    public static readonly IReadOnlyList<HomeText> Lines = new[]
    {
        Line("ConstantText_Text_UI_AwakeTips_E0",
            "You wake to the sound of waves. The calendar says it's that day again. In a few hours, everything goes wrong across the water.\nThis time you didn't stay in the city. You moved out to the island early, into the house below the lighthouse.\nStock up while you can still get into the city.",
            "你醒过来，先听见浪声。日历停在这一天，再过几个小时，对岸就会出事。\n这次你没留在城里，提前搬到了岛上，住在灯塔下面的屋子里。\n趁还能进城，把东西备齐。"),
        Line("ConstantText_Text_UI_AwakeTips_E0_2",
            "You wake to the sound of waves. The calendar says it's that day again. In a few hours, everything goes wrong across the water.\nThis time you didn't stay in the city. You moved out to the island early. The seeds you never got to plant last time are going in the ground.\nStock up while you can still get into the city.",
            "你醒过来，先听见浪声。日历停在这一天，再过几个小时，对岸就会出事。\n这次你没留在城里，提前搬到了岛上。上次没来得及种下去的种子，这次要种下去。\n趁还能进城，把东西备齐。"),
        Line("ConstantText_Text_UI_AwakeTips_E0_3",
            "You wake to the sound of waves. The calendar says it's that day again. In a few hours, everything goes wrong across the water.\nThis time you didn't stay in the city. You moved out to the island early. The house below the tower has room, so you can haul stock back one trip at a time.\nStock up while you can still get into the city.",
            "你醒过来，先听见浪声。日历停在这一天，再过几个小时，对岸就会出事。\n这次你没留在城里，提前搬到了岛上。塔下的屋子不小，货可以一趟一趟运回来。\n趁还能进城，把东西备齐。"),
        Line("BlackScreen_Voice_4802", "The lighthouse lamp flickers a few times and goes out.", "塔灯闪了几下就灭了。"),
        Line("BlackScreen_Voice_4805", "This island is home now. There's work to do at first light.", "从今天起，这座岛就是家了。天一亮就得忙起来。"),
        Line("BlackScreen_Voice_30105", "This isn't the warehouse. It's the house below the lighthouse. The calendar on the wall... the disaster, hasn't happened yet?", "这里不是仓库，是灯塔下面的屋子。墙上的日历……灾变，还没发生？"),
        Line("BlackScreen_Voice_31106", "I remember now... I remember everything. This time, I'm going to make this island an iron fortress.", "我记得了……全都记得。这一次，我要把这座岛备成铁桶。"),
        Line("BlackScreen_Voice_40104", "There's an old lighthouse on the island across the water. It's been empty for years. Thick walls, a yard, and the sea on every side.", "对岸的岛上有座旧灯塔，空了好些年。墙厚，有院子，四面都是海。"),
        Line("BlackScreen_Voice_40111", "In times of danger, you want water between you and the city.", "人在危险的时候，总想和城里隔着一片水。"),
        Line("BlackScreen_Voice_40112", "The old lighthouse on the island...", "岛上的旧灯塔……"),
        Line("Event_EventDes_48021", MorningSky.En, MorningSky.Zh),
        Line("Event_EventDesTaskEnd_48021", MorningSky.En, MorningSky.Zh),
        Line("Event_EventDes_48024", LastLight.En, LastLight.Zh),
        Line("Event_EventDesTaskEnd_48024", LastLight.En, LastLight.Zh),
        Line("Event_Info_48024", "There isn't a single light left on the far shore. Yours is the only one still lit.", "对岸一盏灯都没有了，只有你这儿还亮着。"),
        Line("Event_Name_48031", "Endless: Only This Island", "无尽·只剩这座岛"),
        Line("Event_EventDes_48031", LastPlace.En, LastPlace.Zh),
        Line("Event_EventDesTaskEnd_48031", LastPlace.En, LastPlace.Zh),
    };

    private static HomeText Line(string gameKey, string en, string zh) => new(gameKey, "LighthouseHome_" + gameKey, new Phrase(en, zh));
}
