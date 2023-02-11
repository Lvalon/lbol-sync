using System.Collections;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle.Interactions;

namespace LBoL.EntityLib.Adventures.FirstPlace;

public sealed class PatchouliPhilosophy : Adventure
{
	[RuntimeCommand("convert", "")]
	[UsedImplicitly]
	public IEnumerator Convert(string desc)
	{
		ManaGroup baseMana = GameRun.BaseMana;
		int? philosophy = 0;
		ManaGroup pendingMana = baseMana.With(null, null, null, null, null, null, null, philosophy);
		SelectBaseManaInteraction interaction = new SelectBaseManaInteraction(1, 1, pendingMana)
		{
			Description = desc,
			CanCancel = false
		};
		yield return GameRun.InteractionViewer.View(interaction);
		ManaGroup selectedMana = interaction.SelectedMana;
		Storage.SetValue("$selected", selectedMana.MaxColor.ToShortName().ToString());
		GameRun.SetBaseMana(GameRun.BaseMana - selectedMana + ManaGroup.Philosophies(1), triggerVisual: true);
	}
}
