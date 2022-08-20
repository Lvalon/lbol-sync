using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core.Attributes;
using UnityEngine;

namespace LBoL.Core.Units;

[Localizable]
public abstract class PlayerUnit : Unit
{
	private readonly List<Exhibit> _exhibits = new List<Exhibit>();

	public PlayerUnitConfig Config { get; private set; }

	public string ModelName
	{
		get
		{
			if (!Config.ModleName.IsNullOrEmpty())
			{
				return Config.ModleName;
			}
			return Id;
		}
	}

	[LocalizeProperty(Name = "ShortName", IsRequired = false)]
	public string BaseShortName
	{
		get;
		[UsedImplicitly]
		internal set;
	}

	public string ShortName
	{
		get
		{
			if (!BaseShortName.IsNullOrEmpty())
			{
				return BaseShortName;
			}
			return Name;
		}
	}

	[LocalizeProperty(Name = "FullName", IsRequired = false)]
	public string BaseFullName
	{
		get;
		[UsedImplicitly]
		internal set;
	}

	public string FullName
	{
		get
		{
			if (!BaseFullName.IsNullOrEmpty())
			{
				return BaseFullName;
			}
			return Name;
		}
	}

	[LocalizeProperty]
	public string Title
	{
		get;
		[UsedImplicitly]
		internal set;
	}

	public override string NarrativeName
	{
		get
		{
			string name = Name;
			string narrativeColor = Config.NarrativeColor;
			if (narrativeColor == null)
			{
				return name;
			}
			return "<color=" + narrativeColor + ">" + name + "</color>";
		}
	}

	public string NarrativeShortName
	{
		get
		{
			string shortName = ShortName;
			string narrativeColor = Config.NarrativeColor;
			if (narrativeColor == null)
			{
				return shortName;
			}
			return "<color=" + narrativeColor + ">" + shortName + "</color>";
		}
	}

	public string NarrativeFullName
	{
		get
		{
			string fullName = FullName;
			string narrativeColor = Config.NarrativeColor;
			if (narrativeColor == null)
			{
				return fullName;
			}
			return "<color=" + narrativeColor + ">" + fullName + "</color>";
		}
	}

	internal override GameEventPriority DefaultEventPriority => (GameEventPriority)Config.Order;

	public bool HasUs => Us != null;

	public UltimateSkill Us { get; private set; }

	public int Power { get; internal set; }

	public int PowerLevel => Power / PowerPerLevel;

	public int PowerRemainder => Power % PowerPerLevel;

	public int PowerPerLevel => (Us ?? throw new InvalidOperationException("Player " + Name + "(" + Id + ") has no US")).PowerPerLevel;

	public int MaxPowerLevel => (Us ?? throw new InvalidOperationException("Player " + Name + "(" + Id + ") has no US")).MaxPowerLevel;

	public int MaxPower => MaxPowerLevel * PowerPerLevel;

	public IReadOnlyList<Exhibit> Exhibits => _exhibits.AsReadOnly();

	public new IPlayerUnitView View { get; private set; }

	public GameEvent<ExhibitEventArgs> ExhibitAdding { get; } = new GameEvent<ExhibitEventArgs>();

	public GameEvent<ExhibitEventArgs> ExhibitAdded { get; } = new GameEvent<ExhibitEventArgs>();

	public GameEvent<ExhibitEventArgs> ExhibitRemoving { get; } = new GameEvent<ExhibitEventArgs>();

	public GameEvent<ExhibitEventArgs> ExhibitRemoved { get; } = new GameEvent<ExhibitEventArgs>();

	public GameEvent<PowerEventArgs> PowerGained { get; } = new GameEvent<PowerEventArgs>();

	public GameEvent<PowerEventArgs> PowerConsumed { get; } = new GameEvent<PowerEventArgs>();

	public GameEvent<PowerEventArgs> PowerLost { get; } = new GameEvent<PowerEventArgs>();

	public override void Relocalize()
	{
		TypeFactory<PlayerUnit>.Localize(this);
	}

	public override void Initialize()
	{
		base.Initialize();
		Config = PlayerUnitConfig.FromId(Id);
		if (Config == null)
		{
			throw new InvalidDataException("Cannot find player-unit config for <" + Id + ">");
		}
		SetMaxHp(Config.MaxHp, Config.MaxHp);
		Power = Config.InitialPower;
	}

	internal int GainPower(int power)
	{
		if (power < 0)
		{
			throw new InvalidOperationException($"Cannot gain negative power = {power}");
		}
		int num = Math.Min(MaxPower - Power, power);
		Power += num;
		return num;
	}

	internal void ConsumePower(int power)
	{
		if (power < 0)
		{
			throw new InvalidOperationException($"Cannot consume negative power = {power}");
		}
		if (power > Power)
		{
			throw new InvalidCastException($"Cannot afford energy {power} with power = {Power}");
		}
		Power -= power;
	}

	internal int LosePower(int power)
	{
		if (power < 0)
		{
			throw new InvalidOperationException($"Cannot lose negative power = {power}");
		}
		int num = Math.Min(Power, power);
		Power -= num;
		return num;
	}

	public void SetUs(UltimateSkill us)
	{
		if (Us != null)
		{
			throw new InvalidOperationException(Name + " already has US " + Us.Name);
		}
		Us = us;
		us.Owner = this;
	}

	public Exhibit GetExhibit(Type type)
	{
		return _exhibits.FirstOrDefault((Exhibit exhibit) => exhibit.GetType() == type);
	}

	public T GetExhibit<T>() where T : Exhibit
	{
		return (T)GetExhibit(typeof(T));
	}

	public bool HasExhibit(string id)
	{
		Type type = TypeFactory<Exhibit>.GetType(id);
		if (type != null)
		{
			return HasExhibit(type);
		}
		Debug.LogError("Cannot find exhibit type '" + id + "'");
		return false;
	}

	public bool HasExhibit(Type type)
	{
		return _exhibits.Any((Exhibit exhibit) => exhibit.GetType() == type);
	}

	public bool HasExhibit<T>() where T : Exhibit
	{
		return HasExhibit(typeof(T));
	}

	public bool HasExhibit(Exhibit exhibit)
	{
		return _exhibits.Contains(exhibit);
	}

	internal void UnsafeAddExhibit(Exhibit exhibit)
	{
		exhibit.Owner = this;
		exhibit.TriggerAdding(this);
		_exhibits.Add(exhibit);
		exhibit.TriggerAdded(this);
	}

	internal void AddExhibit(Exhibit exhibit)
	{
		if (HasExhibit(exhibit.GetType()))
		{
			throw new ArgumentException("Cannot add duplicated Exhibit.", "exhibit");
		}
		UnsafeAddExhibit(exhibit);
	}

	internal bool TryAddExhibit(Exhibit exhibit)
	{
		if (HasExhibit(exhibit.GetType()))
		{
			return false;
		}
		UnsafeAddExhibit(exhibit);
		return true;
	}

	internal void InternalRemoveExhibit(Exhibit exhibit)
	{
		exhibit.TriggerRemoving(this);
		_exhibits.Remove(exhibit);
		exhibit.TriggerRemoved(this);
		exhibit.Owner = null;
	}

	internal void RemoveExhibit(Exhibit exhibit)
	{
		if (!_exhibits.Contains(exhibit))
		{
			throw new ArgumentException("Exhibit is not owned by the unit.", "exhibit");
		}
		InternalRemoveExhibit(exhibit);
	}

	internal void RemoveExhibit<T>() where T : Exhibit
	{
		if (!HasExhibit<T>())
		{
			throw new ArgumentException("Exhibit type is not owned by the unit.", "T");
		}
		InternalRemoveExhibit(GetExhibit<T>());
	}

	internal bool TryRemoveExhibit(Exhibit exhibit)
	{
		if (!_exhibits.Contains(exhibit))
		{
			return false;
		}
		InternalRemoveExhibit(exhibit);
		return true;
	}

	internal bool TryRemoveExhibit<T>() where T : Exhibit
	{
		if (!HasExhibit<T>())
		{
			return false;
		}
		InternalRemoveExhibit(GetExhibit<T>());
		return true;
	}

	internal void ClearExhibits()
	{
		_exhibits.Clear();
	}

	public override void SetView(IUnitView view)
	{
		base.SetView(view);
		if (view is IPlayerUnitView view2)
		{
			View = view2;
		}
	}
}
