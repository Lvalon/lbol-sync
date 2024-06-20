using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class MoodEnlight : Mood
{
	[UsedImplicitly]
	public ManaGroup Mana { get; set; } = ManaGroup.Philosophies(3);

	public override bool ForceNotShowDownText => true;

	public override string UnitEffectName => "DunwuLoop";

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.Player.TurnEnded, OnTurnEnded);
		React(FirstGain(Level));
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new DrawCardAction();
		}
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}

	public override bool Stack(StatusEffect other)
	{
		React(StackGain(other.Level));
		return base.Stack(other);
	}

	private IEnumerable<BattleAction> FirstGain(int level = 1)
	{
		yield return new GainManaAction(Mana * level);
	}

	private IEnumerable<BattleAction> StackGain(int level = 1)
	{
		yield return new GainManaAction(Mana * level);
	}
}
