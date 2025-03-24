using System;
using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.EnemyUnits.Normal;
using LBoL.EntityLib.EnemyUnits.Normal.Drones;
using LBoL.EntityLib.EnemyUnits.Normal.Maoyus;
using LBoL.EntityLib.EnemyUnits.Normal.Ravens;
using LBoL.EntityLib.EnemyUnits.Normal.Shenlings;
using LBoL.EntityLib.EnemyUnits.Normal.Yinyangyus;
using LBoL.EntityLib.Exhibits.Seija;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

public sealed class SihunYuSe : SeijaSe
{
	private readonly List<(Type, Type)> _twoPool = new List<(Type, Type)>
	{
		(typeof(RavenWen3), typeof(RavenGuo3)),
		(typeof(MaoyuBlack), typeof(MaoyuBlack))
	};

	private readonly List<Type> _onePool = new List<Type>
	{
		typeof(WhiteFairy),
		typeof(DollBlue),
		typeof(Yaoshi),
		typeof(Scout)
	};

	private readonly List<(Type, Type)> _twoPoolStrong = new List<(Type, Type)>
	{
		(typeof(YinyangyuRed), typeof(YinyangyuBlue)),
		(typeof(Purifier), typeof(Purifier)),
		(typeof(ShenlingWhite), typeof(ShenlingPurple))
	};

	private readonly List<Type> _onePoolStrong = new List<Type>
	{
		typeof(BlackFairy),
		typeof(Terminator),
		typeof(WaterGirl),
		typeof(LangTiangou),
		typeof(YaTiangou),
		typeof(SuwakoLimao)
	};

	protected override Type ExhibitType => typeof(SihunYu);

	private int Counter { get; set; }

	private bool IsStrong { get; set; }

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		Counter = 0;
		RandomGen rand = new RandomGen(GameRun.FinalBossSeed);
		_twoPool.Shuffle(rand);
		_onePool.Shuffle(rand);
		_twoPoolStrong.Shuffle(rand);
		_onePoolStrong.Shuffle(rand);
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		Unit owner = Owner;
		if (!(owner is LBoL.EntityLib.EnemyUnits.Character.Seija seija))
		{
			yield break;
		}
		NotifyActivating();
		if (Counter % 3 == 0)
		{
			if (!IsStrong && seija.ItemCount >= 4)
			{
				IsStrong = true;
				Counter = 0;
			}
			List<(Type, Type)> list = (IsStrong ? _twoPoolStrong : _twoPool);
			int index = Counter / 3 % list.Count;
			var (enemyType, b) = list[index];
			if (!Battle.IsAnyoneInRootIndex(0))
			{
				yield return new SpawnEnemyAction(seija, enemyType, 0);
			}
			if (!Battle.IsAnyoneInRootIndex(1))
			{
				yield return new SpawnEnemyAction(seija, b, 1);
			}
		}
		else
		{
			List<Type> list2 = (IsStrong ? _onePoolStrong : _onePool);
			int index2 = (Counter / 3 * 2 + Counter % 3 - 1) % list2.Count;
			Type enemyType2 = list2[index2];
			int rootIndex = Counter % 3 + 2;
			if (!Battle.IsAnyoneInRootIndex(rootIndex))
			{
				yield return new SpawnEnemyAction(seija, enemyType2, rootIndex);
			}
		}
		int counter = Counter + 1;
		Counter = counter;
	}
}
