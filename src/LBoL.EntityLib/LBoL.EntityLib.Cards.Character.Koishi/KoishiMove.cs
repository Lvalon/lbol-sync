using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiMove : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<int> list = new int[3] { 0, 1, 2 }.ToList();
		if (Battle.Player.HasStatusEffect<MindPassion>())
		{
			list.Remove(0);
		}
		if (Battle.Player.HasStatusEffect<MindPeace>())
		{
			list.Remove(1);
		}
		if (Battle.Player.HasStatusEffect<MindEnlight>())
		{
			list.Remove(2);
		}
		KoishiMoveAttack koishiMoveAttack = Library.CreateCard<KoishiMoveAttack>();
		KoishiMoveDefense koishiMoveDefense = Library.CreateCard<KoishiMoveDefense>();
		int num = list.Sample(Battle.GameRun.BattleRng);
		list.Remove(num);
		int mindType = list.Sample(Battle.GameRun.BattleRng);
		koishiMoveAttack.MindType = num;
		koishiMoveDefense.MindType = mindType;
		List<Card> cards = new List<Card> { koishiMoveAttack, koishiMoveDefense };
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card selectedCard = interaction.SelectedCard;
		if (selectedCard is KoishiMoveDefense defenseCard)
		{
			yield return DefenseAction();
			switch (defenseCard.MindType)
			{
			case 0:
				yield return BuffAction<MindPassion>();
				break;
			case 1:
				yield return BuffAction<MindPeace>();
				break;
			case 2:
				yield return BuffAction<MindEnlight>();
				break;
			}
		}
		else if (selectedCard is KoishiMoveAttack attackCard)
		{
			yield return AttackAction(Battle.RandomAliveEnemy);
			switch (attackCard.MindType)
			{
			case 0:
				yield return BuffAction<MindPassion>();
				break;
			case 1:
				yield return BuffAction<MindPeace>();
				break;
			case 2:
				yield return BuffAction<MindEnlight>();
				break;
			}
		}
	}
}
