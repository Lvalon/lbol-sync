using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class RemoveDollSlotAction : SimpleEventBattleAction<DollEventArgs>
{
	public RemoveDollSlotAction(Doll doll)
	{
		Args = new DollEventArgs
		{
			Doll = doll
		};
	}
}
