using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Helpers;

namespace LBoL.Core.Units;

[Localizable]
public abstract class UltimateSkill : GameEntity
{
	internal sealed class UsDescriptionWrapper : GameEntityDescriptionWrapper
	{
		private readonly UltimateSkill _us;

		public UsDescriptionWrapper(UltimateSkill us)
			: base(us)
		{
			_us = us;
		}

		protected override object Decorate(object value)
		{
			if (!(value is DamageInfo damageInfo))
			{
				if (!(value is BlockInfo blockInfo))
				{
					if (value is ShieldInfo shieldInfo)
					{
						if (_us.Battle == null)
						{
							return UiUtils.WrapNormalValue(shieldInfo.Shield);
						}
						int item = _us.Battle.CalculateBlockShield(_us, 0f, shieldInfo.Shield).shield;
						return UiUtils.WrapFluctuatedValue(shieldInfo.Shield, item);
					}
					return base.Decorate(value);
				}
				if (_us.Battle == null)
				{
					return UiUtils.WrapNormalValue(blockInfo.Block);
				}
				int item2 = _us.Battle.CalculateBlockShield(_us, blockInfo.Block, 0f).block;
				return UiUtils.WrapFluctuatedValue(blockInfo.Block, item2);
			}
			if (_us.Battle == null)
			{
				return UiUtils.WrapNormalValue((int)damageInfo.Damage);
			}
			int value2 = _us.Battle.CalculateDamage(_us, _us.Battle.Player, _us.PendingTarget, damageInfo);
			return UiUtils.WrapFluctuatedValue((int)damageInfo.Damage, value2);
		}
	}

	private readonly WeakReference<PlayerUnit> _owner = new WeakReference<PlayerUnit>(null);

	private Unit _pendingTarget;

	internal override GameEventPriority DefaultEventPriority => (GameEventPriority)Config.Order;

	public UltimateSkillConfig Config { get; private set; }

	protected internal PlayerUnit Owner
	{
		get
		{
			if (!_owner.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		set
		{
			_owner.SetTarget(value);
		}
	}

	public BattleController Battle => Owner?.Battle;

	public int PowerCost => Config.PowerCost;

	public bool TurnRepeatable => UsRepeatableType == UsRepeatableType.FreeToUse;

	public bool BattleRepeatable
	{
		get
		{
			UsRepeatableType usRepeatableType = UsRepeatableType;
			return usRepeatableType == UsRepeatableType.FreeToUse || usRepeatableType == UsRepeatableType.OncePerTurn;
		}
	}

	public UsRepeatableType UsRepeatableType => Config.RepeatableType;

	public string GunName { get; protected set; }

	public int PowerPerLevel => Config.PowerPerLevel;

	public int MaxPowerLevel => Config.MaxPowerLevel;

	[UsedImplicitly]
	public virtual DamageInfo Damage => DamageInfo.Attack(Config.Damage, isAccuracy: true);

	[UsedImplicitly]
	public int Value1 => Config.Value1;

	[UsedImplicitly]
	public int Value2 => Config.Value2;

	[UsedImplicitly]
	[LocalizeProperty(IsRequired = false)]
	public string Title { get; internal set; }

	[UsedImplicitly]
	[LocalizeProperty(IsRequired = false)]
	public string Content { get; internal set; }

	public bool TurnAvailable { get; internal set; }

	public bool BattleAvailable { get; internal set; }

	public bool Available
	{
		get
		{
			if (TurnAvailable)
			{
				return BattleAvailable;
			}
			return false;
		}
	}

	public TargetType TargetType { get; protected set; }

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

	public override void Relocalize()
	{
		TypeFactory<UltimateSkill>.Localize(this);
	}

	public override void Initialize()
	{
		base.Initialize();
		Config = UltimateSkillConfig.FromId(Id);
		if (Config == null)
		{
			throw new InvalidDataException("Cannot find ultimate-skill config for <" + Id + ">");
		}
	}

	internal override GameEntityDescriptionWrapper CreateDescriptionWrapper()
	{
		return new UsDescriptionWrapper(this);
	}

	internal IEnumerable<BattleAction> GetActions(UnitSelector selector, IList<DamageAction> damageActions)
	{
		foreach (BattleAction item2 in Actions(selector))
		{
			if (item2 is DamageAction item)
			{
				damageActions.Add(item);
			}
			yield return item2;
		}
	}

	protected abstract IEnumerable<BattleAction> Actions(UnitSelector selector);

	public IEnumerable<IDisplayWord> EnumerateDisplayWords(bool verbose)
	{
		return Library.InternalEnumerateDisplayWords(GameRun, Config.Keywords, Config.RelativeEffects, verbose);
	}

	public IEnumerable<Card> EnumerateRelativeCards()
	{
		IReadOnlyList<string> readOnlyList = Config.RelativeCards ?? Array.Empty<string>();
		foreach (string item in readOnlyList)
		{
			Card card;
			if (item.Last() == '+')
			{
				int length = item.Length - 1 - 0;
				card = Library.CreateCard(item.Substring(0, length));
				card.Upgrade();
			}
			else
			{
				card = Library.CreateCard(item);
			}
			card.GameRun = GameRun;
			yield return card;
		}
	}
}
