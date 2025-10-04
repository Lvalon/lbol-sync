using System;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;

namespace LBoL.Presentation.UI;

public class UiPanelBase : UiBase, IInteractablePanel
{
	private readonly GameEventHandlerHolder _handlerHolder = new GameEventHandlerHolder();

	private readonly GameEventHandlerHolder _battleHandlerHolder = new GameEventHandlerHolder();

	private readonly WeakReference<GameRunController> _gameRun = new WeakReference<GameRunController>(null);

	private readonly WeakReference<BattleController> _battle = new WeakReference<BattleController>(null);

	public virtual PanelLayer Layer => PanelLayer.Normal;

	protected GameRunController GameRun
	{
		get
		{
			if (!_gameRun.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		private set
		{
			_gameRun.SetTarget(value);
		}
	}

	protected BattleController Battle
	{
		get
		{
			if (!_battle.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		private set
		{
			_battle.SetTarget(value);
		}
	}

	public void Hide()
	{
		Hide(transition: true);
	}

	public void Hide(bool transition)
	{
		if ((bool)this && IsVisible)
		{
			Singleton<GamepadNavigationManager>.Instance.SetAvailable(value: false);
			KillTransitionIn();
			OnHiding();
			if (transition)
			{
				DoTransitionOut();
			}
			else
			{
				OnTransitionOutFinished();
			}
			IsVisible = false;
		}
	}

	protected void HandleGameRunEvent<T>(GameEvent<T> e, GameEventHandler<T> action) where T : GameEventArgs
	{
		_handlerHolder.HandleEvent(e, action, GameEventPriority.Lowest);
	}

	protected void HandleBattleEvent<T>(GameEvent<T> e, GameEventHandler<T> action) where T : GameEventArgs
	{
		_battleHandlerHolder.HandleEvent(e, action, GameEventPriority.Lowest);
	}

	internal void EnterGameRun(GameRunController gameRun)
	{
		if (GameRun != null)
		{
			throw new InvalidOperationException("Cannot enter game-run while already in game-run");
		}
		GameRun = gameRun;
		OnEnterGameRun();
	}

	internal void LeaveGameRun()
	{
		if (GameRun == null)
		{
			throw new InvalidOperationException("Cannot leave game-run while not in game-run");
		}
		OnLeaveGameRun();
		_handlerHolder.ClearEventHandlers();
		GameRun = null;
	}

	protected virtual void OnEnterGameRun()
	{
	}

	protected virtual void OnLeaveGameRun()
	{
	}

	internal void EnterBattle(BattleController battle)
	{
		Battle = battle;
		OnEnterBattle();
	}

	internal void LeaveBattle()
	{
		OnLeaveBattle();
		_battleHandlerHolder.ClearEventHandlers();
		Battle = null;
	}

	protected virtual void OnEnterBattle()
	{
	}

	protected virtual void OnLeaveBattle()
	{
	}

	public string GetPanelName()
	{
		string text = gameObject.name;
		if (!text.Contains("(clone)", StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		return text.Replace("(clone)", "", StringComparison.OrdinalIgnoreCase).Trim();
	}

	public GameObject GetGameObject()
	{
		return gameObject;
	}

	protected sealed override void OnTransitionInFinished()
	{
		base.OnTransitionInFinished();
		if (!enableGamepadInputInTransitionIn)
		{
			Singleton<GamepadNavigationManager>.Instance.AddPanel(this);
			Singleton<GamepadNavigationManager>.Instance.SetAvailable(value: true);
		}
		GamepadNavigationManager.RefreshSelection();
	}

	protected sealed override void OnTransitionOutFinished()
	{
		base.OnTransitionOutFinished();
		Singleton<GamepadNavigationManager>.Instance.RemovePanel(this);
		Singleton<GamepadNavigationManager>.Instance.SetAvailable(value: true);
		GamepadNavigationManager.RefreshSelection();
	}

	protected virtual void OnDestroy()
	{
		Singleton<GamepadNavigationManager>.Instance?.RemovePanel(this);
	}
}
