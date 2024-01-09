using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Helpers;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

public sealed class SuperExtraTurn : StatusEffect
{
	private TurnStatus _status;

	private bool _playingEffect;

	public TurnStatus Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
			if (IsInExtraTurnByThis)
			{
				Count = Level;
			}
			ShowCount = IsInExtraTurnByThis;
		}
	}

	public bool IsInExtraTurnByThis => Status == TurnStatus.ExtraTurnByThis;

	[UsedImplicitly]
	public string StatusString => Status switch
	{
		TurnStatus.NaturalTurn => UiUtils.WrapByColor("Game.NaturalTurn".Localize(), GlobalConfig.UiGreen), 
		TurnStatus.ExtraTurn => UiUtils.WrapByColor("Game.ExtraTurn".Localize(), GlobalConfig.UiRed), 
		TurnStatus.OutTurn => UiUtils.WrapByColor("Game.OutTurn".Localize(), GlobalConfig.UiBlue), 
		TurnStatus.ExtraTurnByThis => UiUtils.WrapByColor("Game.ExtraTurn".Localize(), GlobalConfig.UiRed), 
		_ => throw new ArgumentOutOfRangeException(), 
	};

	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	public override string PreventCardUsageMessage => "ErrorChat.CardJinzi".Localize();

	protected override string GetBaseDescription()
	{
		if (!IsInExtraTurnByThis)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(Unit unit)
	{
		Limit = 0;
		if (Battle.Player.IsInTurn)
		{
			if (Battle.Player.IsExtraTurn)
			{
				Status = TurnStatus.ExtraTurn;
			}
			else
			{
				Status = TurnStatus.NaturalTurn;
				Limit = 1;
			}
		}
		else
		{
			Status = TurnStatus.OutTurn;
		}
		Count = Level;
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
		ReactOwnerEvent(Battle.Player.TurnEnded, OnPlayerTurnEnded);
	}

	public override bool Stack(StatusEffect other)
	{
		Count += other.Level;
		return base.Stack(other);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (IsInExtraTurnByThis)
		{
			Count = Level - Battle.TurnCardUsageHistory.Count;
		}
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarting(UnitEventArgs args)
	{
		if (IsInExtraTurnByThis && !_playingEffect)
		{
			_playingEffect = true;
			yield return PerformAction.Sfx("二重身回合开始");
			yield return PerformAction.Effect(Battle.Player, "JinziMirror", 0f, null, 0f, PerformAction.EffectBehavior.Add);
		}
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnded(UnitEventArgs args)
	{
		if (_playingEffect)
		{
			_playingEffect = false;
			yield return PerformAction.Effect(Battle.Player, "JinziMirror", 0f, null, 0f, PerformAction.EffectBehavior.DieOut);
		}
	}

	protected override void OnRemoving(Unit unit)
	{
		base.OnRemoving(unit);
		if (_playingEffect)
		{
			_playingEffect = false;
			React(PerformAction.Effect(Battle.Player, "JinziMirror", 0f, null, 0f, PerformAction.EffectBehavior.DieOut));
		}
	}

	public override bool ShouldPreventCardUsage(Card card)
	{
		if (IsInExtraTurnByThis)
		{
			return Count <= 0;
		}
		return false;
	}
}
