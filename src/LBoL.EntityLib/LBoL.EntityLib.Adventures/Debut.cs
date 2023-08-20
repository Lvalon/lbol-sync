using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.JadeBoxes;
using LBoL.Core.Randoms;
using Yarn;

namespace LBoL.EntityLib.Adventures;

public sealed class Debut : Adventure
{
	private Exhibit _exhibit;

	private int[] _bonusNos;

	private readonly string[] _optionTitles = new string[6];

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
		Card[] array = GameRun.RollCards(GameRun.DebutRng, new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), 3);
		Card[] array2 = GameRun.RollCards(GameRun.DebutRng, new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), 1);
		_exhibit = Stage.GetNeutralShiningExhibit();
		storage.SetValue("$uncommonCard1", array[0].Id);
		storage.SetValue("$uncommonCard2", array[1].Id);
		storage.SetValue("$uncommonCard3", array[2].Id);
		storage.SetValue("$rareCard", array2[0].Id);
		storage.SetValue("$exhibit", _exhibit.Id);
		Card card = GameRun.RollTransformCard(GameRun.DebutRng, new CardWeightTable(RarityWeightTable.EliteCard, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot));
		storage.SetValue("$transformCard", card.Id);
		int money = GameRun.Money;
		storage.SetValue("$allMoney", money);
		Exhibit exhibit = Stage.RollExhibitInAdventure(new ExhibitWeightTable(RarityWeightTable.OnlyRare, AppearanceWeightTable.NotInShop));
		storage.SetValue("$rareExhibit", exhibit.Id);
		storage.SetValue("$huiyeFlag", GameRun.KaguyaInDebut);
		IReadOnlyList<JadeBox> jadeBox = GameRun.JadeBox;
		storage.SetValue("$twoColorStart", jadeBox != null && jadeBox.Count > 0 && GameRun.JadeBox.Any((JadeBox jb) => jb is TwoColorStart));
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
			4,
			5
		}.SampleMany(GameRun.DebutRng, 2);
		Storage.SetValue("$bonusNo1", _bonusNos[0]);
		Storage.SetValue("$bonusNo2", _bonusNos[1]);
		for (int i = 0; i < 6; i++)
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
				Storage.SetValue("$tipUncommonCard", j + 3);
				break;
			case 1:
				Storage.SetValue("$tipRareCard", j + 3);
				break;
			case 2:
				Storage.SetValue("$tipRareExhibit", j + 3);
				break;
			case 5:
				Storage.SetValue("$tipTransformCard", j + 3);
				break;
			}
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
