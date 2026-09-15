using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Attributes;
using LBoL.Core.Cards;
using LBoL.Core.SaveData;
using UnityEngine;

namespace LBoL.Core.Stations;

[Localizable]
public abstract class Station
{
	private readonly WeakReference<GameRunController> _gameRun = new WeakReference<GameRunController>(null);

	private readonly WeakReference<Stage> _stage = new WeakReference<Stage>(null);

	public int? RewardsReplaceWithMoney;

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
		internal set
		{
			_gameRun.SetTarget(value);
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
		set
		{
			_stage.SetTarget(value);
		}
	}

	public int Level { get; set; }

	public int Act { get; set; }

	public bool IsStageEnd { get; set; }

	public bool IsNormalEnd { get; set; }

	public bool IsTrueEnd { get; set; }

	public abstract StationType Type { get; }

	public List<StationReward> Rewards { get; } = new List<StationReward>();

	public List<StationDialogSource> PreDialogs { get; } = new List<StationDialogSource>();

	public List<StationDialogSource> PostDialogs { get; } = new List<StationDialogSource>();

	public StationStatus Status { get; protected set; }

	protected void AddReward(StationReward reward)
	{
		switch (reward.Type)
		{
		case StationRewardType.Card:
			foreach (Card card in reward.Cards)
			{
				GameRun.RevealCard(card);
			}
			break;
		case StationRewardType.Exhibit:
			GameRun.RevealExhibit(reward.Exhibit);
			break;
		case StationRewardType.Tool:
			foreach (Card card2 in reward.Cards)
			{
				GameRun.RevealCard(card2);
			}
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case StationRewardType.Money:
		case StationRewardType.RemoveCard:
			break;
		}
		Rewards.Add(reward);
	}

	protected void AddRewards(IEnumerable<StationReward> rewards)
	{
		foreach (StationReward reward in rewards)
		{
			AddReward(reward);
		}
	}

	protected void AddRewards(params StationReward[] rewards)
	{
		AddRewards((IEnumerable<StationReward>)rewards);
	}

	internal void GenerateEnemyRewards()
	{
		List<StationReward> rewards = Rewards;
		if (rewards != null && rewards.Count > 0)
		{
			Debug.LogError("GenerateEnemyRewards invoked while already has rewards");
		}
		if (RewardsReplaceWithMoney.HasValue)
		{
			AddReward(StationReward.CreateMoney(RewardsReplaceWithMoney.Value));
		}
		else
		{
			int money = ((Act == 3) ? GameRun.GameRunEventRng.NextInt(GlobalConfig.EnemyStationMoneyHigh[0], GlobalConfig.EnemyStationMoneyHigh[1]) : GameRun.GameRunEventRng.NextInt(GlobalConfig.EnemyStationMoney[0], GlobalConfig.EnemyStationMoney[1]));
			int money2 = GameRun.ModifyMoneyReward(money);
			AddRewards(StationReward.CreateMoney(money2), Stage.GetEnemyCardReward());
		}
		if (GameRun.ExtraExhibitReward != null)
		{
			AddReward(StationReward.CreateExhibit(GameRun.ExtraExhibitReward));
			GameRun.ExtraExhibitReward = null;
		}
		GameRun.StationRewardGenerating.Execute(new StationEventArgs
		{
			Station = this,
			CanCancel = false
		});
	}

	internal void GenerateEliteEnemyRewards()
	{
		List<StationReward> rewards = Rewards;
		if (rewards != null && rewards.Count > 0)
		{
			Debug.LogError("GenerateEliteEnemyRewards invoked while already has rewards");
		}
		if (RewardsReplaceWithMoney.HasValue)
		{
			AddReward(StationReward.CreateMoney(RewardsReplaceWithMoney.Value));
		}
		else
		{
			int money = GameRun.GameRunEventRng.NextInt(GlobalConfig.EliteStationMoney[0], GlobalConfig.EliteStationMoney[1]);
			int money2 = GameRun.ModifyMoneyReward(money);
			AddRewards(StationReward.CreateMoney(money2), Stage.GetEliteEnemyCardReward(), StationReward.CreateExhibit(Stage.GetEliteEnemyExhibit()));
		}
		GameRun.StationRewardGenerating.Execute(new StationEventArgs
		{
			Station = this,
			CanCancel = false
		});
	}

	public void ClearRewards()
	{
		Rewards.Clear();
	}

	public IEnumerator AcquireRewardRunner(StationReward reward)
	{
		int num = Rewards.IndexOf(reward);
		if (num < 0)
		{
			throw new InvalidOperationException($"Cannot gain reward {reward} that is not in station");
		}
		if (reward.Type == StationRewardType.Card)
		{
			throw new InvalidOperationException("Cannot gain card reward without selection");
		}
		if (reward.Type == StationRewardType.Money)
		{
			GameRun.GainMoney(reward.Money, triggerVisual: true, new VisualSourceData
			{
				SourceType = VisualSourceType.Reward,
				Index = Rewards.IndexOf(reward)
			});
		}
		if (reward.Type == StationRewardType.Tool)
		{
			GameRun.AcquireCardReward(reward, reward.Cards.FirstOrDefault(), num);
		}
		else
		{
			if (reward.Type != StationRewardType.Exhibit)
			{
				yield break;
			}
			yield return GameRun.GainExhibitRunner(reward.Exhibit, triggerVisual: true, new VisualSourceData
			{
				SourceType = VisualSourceType.Reward,
				Index = Rewards.IndexOf(reward)
			});
			foreach (StationReward reward2 in Rewards)
			{
				if (reward2.Type != StationRewardType.Card)
				{
					continue;
				}
				foreach (Card card in reward2.Cards)
				{
					GameRun.UpgradeNewDeckCardOnFlags(card);
				}
			}
		}
	}

	public void AcquireCardReward(StationReward reward, Card card)
	{
		if (reward.Type != StationRewardType.Card)
		{
			throw new InvalidOperationException("Cannot acquire card from non-card reward");
		}
		int num = Rewards.IndexOf(reward);
		if (num < 0)
		{
			throw new InvalidOperationException($"Cannot gain reward {reward} that is not in station");
		}
		if (!reward.Cards.Contains(card))
		{
			throw new InvalidOperationException("Cannot gain card " + card.DebugName + " that is not in card reward [" + string.Join(", ", reward.Cards) + "]");
		}
		GameRun.AcquireCardReward(reward, card, num);
	}

	public static Station Create(StationType type)
	{
		return type switch
		{
			StationType.None => throw new InvalidOperationException("Map node station-type not set"), 
			StationType.Enemy => (Station)new EnemyStation(), 
			StationType.EliteEnemy => new EliteEnemyStation(), 
			StationType.Supply => new SupplyStation(), 
			StationType.Gap => new GapStation(), 
			StationType.Shop => new ShopStation(), 
			StationType.Adventure => new AdventureStation(), 
			StationType.Boss => new BossStation(), 
			StationType.BattleAdvTest => new BattleAdvTestStation(), 
			StationType.Entry => new EntryStation(), 
			StationType.Select => new SelectStation(), 
			StationType.Trade => new TradeStation(), 
			_ => throw new ArgumentOutOfRangeException("type", type, null), 
		};
	}

	protected internal virtual void OnEnter()
	{
	}

	protected internal virtual void OnLeave()
	{
	}

	public virtual void Finish()
	{
		Status = StationStatus.Finished;
		GameRun.FinishStation(this);
		GameRun.StationFinished.Execute(new StationEventArgs
		{
			Station = this,
			CanCancel = false
		});
	}

	internal void ForceFinish()
	{
		Status = StationStatus.Finished;
	}

	internal abstract StationRecord GenerateRecord();
}
