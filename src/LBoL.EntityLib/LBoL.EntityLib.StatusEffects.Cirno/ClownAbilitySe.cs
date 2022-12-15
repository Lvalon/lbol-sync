using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class ClownAbilitySe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.CardDrawn, OnCardDrawn);
	}

	private void OnCardDrawn(CardEventArgs args)
	{
		for (int i = 0; i < Level; i++)
		{
			if (Battle.GameRun.BattleRng.NextInt(0, 1) == 0)
			{
				args.Card.IncreaseBaseCost(ManaGroup.Anys(1));
				continue;
			}
			if (args.Card.BaseCost.Amount <= 0)
			{
				args.Card.DecreaseBaseCost(ManaGroup.Anys(1));
				continue;
			}
			ManaColor[] components = args.Card.Cost.EnumerateComponents().SampleManyOrAll(Level, GameRun.BattleRng);
			args.Card.DecreaseBaseCost(ManaGroup.FromComponents(components));
		}
	}
}
