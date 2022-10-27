using System;
using System.Collections;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Exhibits.Mythic;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures;

public sealed class Debut : Adventure
{
	private Exhibit _exhibit;

	private int[] _bonusNos;

	private readonly string[] _optionTitles = new string[5];

	private const int Money = 100;

	protected override void InitVariables(IVariableStorage storage)
	{
		int num = 20;
		int num2 = 200;
		if (GameRun.Puzzles.HasFlag(PuzzleFlag.HalfDrug))
		{
			num = ((float)num * 0.5f).RoundToInt();
			num2 = ((float)num2 * 0.5f).RoundToInt();
		}
		storage.SetValue("$money", 100f);
		storage.SetValue("$maxHp", num);
		storage.SetValue("$power", num2);
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), 3);
		Card[] array2 = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), 1);
		_exhibit = Stage.GetNeutralShiningExhibit();
		storage.SetValue("$uncommonCard1", array[0].Id);
		storage.SetValue("$uncommonCard2", array[1].Id);
		storage.SetValue("$uncommonCard3", array[2].Id);
		storage.SetValue("$rareCard", array2[0].Id);
		storage.SetValue("$exhibit", _exhibit.Id);
		Card[] array3 = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(new RarityWeightTable(1f, 0.6f, 0.06f, 0f), OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), 2);
		storage.SetValue("$cardsMorph1", array3[0].Id);
		int money = GameRun.Money;
		storage.SetValue("$allMoney", money);
		Exhibit exhibit = Stage.RollExhibitInAdventure(new ExhibitWeightTable(RarityWeightTable.OnlyRare, new AppearanceWeightTable(1f, 0f, 1f, 0f)));
		storage.SetValue("$rareExhibit", exhibit.Id);
	}

	[RuntimeCommand("rollBonus", "")]
	[UsedImplicitly]
	public void RollBonus()
	{
		_bonusNos = new UniqueRandomPool<int>
		{
			0,
			1,
			2,
			3,
			4
		}.SampleMany(GameRun.AdventureRng, 2);
		Storage.SetValue("$bonusNo1", _bonusNos[0]);
		Storage.SetValue("$bonusNo2", _bonusNos[1]);
		for (int i = 0; i < 5; i++)
		{
			_optionTitles[i] = Storage.GetValue<string>($"$option{i + 1}Source");
		}
		Storage.SetValue("$bonusOption1", _optionTitles[_bonusNos[0]]);
		Storage.SetValue("$bonusOption2", _optionTitles[_bonusNos[1]]);
		for (int j = 0; j < 2; j++)
		{
			Storage.SetValue($"$bonusTarget{j + 1}", $"Bonus{_bonusNos[j] + 1}");
			switch (_bonusNos[j])
			{
			case 0:
				Storage.SetValue("$tip1Uncommon", j + 3);
				break;
			case 1:
				Storage.SetValue("$tip2Rare", j + 3);
				break;
			case 3:
				Storage.SetValue("$tip4Exhibit", j + 3);
				break;
			case 4:
				Storage.SetValue("$tip5Transform", j + 3);
				break;
			default:
				throw new ArgumentException();
			case 2:
				break;
			}
		}
	}

	[RuntimeCommand("easyOption", "")]
	[UsedImplicitly]
	public IEnumerator EasyOption(int index)
	{
		switch (index)
		{
		case 1:
			yield return GameRun.GainExhibitRunner(LBoL.Core.Library.CreateExhibit(typeof(LongjingYu)));
			break;
		case 2:
			yield return GameRun.GainExhibitRunner(LBoL.Core.Library.CreateExhibit(typeof(FoyushiBo)));
			break;
		case 3:
			yield return GameRun.GainExhibitRunner(LBoL.Core.Library.CreateExhibit(typeof(HuoshuPiyi)));
			break;
		case 4:
			yield return GameRun.GainExhibitRunner(LBoL.Core.Library.CreateExhibit(typeof(YanZianbei)));
			break;
		default:
			Debug.LogWarning("EasyOption index for debut adventure is out of range.");
			break;
		}
	}

	[RuntimeCommand("exchangeExhibit", "")]
	[UsedImplicitly]
	public IEnumerator ExchangeExhibit(int optionIndex = -1)
	{
		GameRun.LoseExhibit(GameRun.Player.Exhibits[0], triggerVisual: false, removeFromRecord: true);
		yield return GameRun.GainExhibitRunner(_exhibit, triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Vn,
			Index = optionIndex
		});
	}
}
