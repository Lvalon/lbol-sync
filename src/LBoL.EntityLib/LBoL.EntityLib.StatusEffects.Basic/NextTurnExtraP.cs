using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class NextTurnExtraP : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup ExtraP => ManaGroup.Philosophies(1);

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private void OnPlayerTurnStarted(GameEventArgs args)
	{
		React(new GainManaAction(ExtraP * Level));
		React(new RemoveStatusEffectAction(this));
	}
}
