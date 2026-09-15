using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class DreamMaster : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		React(PerformAction.Chat(Owner, "Chat.DoremyMaster".LocalizeWithChar(GameRun), 3f));
	}
}
