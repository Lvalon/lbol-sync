using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.PlayerUnits;

[UsedImplicitly]
public sealed class Cirno : PlayerUnit
{
	public override bool IsSteamRichPresenceCharacter => true;
}
