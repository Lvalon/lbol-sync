using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class YouxiangWakeSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Empty;

	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	protected override string GetBaseDescription()
	{
		if (Count != 1)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		int count = Count - 1;
		Count = count;
		if (Count > 0)
		{
			yield break;
		}
		NotifyActivating();
		yield return new ApplyStatusEffectAction<Firepower>(Battle.Player, Level);
		if (Battle.DrawZone.Count > 0)
		{
			int max = Limit;
			for (int i = 1; i <= max; i++)
			{
				if (Battle.DrawZone.Count == 0)
				{
					break;
				}
				if (Battle.HandZone.Count == Battle.MaxHand)
				{
					break;
				}
				List<Card> list = Battle.DrawZone.Where((Card card2) => card2.CardType == CardType.Attack).ToList();
				if (list.Count > 0)
				{
					Card card = list.Sample(GameRun.BattleRng);
					card.SetTurnCost(Mana);
					yield return new MoveCardAction(card, CardZone.Hand);
				}
			}
		}
		yield return new RemoveStatusEffectAction(this);
	}
}
