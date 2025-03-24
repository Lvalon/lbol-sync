using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class TheHermit : Card
{
	public override bool Triggered => IsForceCost;

	public override bool IsForceCost
	{
		get
		{
			if (Battle != null)
			{
				return Battle.Player.HasStatusEffect<MoodEpiphany>();
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new ScryAction(Scry);
		if (IsUpgraded)
		{
			Card card = Battle.DrawZone.FirstOrDefault();
			if (card != null && card.CanUpgradeAndPositive)
			{
				yield return new UpgradeCardAction(card);
			}
		}
		yield return new GainManaAction(Mana);
	}
}
