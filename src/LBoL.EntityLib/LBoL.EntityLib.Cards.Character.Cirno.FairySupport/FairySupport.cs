using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public class FairySupport : Card
{
	private int TurnEndTimes => 1 + (Battle.Player.HasStatusEffect<MinengZhuruSe>() ? Battle.Player.GetStatusEffect<MinengZhuruSe>().Level : 0);

	private int TriggerTimes => 2;

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.CardDrawn, OnCardDrawn);
		ReactBattleEvent(Battle.CardsAddedToHand, OnCardsAddedToHand);
		ReactBattleEvent(Battle.CardMoved, OnCardMoved);
		ReactBattleEvent(Battle.Player.TurnEnded, OnTurnEnded);
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		if (Zone != CardZone.Hand)
		{
			yield break;
		}
		NotifyActivating();
		foreach (BattleAction item in FairySupportActions(TurnEndTimes))
		{
			yield return item;
		}
	}

	private IEnumerable<BattleAction> OnCardsAddedToHand(CardsEventArgs args)
	{
		if (Zone != CardZone.Hand || Battle.HandZone.Count <= 9)
		{
			yield break;
		}
		NotifyActivating();
		foreach (BattleAction item in FairySupportActions(TriggerTimes))
		{
			yield return item;
		}
		yield return new ExileCardAction(this);
	}

	private IEnumerable<BattleAction> OnCardMoved(CardMovingEventArgs args)
	{
		if (Zone != CardZone.Hand || Battle.HandZone.Count <= 9)
		{
			yield break;
		}
		NotifyActivating();
		foreach (BattleAction item in FairySupportActions(TriggerTimes))
		{
			yield return item;
		}
		yield return new ExileCardAction(this);
	}

	private IEnumerable<BattleAction> OnCardDrawn(CardEventArgs args)
	{
		if (Zone != CardZone.Hand || Battle.HandZone.Count <= 9)
		{
			yield break;
		}
		NotifyActivating();
		foreach (BattleAction item in FairySupportActions(TriggerTimes))
		{
			yield return item;
		}
		yield return new ExileCardAction(this);
	}

	public IEnumerable<BattleAction> TriggerFairySupportActions(int times)
	{
		NotifyActivating();
		foreach (BattleAction item in FairySupportActions(TriggerTimes))
		{
			yield return item;
		}
	}

	protected virtual IEnumerable<BattleAction> FairySupportActions(int times)
	{
		return null;
	}
}
