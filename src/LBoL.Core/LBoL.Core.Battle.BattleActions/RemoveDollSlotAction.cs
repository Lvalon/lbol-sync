using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class RemoveDollSlotAction : SimpleAction
{
	private readonly int _count;

	public RemoveDollSlotAction(int count)
	{
		_count = count;
	}

	protected override void ResolvePhase()
	{
		PlayerUnit player = Battle.Player;
		if (player.DollSlotCount < _count)
		{
			Battle.NotifyMessage(BattleMessage.DollSlotNotEnough);
			player.SetDollSlot(0);
		}
		else
		{
			player.SetDollSlot(player.DollSlotCount - _count);
		}
	}

	public override string ExportDebugDetails()
	{
		return _count.ToString();
	}
}
