using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using Yarn;

namespace LBoL.EntityLib.Adventures.Common;

[AdventureInfo(WeighterType = typeof(PrismriverChaosWeighter))]
public sealed class PrismriverChaos : Adventure
{
	private class PrismriverChaosWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.CurrentStage.Level == 1 && gameRun.CurrentStation.Level < 5)
			{
				return 0f;
			}
			if (!gameRun.BaseDeckRemovable.Any())
			{
				return 0f;
			}
			return 1f;
		}
	}

	private Card _card;

	private List<Card> _cards;

	private int _damage = 3;

	protected override void InitVariables(IVariableStorage storage)
	{
		_card = (GameRun.BaseDeckNonbasic.Any() ? GameRun.BaseDeckNonbasic.Sample(GameRun.GameRunEventRng) : GameRun.BaseDeckRemovable.Sample(GameRun.GameRunEventRng));
		_cards = new List<Card> { _card };
		storage.SetValue("$damage", _damage);
		storage.SetValue("$card", _card.Id);
		storage.SetValue("$isUpgraded", _card.IsUpgraded);
	}

	[RuntimeCommand("removeCard", "")]
	public void RemoveCard()
	{
		GameRun.RemoveDeckCard(_card);
	}

	[RuntimeCommand("tolerate", "")]
	public void Tolerate()
	{
		GameRun.Damage(_damage, DamageType.HpLose, isSelf: false, triggerVisual: true, this);
		List<Card> source = GameRun.BaseDeckRemovable.Where((Card c) => !_cards.Contains(c) && c.Id != _card.Id).ToList();
		_card = (source.Any() ? source.Sample(GameRun.GameRunEventRng) : GameRun.BaseDeckRemovable.Sample(GameRun.GameRunEventRng));
		if (!_cards.Contains(_card))
		{
			_cards.Add(_card);
		}
		_damage++;
		Storage.SetValue("$damage", _damage);
		Storage.SetValue("$card", _card.Id);
		Storage.SetValue("$isUpgraded", _card.IsUpgraded);
	}
}
