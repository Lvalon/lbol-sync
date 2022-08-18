using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class HuashanQingjing : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (IsUpgraded)
		{
			Vulnerable vulnerable = Battle.Player.GetStatusEffect<Vulnerable>();
			if (vulnerable != null)
			{
				yield return PerformAction.Sfx("JingHua");
				yield return new RemoveStatusEffectAction(vulnerable);
			}
		}
	}
}
