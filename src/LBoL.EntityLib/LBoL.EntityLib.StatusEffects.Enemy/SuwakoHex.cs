using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class SuwakoHex : StatusEffect
{
	private bool _active;

	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!_active)
		{
			return ExtraDescription;
		}
		return base.GetBaseDescription();
	}

	protected override void OnAdded(Unit unit)
	{
		_active = true;
		HandleOwnerEvent(Owner.TurnEnded, (UnitEventArgs _) =>
		{
			_active = true;
		});
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd || !_active)
		{
			yield break;
		}
		List<Card> cards = Battle.HandZone.Where((Card card2) => !(card2 is Frog)).ToList();
		if (cards.Count > 0)
		{
			_active = false;
			yield return PerformAction.Wait(0.2f, unscale: true);
			NotifyActivating();
			yield return PerformAction.UiSound("Frog");
			Card[] array = cards.SampleManyOrAll(Level, GameRun.EnemyBattleRng);
			Card[] array2 = array;
			foreach (Card card in array2)
			{
				Frog frog = Library.CreateCard<Frog>();
				frog.OriginalCard = card;
				yield return new TransformCardAction(card, frog);
			}
		}
	}
}
