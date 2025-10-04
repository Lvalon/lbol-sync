using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.PlayerUnits;

[UsedImplicitly]
public sealed class Koishi : PlayerUnit
{
	public override bool IsSteamRichPresenceCharacter => true;
}
