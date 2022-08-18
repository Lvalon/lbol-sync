using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class KnifeRecursionSe : StatusEffect
{
	public ManaGroup ManaC => ManaGroup.Colorlesses(Level);

	public ManaGroup ManaCBrief => ManaGroup.Colorlesses(1);

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarting, OnTurnStarting);
	}

	private IEnumerable<BattleAction> OnTurnStarting(UnitEventArgs args)
	{
		yield return new GainManaAction(ManaC);
		NotifyActivating();
		if (Level >= 16)
		{
			Level = 1;
			List<Card> list = Battle.ExileZone.Where((Card card) => card is Knife).ToList();
			foreach (Card item in list)
			{
				yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Random);
			}
		}
		else
		{
			Level += Level;
		}
	}
}
