using System.Collections;
using JetBrains.Annotations;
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

	protected override void InitVariables(IVariableStorage storage)
	{
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), 3);
		Card[] array2 = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), 1);
		_exhibit = Stage.GetNeutralShiningExhibit();
		storage.SetValue("$uncommonCard1", array[0].Id);
		storage.SetValue("$uncommonCard2", array[1].Id);
		storage.SetValue("$uncommonCard3", array[2].Id);
		storage.SetValue("$rareCard", array2[0].Id);
		storage.SetValue("$exhibit", _exhibit.Id);
	}

	[UsedImplicitly]
	[RuntimeCommand("easyOption", "")]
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

	[UsedImplicitly]
	[RuntimeCommand("exchangeExhibit", "")]
	public IEnumerator ExchangeExhibit(int optionIndex = -1)
	{
		GameRun.LoseExhibit(GameRun.Player.Exhibits[0]);
		yield return GameRun.GainExhibitRunner(_exhibit, triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Vn,
			Index = optionIndex
		});
	}
}
