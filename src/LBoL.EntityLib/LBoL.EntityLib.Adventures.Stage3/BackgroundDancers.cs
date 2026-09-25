using System;
using System.Collections;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Exhibits.Common;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage3;

[AdventureInfo(WeighterType = typeof(BackgroundDancersWeighter))]
public sealed class BackgroundDancers : Adventure
{
	private class BackgroundDancersWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.Player.Hp < gameRun.Player.MaxHp / 2 || gameRun.Player.MaxHp < 10)
			{
				return 0f;
			}
			return 1f;
		}
	}

	private int _1Out10Hp;

	private int _money;

	private int _maxHp;

	private int _2Out10Hp;

	private int _power;

	private int _img2Alpha;

	private readonly string[] _optionTitles = new string[6];

	private readonly string[] _optionDialogues = new string[6];

	private int[] _optionIndices;

	private Card[] _toolCards;

	private Exhibit _exhibitReward;

	private Card[] _abilityCard;

	protected override void InitVariables(IVariableStorage storage)
	{
		_1Out10Hp = Mathf.CeilToInt((float)GameRun.Player.MaxHp * 0.09f);
		_2Out10Hp = 2 * _1Out10Hp;
		_money = 100;
		_maxHp = Math.Min(4, _1Out10Hp);
		_power = 30;
		_img2Alpha = 0;
		storage.SetValue("$hpLose", _1Out10Hp);
		storage.SetValue("$doubleHpLose", _2Out10Hp);
		storage.SetValue("$moneyGain", _money);
		storage.SetValue("$maxHpGain", _maxHp);
		storage.SetValue("$power", _power);
	}

	[RuntimeCommand("rollOptions", "")]
	[UsedImplicitly]
	public void RollOptions()
	{
		for (int i = 0; i < 6; i++)
		{
			_optionTitles[i] = Storage.GetValue<string>($"$option{i + 1}Source");
			_optionDialogues[i] = Storage.GetValue<string>($"$option{i + 1}Dialogue");
		}
		_optionIndices = new UniqueRandomPool<int>
		{
			0,
			1,
			2,
			3,
			4,
			5
		}.SampleMany(GameRun.AdventureRng, 3);
		Storage.SetValue("$option1", _optionTitles[_optionIndices[0]]);
		Storage.SetValue("$option1Dialogue", _optionDialogues[_optionIndices[0]]);
		Storage.SetValue("$option2", _optionTitles[_optionIndices[1]]);
		Storage.SetValue("$option2Dialogue", _optionDialogues[_optionIndices[1]]);
		Storage.SetValue("$option3", _optionTitles[_optionIndices[2]]);
		Storage.SetValue("$option3Dialogue", _optionDialogues[_optionIndices[2]]);
		_toolCards = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.EliteCard, OwnerWeightTable.Valid, CardTypeWeightTable.OnlyTool), 2);
		Storage.SetValue("$reward2Rare", _toolCards[0].Id);
		Storage.SetValue("$reward2Rare2", _toolCards[1].Id);
		_exhibitReward = Stage.GetSpecialAdventureExhibit();
		Storage.SetValue("$IsSentinel", _exhibitReward.Config.IsSentinel);
		Storage.SetValue("$reward5Exhibit", _exhibitReward.Config.Id);
		_abilityCard = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(CardTypeWeightTable.OnlyAbility), 1);
		Storage.SetValue("$reward6Ability", _abilityCard[0].Config.Id);
		for (int j = 0; j < 3; j++)
		{
			switch (_optionIndices[j])
			{
			case 1:
				Storage.SetValue("$tip2Rare", j + 1);
				break;
			case 4:
				Storage.SetValue("$tip5Exhibit", j + 1);
				break;
			case 5:
				Storage.SetValue("$tip6Ability", j + 1);
				break;
			default:
				throw new ArgumentException();
			case 0:
			case 2:
			case 3:
				break;
			}
		}
	}

	[RuntimeCommand("selectOption", "")]
	[UsedImplicitly]
	public IEnumerator SelectOption(int index)
	{
		int selected = _optionIndices[index - 1];
		switch (selected)
		{
		case 0:
			ForMoney();
			break;
		case 1:
			ForTechnique();
			break;
		case 2:
			ForStrength();
			break;
		case 3:
			ForPower();
			break;
		case 4:
			yield return ForExhibit();
			break;
		case 5:
			ForAbility();
			break;
		default:
			throw new ArgumentException();
		}
		UniqueRandomPool<int> uniqueRandomPool = new UniqueRandomPool<int>();
		for (int i = 0; i < 6; i++)
		{
			if (!Enumerable.Contains(_optionIndices, i))
			{
				uniqueRandomPool.Add(i);
			}
		}
		int num = uniqueRandomPool.Sample(GameRun.AdventureRng);
		_optionIndices[index - 1] = num;
		Storage.SetValue("$option1", _optionTitles[_optionIndices[0]]);
		Storage.SetValue("$option1Dialogue", _optionDialogues[_optionIndices[0]]);
		Storage.SetValue("$option2", _optionTitles[_optionIndices[1]]);
		Storage.SetValue("$option2Dialogue", _optionDialogues[_optionIndices[1]]);
		Storage.SetValue("$option3", _optionTitles[_optionIndices[2]]);
		Storage.SetValue("$option3Dialogue", _optionDialogues[_optionIndices[2]]);
		if (selected == 1)
		{
			_toolCards = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.EliteCard, OwnerWeightTable.Valid, CardTypeWeightTable.OnlyTool), 2);
			Storage.SetValue("$reward2Rare", _toolCards[0].Id);
			Storage.SetValue("$reward2Rare2", _toolCards[1].Id);
		}
		if (selected == 4)
		{
			_exhibitReward = Stage.GetSpecialAdventureExhibit();
			Storage.SetValue("$IsSentinel", _exhibitReward.Config.IsSentinel);
			Storage.SetValue("$reward5Exhibit", _exhibitReward.Config.Id);
		}
		if (selected == 5)
		{
			_abilityCard = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(CardTypeWeightTable.OnlyAbility), 1);
			Storage.SetValue("$reward6Ability", _abilityCard[0].Config.Id);
		}
		Storage.SetValue("$tip2Rare", 0f);
		Storage.SetValue("$tip5Exhibit", 0f);
		Storage.SetValue("$tip6Ability", 0f);
		for (int j = 0; j < 3; j++)
		{
			switch (_optionIndices[j])
			{
			case 1:
				Storage.SetValue("$tip2Rare", j + 1);
				break;
			case 4:
				Storage.SetValue("$tip5Exhibit", j + 1);
				break;
			case 5:
				Storage.SetValue("$tip6Ability", j + 1);
				break;
			default:
				throw new ArgumentException();
			case 0:
			case 2:
			case 3:
				break;
			}
		}
	}

	private void ChangeAlpha()
	{
		if (_img2Alpha < 100)
		{
			_img2Alpha += 20;
			_img2Alpha = Mathf.Clamp(_img2Alpha, 0, 100);
		}
		Debug.Log(_img2Alpha);
	}

	private void ForMoney()
	{
		GameRun.Damage(_1Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true, this);
		if (GameRun.Status != GameRunStatus.Failure)
		{
			GameRun.GainMoney(_money, triggerVisual: true, new VisualSourceData
			{
				SourceType = VisualSourceType.Vn
			});
		}
	}

	private void ForTechnique()
	{
		GameRun.Damage(_2Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true, this);
		if (GameRun.Status != GameRunStatus.Failure)
		{
			GameRun.AddDeckCards(_toolCards);
		}
	}

	private void ForStrength()
	{
		GameRun.Damage(_1Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true, this);
		if (GameRun.Status != GameRunStatus.Failure)
		{
			GameRun.GainMaxHp(_maxHp);
		}
	}

	private void ForPower()
	{
		GameRun.Damage(_1Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true, this);
		if (GameRun.Status != GameRunStatus.Failure)
		{
			GameRun.GainPower(_power);
		}
	}

	private IEnumerator ForExhibit()
	{
		GameRun.Damage(_2Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true, this);
		if (GameRun.Status != GameRunStatus.Failure)
		{
			yield return GameRun.GainExhibitRunner(_exhibitReward, triggerVisual: true, new VisualSourceData
			{
				SourceType = VisualSourceType.Vn,
				Index = 1
			});
			Exhibit exhibitReward = _exhibitReward;
			if ((exhibitReward is Cookie || exhibitReward is Taozi || exhibitReward is Pingguo || exhibitReward is Putao) && GameRun.IsAutoSeed && GameRun.JadeBoxes.Empty())
			{
				GameRun.AchievementHandler.UnlockAchievement(AchievementKey.CookieInBackdoor);
			}
		}
	}

	private void ForAbility()
	{
		GameRun.Damage(_1Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true, this);
		if (GameRun.Status != GameRunStatus.Failure)
		{
			GameRun.AddDeckCards(_abilityCard);
		}
	}
}
