using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class MindPassion : StatusEffect
{
	private bool _loveReady;

	private bool _damageDealed;

	[UsedImplicitly]
	public int DamageRate { get; set; } = 2;

	public override string UnitEffectName => "BenwoLoop";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.CardUsing, OnCardUsing);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
		HandleOwnerEvent(Battle.AllEnemyTurnStarted, (GameEventArgs _) =>
		{
			React(new RemoveStatusEffectAction(this));
		});
		if (unit.TryGetStatusEffect<MindPeace>(out var statusEffect))
		{
			React(new RemoveStatusEffectAction(statusEffect));
		}
		if (unit.TryGetStatusEffect<MindEnlight>(out var statusEffect2))
		{
			React(new RemoveStatusEffectAction(statusEffect2));
		}
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (_damageDealed)
		{
			NotifyActivating();
			if (Owner.TryGetStatusEffect<Love>(out var statusEffect))
			{
				statusEffect.PayLove(1);
			}
			_damageDealed = false;
		}
	}

	private void OnCardUsing(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Attack && Owner.HasStatusEffect<Love>())
		{
			_loveReady = true;
		}
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.ActionSource is Card card && card.Config.Type == CardType.Attack)
		{
			DamageInfo damageInfo = args.DamageInfo;
			damageInfo.IsAccuracy = true;
			args.DamageInfo = damageInfo;
			args.AddModifier(this);
		}
		if (!_loveReady && (!Owner.HasStatusEffect<Love>() || _loveReady))
		{
			return;
		}
		if (args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(DamageRate);
			args.AddModifier(this);
			if (args.Cause != ActionCause.OnlyCalculate)
			{
				NotifyActivating();
			}
		}
		_damageDealed = true;
	}
}
