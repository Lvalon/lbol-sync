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
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class Naodiantu : Card
{
	protected override int AdditionalDamage => DeltaInt;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Naodiantu> list = Library.CreateCards<Naodiantu>(2, IsUpgraded).ToList();
		Naodiantu first = list[0];
		first.DeltaInt = DeltaInt;
		Naodiantu naodiantu = list[1];
		first.ShowWhichDescription = 1;
		naodiantu.ShowWhichDescription = 2;
		first.SetBattle(Battle);
		naodiantu.SetBattle(Battle);
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		if (interaction.SelectedCard == first)
		{
			EnemyUnit unit = Battle.EnemyGroup.Alives.MaxBy((EnemyUnit enemyUnit) => enemyUnit.Hp);
			yield return new DamageAction(Battle.Player, unit, DamageInfo.Attack(Damage.Damage));
			DeltaInt = 0;
		}
		else
		{
			yield return DefenseAction();
			DeltaInt += Value1;
		}
	}
}
