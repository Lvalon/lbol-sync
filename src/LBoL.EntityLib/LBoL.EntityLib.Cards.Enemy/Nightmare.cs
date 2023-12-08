using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;

namespace LBoL.EntityLib.Cards.Enemy;

[UsedImplicitly]
public sealed class Nightmare : Card
{
	[UsedImplicitly]
	public int NightmareCount
	{
		get
		{
			if (Battle != null)
			{
				return Battle.EnumerateAllCardsButExile().Count((Card card) => card is Nightmare);
			}
			return 0;
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.CardsAddedToHand, OnCardAdded);
		ReactBattleEvent(Battle.CardsAddedToDiscard, OnCardAdded);
		ReactBattleEvent(Battle.CardsAddedToDrawZone, OnCardAddedToDraw);
	}

	private IEnumerable<BattleAction> OnCardAddedToDraw(CardsAddingToDrawZoneEventArgs args)
	{
		return CheckCard();
	}

	private IEnumerable<BattleAction> OnCardAdded(CardsEventArgs args)
	{
		return CheckCard();
	}

	public IEnumerable<BattleAction> CheckCard()
	{
		if (Battle.BattleShouldEnd || NightmareCount < Value1)
		{
			yield break;
		}
		List<Card> nightmares = (from card in Battle.EnumerateAllCardsButExile()
			where card is Nightmare
			select card).ToList();
		if (this != nightmares.First())
		{
			yield break;
		}
		Doremy doremy = (Doremy)Battle.AllAliveEnemies.FirstOrDefault((EnemyUnit enemy) => enemy is Doremy);
		if (doremy != null)
		{
			foreach (BattleAction item in doremy.OnNightmareHappened())
			{
				yield return item;
			}
			yield return new ExileManyCardAction(nightmares);
			yield return new ForceKillAction(doremy, Battle.Player);
		}
		else
		{
			yield return new ExileManyCardAction(nightmares);
			yield return new ForceKillAction(Battle.Player, Battle.Player);
		}
	}
}
