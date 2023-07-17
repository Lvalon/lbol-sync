using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class DanmakuMBTI : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (!Battle.Player.HasStatusEffect<DanmakuMBTIse>())
		{
			ManaGroup pendingMana = ManaGroup.Parse("RWGBU");
			SelectBaseManaInteraction interaction = new SelectBaseManaInteraction(2, 2, pendingMana)
			{
				CanCancel = false,
				Description = ExtraDescription1
			};
			yield return new InteractionAction(interaction);
			ManaGroup selectedColor = interaction.SelectedMana;
			yield return BuffAction<DanmakuMBTIse>();
			Battle.Player.GetStatusEffect<DanmakuMBTIse>().SelectedMana = selectedColor;
		}
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<Thought>(Value1), DrawZoneTarget.Random);
	}
}
