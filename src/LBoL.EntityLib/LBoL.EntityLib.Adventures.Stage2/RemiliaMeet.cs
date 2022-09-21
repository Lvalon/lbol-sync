using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;
using LBoL.EntityLib.Cards.Other.Misfortune;
using LBoL.EntityLib.Exhibits.Rare;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage2;

public sealed class RemiliaMeet : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		storage.SetValue("$hasExhibit", GameRun.Player.HasExhibit<Yuhangfu>());
		VampireShoot1 vampireShoot = LBoL.Core.Library.CreateCard<VampireShoot1>();
		storage.SetValue("$vS1", vampireShoot.Id);
		storage.SetValue("$vS1Name", vampireShoot.Name);
		VampireShoot2 vampireShoot2 = LBoL.Core.Library.CreateCard<VampireShoot2>();
		storage.SetValue("$vS2", vampireShoot2.Id);
		storage.SetValue("$vS2Name", vampireShoot2.Name);
		FanzhuanChongdong fanzhuanChongdong = LBoL.Core.Library.CreateCard<FanzhuanChongdong>();
		storage.SetValue("$fZ", fanzhuanChongdong.Id);
		storage.SetValue("$fZName", fanzhuanChongdong.Name);
		Yuhangfu yuhangfu = LBoL.Core.Library.CreateExhibit<Yuhangfu>();
		storage.SetValue("$yuHangfu", yuhangfu.Id);
		storage.SetValue("$yuHangfuName", yuhangfu.Name);
	}

	[RuntimeCommand("replace", "")]
	[UsedImplicitly]
	public void Replace()
	{
		List<Card> list = new List<Card>();
		List<Card> list2 = new List<Card>();
		foreach (Card item in GameRun.BaseDeck)
		{
			if (item.CardType == CardType.Attack && item.IsBasic)
			{
				list.Add(item);
				if (item.Cost.Amount == 1)
				{
					list2.Add(LBoL.Core.Library.CreateCard<VampireShoot1>());
				}
				else
				{
					list2.Add(LBoL.Core.Library.CreateCard<VampireShoot2>());
				}
			}
		}
		GameRun.RemoveDeckCards(list);
		GameRun.AddDeckCards(list2, triggerVisual: true);
	}

	[RuntimeCommand("deal", "")]
	[UsedImplicitly]
	public void Deal()
	{
		GameRun.LoseExhibit(GameRun.Player.GetExhibit<Yuhangfu>(), triggerVisual: false, removeFromRecord: true);
	}
}
