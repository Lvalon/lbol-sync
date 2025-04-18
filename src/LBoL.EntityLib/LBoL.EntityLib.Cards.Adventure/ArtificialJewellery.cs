using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Adventure;

[UsedImplicitly]
public sealed class ArtificialJewellery : Card
{
	public override bool UpgradeIsPositive => true;

	public override bool Negative => true;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (IsUpgraded)
		{
			yield return new GainManaAction(Mana);
			yield break;
		}
		ManaGroup value = ManaGroup.Single(ManaColors.Colors.Sample(GameRun.BattleRng));
		yield return new GainManaAction(value);
	}
}
