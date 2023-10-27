using System;
using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Exhibits.Adventure;
using LBoL.EntityLib.Exhibits.Common;
using Yarn;

namespace LBoL.EntityLib.Adventures.Shared23;

[AdventureInfo(WeighterType = typeof(KosuzuBookShopWeighter))]
public sealed class KosuzuBookstore : Adventure
{
	private class KosuzuBookShopWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.Money < 120)
			{
				return 0f;
			}
			return 1f;
		}
	}

	private List<Type> Books = new List<Type>
	{
		typeof(PulpFiction),
		typeof(FixBook),
		typeof(TimeBook),
		typeof(FirstAidBook)
	};

	private List<Type> ReturnBooks = new List<Type>
	{
		typeof(HuanxiangxiangYuanqi),
		typeof(Mengriji),
		typeof(Modaoshu),
		typeof(HeiseBijiben)
	};

	private const int Money = 120;

	protected override void InitVariables(IVariableStorage storage)
	{
		storage.SetValue("$money", 120f);
		Books.Shuffle(GameRun.AdventureRng);
		if (GameRun.CurrentStage.Level >= 3)
		{
			storage.SetValue("$thirdBook", boolValue: true);
		}
		for (int i = 0; i < 3; i++)
		{
			Exhibit exhibit = LBoL.Core.Library.CreateExhibit(Books[i]);
			storage.SetValue("$book" + i, exhibit.Id);
		}
		int num = 0;
		foreach (Type returnBook in ReturnBooks)
		{
			if (GameRun.Player.HasExhibit(returnBook))
			{
				storage.SetValue("$returnBook" + num, GameRun.Player.GetExhibit(returnBook).Id);
				num++;
			}
		}
		storage.SetValue("$returnBookCount", num);
	}
}
