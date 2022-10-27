using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class TaiguGouyu : ShiningExhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		base.OnGain(player);
		GameRun.GainMaxHp(Value1);
	}
}
