using JetBrains.Annotations;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class CirnoG : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		Battle.CardExtraGrowAmount += Value1;
	}
}
