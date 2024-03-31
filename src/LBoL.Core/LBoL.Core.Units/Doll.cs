using System;
using System.Collections.Generic;
using System.IO;
using LBoL.ConfigData;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using UnityEngine;

namespace LBoL.Core.Units;

public abstract class Doll : GameEntity
{
	private sealed class DollFormatWrapper : GameEntityFormatWrapper
	{
		private readonly Doll _doll;

		public DollFormatWrapper(Doll doll)
			: base(doll)
		{
			_doll = doll;
		}

		protected override object GetArgument(string key)
		{
			if (!(key == "OwnerName"))
			{
				return base.GetArgument(key);
			}
			return _doll.Owner?.GetName() ?? UnitNameTable.GetDefaultOwnerName();
		}

		protected override string FormatArgument(object arg, string format)
		{
			if (arg is DamageInfo damageInfo)
			{
				int num = (int)damageInfo.Damage;
				BattleController battle = _doll.Battle;
				if (battle == null)
				{
					return GameEntityFormatWrapper.WrappedFormatNumber(num, num, format);
				}
				int value = battle.CalculateDamage(_doll, battle.Player, null, damageInfo);
				return GameEntityFormatWrapper.WrappedFormatNumber(num, value, format);
			}
			return base.FormatArgument(arg, format);
		}
	}

	private int _magic;

	private readonly GameEventHandlerHolder _ownerHandlerHolder = new GameEventHandlerHolder();

	private readonly WeakReference<PlayerUnit> _owner = new WeakReference<PlayerUnit>(null);

	internal override GameEventPriority DefaultEventPriority => GameEventPriority.ConfigDefault;

	public DollConfig Config { get; protected set; }

	public int Value1
	{
		get
		{
			int value = Config.Value1 ?? throw new InvalidDataException(DebugName + " has no 'Value1' in config");
			return CalculateDollValue(value);
		}
	}

	public int Value2
	{
		get
		{
			int value = Config.Value2 ?? throw new InvalidDataException(DebugName + " has no 'Value2' in config");
			return CalculateDollValue(value);
		}
	}

	public int Magic
	{
		get
		{
			return _magic;
		}
		set
		{
			_magic = value;
			NotifyChanged();
		}
	}

	public int ActiveMagic => Config.ActiveMagic;

	public bool HasMagic => Config.HasMagic;

	public virtual int? UpCounter => null;

	public virtual Color UpCounterColor => Color.white;

	public virtual int? DownCounter => null;

	public virtual Color DownCounterColor => Color.white;

	public PlayerUnit Owner
	{
		get
		{
			if (!_owner.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		internal set
		{
			_owner.SetTarget(value);
		}
	}

	public BattleController Battle => Owner?.Battle;

	public bool Usable { get; set; }

	public event Action PassiveActivating;

	public event Action ActiveActivating;

	protected override string LocalizeProperty(string key, bool decorated = false, bool required = true)
	{
		return TypeFactory<Doll>.LocalizeProperty(Id, key, decorated, required);
	}

	public override void Initialize()
	{
		base.Initialize();
		Config = DollConfig.FromId(Id);
		if (Config == null)
		{
			throw new InvalidDataException("Cannot find doll config for <" + Id + ">");
		}
	}

	public IEnumerable<IDisplayWord> EnumerateDisplayWords(bool verbose)
	{
		return Library.InternalEnumerateDisplayWords(GameRun, Config.Keywords, Config.RelativeEffects, verbose);
	}

	internal override GameEntityFormatWrapper CreateFormatWrapper()
	{
		return new DollFormatWrapper(this);
	}

	protected int CalculateDamage(DamageInfo damage)
	{
		PlayerUnit owner = Owner;
		return owner.Battle.CalculateDamage(this, owner, null, damage);
	}

	protected int CalculateBlock(BlockInfo block)
	{
		return Owner.Battle.CalculateBlockShield(this, block.Block, 0f, block.Type).block;
	}

	protected int CalculateDollValue(int value)
	{
		return Owner?.Battle?.CalculateDollValue(this, value) ?? value;
	}

	protected void HandleOwnerEvent<T>(GameEvent<T> @event, GameEventHandler<T> handler, GameEventPriority priority) where T : GameEventArgs
	{
		_ownerHandlerHolder.HandleEvent(@event, handler, priority);
	}

	protected void HandleOwnerEvent<T>(GameEvent<T> @event, GameEventHandler<T> handler) where T : GameEventArgs
	{
		HandleOwnerEvent(@event, handler, DefaultEventPriority);
	}

	protected void ReactOwnerEvent<TEventArgs>(GameEvent<TEventArgs> @event, EventSequencedReactor<TEventArgs> reactor, GameEventPriority priority) where TEventArgs : GameEventArgs
	{
		HandleOwnerEvent(@event, (TEventArgs args) =>
		{
			React(reactor(args));
		}, priority);
	}

	protected void ReactOwnerEvent<TEventArgs>(GameEvent<TEventArgs> @event, EventSequencedReactor<TEventArgs> reactor) where TEventArgs : GameEventArgs
	{
		ReactOwnerEvent(@event, reactor, DefaultEventPriority);
	}

	internal void TriggerAdding(PlayerUnit owner)
	{
		OnAdding(owner);
	}

	internal void TriggerAdded(PlayerUnit owner)
	{
		OnAdded(owner);
	}

	internal void TriggerRemoving(PlayerUnit owner)
	{
		OnRemoving(owner);
	}

	internal void TriggerRemoved(PlayerUnit owner)
	{
		OnRemoved(owner);
		_ownerHandlerHolder.ClearEventHandlers();
	}

	protected virtual void OnAdding(PlayerUnit owner)
	{
	}

	protected virtual void OnAdded(PlayerUnit owner)
	{
	}

	protected virtual void OnRemoving(PlayerUnit owner)
	{
	}

	protected virtual void OnRemoved(PlayerUnit owner)
	{
	}

	internal IEnumerable<BattleAction> GetPassiveActions(List<DamageAction> damageActions)
	{
		if (PassiveActions() == null)
		{
			yield break;
		}
		foreach (BattleAction item2 in PassiveActions())
		{
			if (item2 is DamageAction item)
			{
				damageActions.Add(item);
			}
			yield return item2;
		}
	}

	protected virtual IEnumerable<BattleAction> PassiveActions()
	{
		return null;
	}

	internal IEnumerable<BattleAction> GetActiveActions(List<DamageAction> damageActions)
	{
		foreach (BattleAction item2 in ActiveActions())
		{
			if (item2 is DamageAction item)
			{
				damageActions.Add(item);
			}
			yield return item2;
		}
	}

	protected abstract IEnumerable<BattleAction> ActiveActions();

	internal IEnumerable<BattleAction> GetUseActions(List<DamageAction> damageActions)
	{
		foreach (BattleAction item2 in UseActions())
		{
			if (item2 is DamageAction item)
			{
				damageActions.Add(item);
			}
			yield return item2;
		}
	}

	protected virtual IEnumerable<BattleAction> UseActions()
	{
		return null;
	}

	protected void NotifyPassiveActivating()
	{
		PassiveActivating?.Invoke();
	}

	protected void NotifyActiveActivating()
	{
		ActiveActivating?.Invoke();
	}
}
