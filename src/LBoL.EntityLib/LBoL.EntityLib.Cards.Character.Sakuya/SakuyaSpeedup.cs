using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaSpeedup : Card
{
	public override ManaGroup? PlentifulMana => Mana;

	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!PlentifulHappenThisTurn)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		TimeAuraSe statusEffect = Battle.Player.GetStatusEffect<TimeAuraSe>();
		if (statusEffect != null)
		{
			yield return BuffAction<TimeAuraSe>(statusEffect.Level);
		}
	}
}
