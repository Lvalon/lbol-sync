using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class CSakuyaWU2 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new ApplyStatusEffectAction<Weak>(selector.GetEnemy(Battle), null, Value1);
		if (Battle.DrawZone.Count > Battle.DiscardZone.Count)
		{
			yield return new ApplyStatusEffectAction<TempFirepowerNegative>(selector.GetEnemy(Battle), Value2);
		}
	}
}
