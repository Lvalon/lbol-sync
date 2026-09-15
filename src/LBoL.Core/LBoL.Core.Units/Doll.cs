using System;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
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

	private int _deltaDamage;

	private int _magic;

	private readonly GameEventHandlerHolder _ownerHandlerHolder = new GameEventHandlerHolder();

	private readonly WeakReference<PlayerUnit> _owner = new WeakReference<PlayerUnit>(null);

	private Unit _pendingTarget;

	internal override GameEventPriority DefaultEventPriority => GameEventPriority.ConfigDefault;

	public DollConfig Config { get; protected set; }

	[UsedImplicitly]
	public virtual DamageInfo Damage => DamageInfo.Attack(ConfigDamage + DeltaDamage);

	public int DeltaDamage
	{
		get
		{
			return _deltaDamage;
		}
		set
		{
			if (_deltaDamage != value)
			{
				_deltaDamage = value;
				NotifyChanged();
			}
		}
	}

	public int ConfigDamage
	{
		get
		{
			int? damage = Config.Damage;
			if (damage.HasValue)
			{
				return damage.GetValueOrDefault();
			}
			throw new InvalidDataException("<" + DebugName + "> has empty damage config");
		}
	}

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

	public bool Usable => Config.Usable;

	public bool HasMagic => Config.HasMagic;

	public int InitialMagic => Config.InitialMagic;

	public int MagicCost => Config.MagicCost;

	public int MaxMagic => Config.MaxMagic;

	public ManaGroup Mana => Config.Mana ?? throw new InvalidDataException("<" + Id + "> has empty Mana config");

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

	public TargetType TargetType { get; protected set; }

	public string GunName { get; protected set; }

	public Unit PendingTarget
	{
		get
		{
			return _pendingTarget;
		}
		set
		{
			if (value != _pendingTarget)
			{
				_pendingTarget = value;
				NotifyChanged();
			}
		}
	}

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
		Magic = InitialMagic;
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
		if (Owner == null)
		{
			return damage.Damage.RoundToInt(MidpointRounding.AwayFromZero);
		}
		return Owner.Battle.CalculateDamage(this, Owner, null, damage);
	}

	protected int CalculateBlock(BlockInfo block)
	{
		if (Owner == null)
		{
			return block.Block;
		}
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
		if (HasMagic)
		{
			yield return new DollGainMagicAction(this, 1);
		}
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

	protected virtual IEnumerable<BattleAction> ActiveActions()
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

	public bool ConsumeMagic(int magic)
	{
		Magic -= magic;
		if (Magic >= 0)
		{
			return true;
		}
		Magic = 0;
		return false;
	}

	internal IEnumerable<BattleAction> GetActions(UnitSelector selector, IList<DamageAction> damageActions)
	{
		if (selector.Type == TargetType.SingleEnemy)
		{
			PendingTarget = selector.SelectedEnemy;
		}
		foreach (BattleAction item2 in Actions(selector))
		{
			if (item2 is DamageAction item)
			{
				damageActions.Add(item);
			}
			yield return item2;
		}
		PendingTarget = null;
	}

	protected abstract IEnumerable<BattleAction> Actions(UnitSelector selector);

	public virtual IEnumerable<BattleAction> OnRemove()
	{
		return null;
	}
}
