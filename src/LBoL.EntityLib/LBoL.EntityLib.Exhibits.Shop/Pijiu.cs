using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Adventure;

namespace LBoL.EntityLib.Exhibits.Shop;

[UsedImplicitly]
public sealed class Pijiu : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		base.OnGain(player);
		List<Card> cards = new List<Card> { Library.CreateCard<Xiaozhuo>() };
		GameRun.AddDeckCards(cards);
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		yield return new ApplyStatusEffectAction<TempFirepower>(Owner, Value1);
	}
}
