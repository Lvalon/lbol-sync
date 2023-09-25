using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class Chaowo : StatusEffect
{
	private bool _cardUsed;

	[UsedImplicitly]
	public ManaGroup Mana { get; set; } = ManaGroup.Philosophies(3);

	protected override void OnAdded(Unit unit)
	{
		_cardUsed = false;
		HandleOwnerEvent(Battle.CardUsing, OnCardUsing);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
		Benwo statusEffect = unit.GetStatusEffect<Benwo>();
		if (statusEffect != null)
		{
			React(new RemoveStatusEffectAction(statusEffect));
		}
		Dunwu statusEffect2 = unit.GetStatusEffect<Dunwu>();
		if (statusEffect2 != null)
		{
			React(new RemoveStatusEffectAction(statusEffect2));
		}
	}

	private void OnCardUsing(CardUsingEventArgs args)
	{
		_cardUsed = true;
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (_cardUsed && args.Card.CardType == CardType.Ability)
		{
			React(new RemoveStatusEffectAction(this));
		}
		_cardUsed = false;
	}

	public override bool Stack(StatusEffect other)
	{
		bool result = base.Stack(other);
		_cardUsed = false;
		return result;
	}

	protected override void OnRemoved(Unit unit)
	{
		if (!Battle.BattleShouldEnd)
		{
			React(new GainManaAction(Mana));
		}
	}
}
