using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.PlayerUnits;

[UsedImplicitly]
public sealed class Alice : PlayerUnit
{
	public override bool IsSteamRichPresenceCharacter => true;

	public override bool ShowDollSlotByDefault => true;
}
