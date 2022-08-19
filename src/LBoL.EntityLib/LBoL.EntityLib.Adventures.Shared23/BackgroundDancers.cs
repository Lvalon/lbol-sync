using System;
using System.Collections;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures.Shared23;

[AdventureInfo(WeighterType = typeof(BackgroundDancersWeighter))]
public sealed class BackgroundDancers : Adventure
{
	private class BackgroundDancersWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Player.Hp >= gameRun.Player.MaxHp / 2) ? 1 : 0;
		}
	}

	private int _1Out10Hp;

	private int _money;

	private int _maxHp;

	private int _2Out10Hp;

	private int _power;

	private int _img2alpha;

	private readonly string[] _optionTitles = new string[6];

	private readonly string[] _optionDialogues = new string[6];

	private int[] _optionIndices;

	protected override void InitVariables(IVariableStorage storage)
	{
		_1Out10Hp = Mathf.CeilToInt((float)GameRun.Player.MaxHp * 0.09f);
		_2Out10Hp = 2 * _1Out10Hp;
		_money = 100;
		_maxHp = 4;
		_power = 30;
		_img2alpha = 0;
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
	}

	[UsedImplicitly]
	[RuntimeCommand("selectOption", "")]
	public IEnumerator SelectOption(int index)
	{
		switch (_optionIndices[index - 1])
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
			if (!_optionIndices.Contains(i))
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
	}

	private void ChangeAlpha()
	{
		if (_img2alpha < 100)
		{
			_img2alpha += 20;
			_img2alpha = Mathf.Clamp(_img2alpha, 0, 100);
		}
		Debug.Log(_img2alpha);
	}

	private void ForMoney()
	{
		GameRun.Damage(_1Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true);
		GameRun.GainMoney(_money, triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Vn
		});
	}

	private void ForTechnique()
	{
		GameRun.Damage(_2Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true);
		Card[] cards = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyRare), 1);
		GameRun.AddDeckCards(cards);
	}

	private void ForStrength()
	{
		GameRun.Damage(_1Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true);
		GameRun.GainMaxHp(_maxHp);
	}

	private void ForPower()
	{
		GameRun.Damage(_1Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true);
		GameRun.GainPower(_power);
	}

	private IEnumerator ForExhibit()
	{
		GameRun.Damage(_2Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true);
		yield return GameRun.GainExhibitRunner(Stage.GetEliteEnemyExhibit(), triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Vn,
			Index = 1
		});
	}

	private void ForAbility()
	{
		GameRun.Damage(_1Out10Hp, DamageType.HpLose, isSelf: true, triggerVisual: true);
		Card[] cards = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(CardTypeWeightTable.OnlyAbility), 1);
		GameRun.AddDeckCards(cards);
	}
}
