using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Enemy;

[UsedImplicitly]
public sealed class Yueguang : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		ManaGroup value = ManaGroup.Empty;
		if (Value1 > 0 && Battle.BattleMana.Amount > 0)
		{
			if (Value1 >= Battle.BattleMana.Amount)
			{
				value = Battle.BattleMana;
			}
			else
			{
				ManaColor[] array = Battle.BattleMana.EnumerateComponents().SampleManyOrAll(Value1, GameRun.BattleRng);
				foreach (ManaColor color in array)
				{
					value += ManaGroup.Single(color);
				}
			}
		}
		yield return new LoseManaAction(value);
	}

	private static ManaColor GetRandomColor(ManaGroup mana, RandomGen rng)
	{
		return mana.EnumerateComponents().ToList().Sample(rng);
	}

	private static ManaGroup GetRandomSingleMana(ManaGroup mana, RandomGen rng)
	{
		return ManaGroup.Single(GetRandomColor(mana, rng));
	}
}
