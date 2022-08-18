using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class RSakuyaW2 : Card
{
	public int shuffleTimes;

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Reshuffled, (GameEventArgs _) =>
		{
			if (Zone != CardZone.Exile)
			{
				shuffleTimes++;
				if (shuffleTimes >= Value1)
				{
					React(new ExileCardAction(this));
					if (IsUpgraded)
					{
						React(new AddCardsToDrawZoneAction(new Card[1] { Library.CreateCard<TRSakuyaW2>(IsUpgraded) }, DrawZoneTarget.Random));
					}
					else
					{
						React(new AddCardsToDrawZoneAction(new Card[1] { Library.CreateCard<TRSakuyaW2>() }, DrawZoneTarget.Random));
					}
					shuffleTimes = 0;
				}
			}
		});
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		shuffleTimes++;
	}

	public override BattleAction AfterUseAction()
	{
		if (shuffleTimes >= Value1)
		{
			React((LazySequencedReactor)AfterCardUsed);
			return new ExileCardAction(this);
		}
		NotifyChanged();
		if (IsExile)
		{
			return new ExileCardAction(this);
		}
		return new MoveCardAction(this, CardZone.Discard);
	}

	private IEnumerable<BattleAction> AfterCardUsed()
	{
		if (IsUpgraded)
		{
			yield return new AddCardsToDrawZoneAction(new Card[1] { Library.CreateCard<TRSakuyaW2>(IsUpgraded) }, DrawZoneTarget.Random);
		}
		else
		{
			yield return new AddCardsToDrawZoneAction(new Card[1] { Library.CreateCard<TRSakuyaW2>() }, DrawZoneTarget.Random);
		}
		shuffleTimes = 0;
	}
}
