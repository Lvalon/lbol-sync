using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class FastAttack : StatusEffect
{
	private bool _active;

	private List<int> _chatIndicator;

	private bool Active
	{
		get
		{
			return _active;
		}
		set
		{
			_active = value;
			Highlight = value;
		}
	}

	protected override string GetBaseDescription()
	{
		if (!Active)
		{
			return ExtraDescription;
		}
		return base.GetBaseDescription();
	}

	protected override void OnAdded(Unit unit)
	{
		if (unit is PlayerUnit)
		{
			Debug.LogError(DebugName + " should not apply to player unit.");
		}
		HandleOwnerEvent(Owner.TurnEnded, (UnitEventArgs _) =>
		{
			Active = true;
		});
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		if (Random.Range(0f, 1f) > 0.5f)
		{
			_chatIndicator = new List<int> { 1, 2 };
		}
		else
		{
			_chatIndicator = new List<int> { 2, 1 };
		}
		Active = true;
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Battle.Player.IsInTurn && Active)
		{
			Active = false;
			NotifyActivating();
			List<int> chatIndicator = _chatIndicator;
			if (chatIndicator != null && chatIndicator.Count > 0)
			{
				int num = _chatIndicator.First();
				_chatIndicator.Remove(num);
				yield return PerformAction.Chat(Owner, $"Chat.YaTiangou{num}".LocalizeWithChar(GameRun), 3f, 0.3f);
			}
			string gunName = ((Level >= 15) ? "鸦天狗触发B" : "鸦天狗触发");
			DamageAction damageaction = new DamageAction(Owner, Battle.Player, DamageInfo.Attack(Level), gunName);
			yield return damageaction;
			yield return new StatisticalTotalDamageAction(new DamageAction[1] { damageaction });
		}
	}
}
