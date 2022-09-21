using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Stations;
using UnityEngine;
using Yarn;

namespace LBoL.Core.Adventures;

public abstract class Adventure : IInitializable
{
	private readonly WeakReference<Station> _station = new WeakReference<Station>(null);

	private readonly WeakReference<Stage> _stage = new WeakReference<Stage>(null);

	private readonly WeakReference<GameRunController> _gameRun = new WeakReference<GameRunController>(null);

	public string Id { get; private set; }

	public string Title => TypeFactory<Adventure>.LocalizeProperty(Id, "Title", decorated: false, required: true);

	public AdventureConfig Config { get; private set; }

	public Station Station
	{
		get
		{
			if (!_station.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		private set
		{
			_station.SetTarget(value);
		}
	}

	public Stage Stage
	{
		get
		{
			if (!_stage.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		private set
		{
			_stage.SetTarget(value);
		}
	}

	public GameRunController GameRun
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

	public virtual string DialogName => GetType().Name;

	public IVariableStorage Storage { get; private set; }

	public void Initialize()
	{
		Id = GetType().Name;
		Config = AdventureConfig.FromId(Id);
		if (Config == null)
		{
			throw new InvalidDataException("Cannot find adventure config for <" + Id + ">");
		}
	}

	internal void SetStation(Station station)
	{
		Station = station;
		Stage stage = (Stage = station.Stage);
		GameRun = stage.GameRun;
	}

	public void SetStorage(IVariableStorage storage)
	{
		Storage = storage;
		InitVariables(storage);
	}

	protected virtual void InitVariables(IVariableStorage storage)
	{
	}

	[RuntimeCommand("damage", "")]
	[UsedImplicitly]
	public void Damage(int damage, bool isSelf = true)
	{
		GameRun.Damage(damage, DamageType.HpLose, isSelf, triggerVisual: true, this);
	}

	[RuntimeCommand("heal", "")]
	[UsedImplicitly]
	public void Heal(int heal, string audioName = null)
	{
		GameRun.Heal(heal, triggerVisual: true, audioName);
	}

	[RuntimeCommand("healPercentage", "")]
	[UsedImplicitly]
	public void HealPercentage(int percentage)
	{
		GameRun.Heal(Mathf.RoundToInt((float)(GameRun.Player.MaxHp * percentage) / 100f));
	}

	[RuntimeCommand("healToMax", "")]
	[UsedImplicitly]
	public void HealToMax(string audioName = null)
	{
		GameRun.HealToMaxHp(triggerVisual: true, audioName);
	}

	[RuntimeCommand("gainMaxHp", "")]
	[UsedImplicitly]
	public void GainMaxHp(int maxHp, bool stats = true)
	{
		GameRun.GainMaxHp(maxHp, triggerVisual: true, stats);
	}

	[RuntimeCommand("loseMaxHp", "")]
	[UsedImplicitly]
	public void LoseMaxHp(int maxHp)
	{
		GameRun.LoseMaxHp(maxHp, triggerVisual: true);
	}

	[RuntimeCommand("gainMoney", "")]
	[UsedImplicitly]
	public void GainMoney(int money)
	{
		GameRun.GainMoney(money, triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Vn
		});
	}

	[RuntimeCommand("consumeMoney", "")]
	[UsedImplicitly]
	public void ConsumeMoney(int money)
	{
		GameRun.ConsumeMoney(money);
	}

	[RuntimeCommand("loseMoney", "")]
	[UsedImplicitly]
	public void LoseMoney(int money)
	{
		GameRun.LoseMoney(money);
	}

	[RuntimeCommand("gainPower", "")]
	[UsedImplicitly]
	public void GainPower(int power)
	{
		GameRun.GainPower(power);
	}

	[RuntimeCommand("losePower", "")]
	[UsedImplicitly]
	public void LosePower(int power)
	{
		GameRun.LosePower(power);
	}

	[RuntimeCommand("gainCards", "")]
	[UsedImplicitly]
	public void GainCards(params string[] names)
	{
		GameRun.AddDeckCards(names.Select(Library.CreateCard), triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Vn,
			Index = -1
		});
	}

	[RuntimeCommand("gainExhibit", "")]
	[UsedImplicitly]
	public IEnumerator GainExhibitRunner(string name, int optionIndex = -1)
	{
		return GameRun.GainExhibitRunner(Library.CreateExhibit(name), triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Vn,
			Index = optionIndex
		});
	}

	[RuntimeCommand("loseExhibit", "")]
	[UsedImplicitly]
	public void LoseExhibit(string name)
	{
		Exhibit exhibit = GameRun.Player.GetExhibit(TypeFactory<Exhibit>.GetType(name));
		if (exhibit != null)
		{
			GameRun.LoseExhibit(exhibit, triggerVisual: true, removeFromRecord: true);
		}
		else
		{
			Debug.LogError("Cannot lose '" + name + "': no such exhibit");
		}
	}

	[RuntimeCommand("upgradeDeckCards", "")]
	[UsedImplicitly]
	public IEnumerator UpgradeDeckCards(string description, bool canCancel = false)
	{
		UpgradeCardInteraction interaction = new UpgradeCardInteraction(GameRun.BaseDeck.Where((Card c) => c.CanUpgrade))
		{
			CanCancel = canCancel,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		if (!interaction.IsCanceled)
		{
			GameRun.UpgradeDeckCards(new Card[1] { interaction.SelectedCard }, triggerVisual: true);
		}
	}

	[RuntimeCommand("removeDeckCards", "")]
	[UsedImplicitly]
	public IEnumerator RemoveDeckCards(string description, int min, int max, bool canCancel = false)
	{
		SelectCardInteraction interaction = new SelectCardInteraction(min, max, GameRun.BaseDeckWithOutUnremovable)
		{
			CanCancel = canCancel,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		if (!interaction.IsCanceled)
		{
			GameRun.RemoveDeckCards(interaction.SelectedCards, triggerVisual: true);
		}
	}

	[RuntimeCommand("removeDeckCard", "")]
	[UsedImplicitly]
	public IEnumerator RemoveDeckCards(string description, bool canCancel = false)
	{
		RemoveCardInteraction interaction = new RemoveCardInteraction(GameRun.BaseDeckWithOutUnremovable)
		{
			CanCancel = canCancel,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		if (!interaction.IsCanceled)
		{
			GameRun.RemoveDeckCards(new Card[1] { interaction.SelectedCard }, triggerVisual: true);
		}
	}

	[RuntimeCommand("morphDeckCard", "")]
	[UsedImplicitly]
	public IEnumerator MorphDeckCard(string description, bool canCancel = false)
	{
		List<Card> cards = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.CardType != CardType.Misfortune).ToList();
		RemoveCardInteraction interaction = new RemoveCardInteraction(cards)
		{
			CanCancel = canCancel,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		if (!interaction.IsCanceled)
		{
			GameRun.RemoveDeckCards(new Card[1] { interaction.SelectedCard }, triggerVisual: true);
		}
	}

	[RuntimeCommand("offerDeckCard", "")]
	[UsedImplicitly]
	public IEnumerator OfferDeckCard(string description, bool canCancel = false)
	{
		RemoveCardInteraction interaction = new RemoveCardInteraction(GameRun.BaseDeckWithOutUnremovable)
		{
			CanCancel = canCancel,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		if (!interaction.IsCanceled)
		{
			GameRun.RemoveDeckCards(new Card[1] { interaction.SelectedCard }, triggerVisual: true);
		}
		if (interaction.SelectedCard.CardType == CardType.Misfortune)
		{
			Storage.SetValue("$target", "Misfortune");
			yield break;
		}
		IVariableStorage storage = Storage;
		storage.SetValue("$target", interaction.SelectedCard.Config.Rarity switch
		{
			Rarity.Common => "Common", 
			Rarity.Uncommon => "Uncommon", 
			Rarity.Rare => "Rare", 
			_ => throw new ArgumentOutOfRangeException(), 
		});
	}

	[RuntimeCommand("selectCards", "")]
	[UsedImplicitly]
	public IEnumerator SelectCards(params string[] cardList)
	{
		List<Card> list = new List<Card>();
		foreach (string name in cardList)
		{
			list.Add(Library.CreateCard(name));
		}
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list, hasSlideInAnimation: true)
		{
			CanCancel = false
		};
		yield return GameRun.InteractionViewer.View(interaction);
		if (!interaction.IsCanceled)
		{
			List<Card> list2 = new List<Card>();
			list2.Add(interaction.SelectedCard);
			GameRun.AddDeckCards(list2, triggerVisual: true);
		}
	}

	[RuntimeCommand("generateEnemyRewards", "")]
	[UsedImplicitly]
	public void GenerateEnemyRewards()
	{
		Station.GenerateEnemyRewards();
	}

	[RuntimeCommand("generateEliteEnemyRewards", "")]
	[UsedImplicitly]
	public void GenerateEliteEnemyRewards()
	{
		Station.GenerateEliteEnemyRewards();
	}

	[RuntimeCommand("clearRewards", "")]
	[UsedImplicitly]
	public void ClearRewards()
	{
		Station.ClearRewards();
	}

	[RuntimeCommand("setGameRunFlag", "")]
	[UsedImplicitly]
	public void SetGameRunFlag(string flag)
	{
		GameRun.ExtraFlags.Add(flag);
	}

	[RuntimeCommand("clearGameRunFlag", "")]
	[UsedImplicitly]
	public void ClearGameRunFlag(string flag)
	{
		GameRun.ExtraFlags.Remove(flag);
	}
}
