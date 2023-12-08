using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Enemy;

[UsedImplicitly]
public sealed class Lunatic : Card
{
	[UsedImplicitly]
	public int LunaticCount
	{
		get
		{
			if (Battle != null)
			{
				return Battle.EnumerateAllCardsButExile().Count((Card card) => card is Lunatic);
			}
			return 0;
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnEnded, OnPlayerTurnEnded);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnded(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && LunaticCount >= Value1)
		{
			List<Card> list = (from card in Battle.EnumerateAllCardsButExile()
				where card is Lunatic
				select card).ToList();
			if (this == list.First())
			{
				yield return new ExileManyCardAction(list);
				yield return DamageAction.LoseLife(Battle.Player, Value2, "JunkoLunaticHit");
			}
		}
	}
}
