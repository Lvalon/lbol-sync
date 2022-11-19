using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class CreateDollSlotAction : SimpleAction
{
	private readonly int _count;

	public CreateDollSlotAction(int count)
	{
		_count = count;
	}

	protected override void ResolvePhase()
	{
		PlayerUnit player = Battle.Player;
		if (player.DollSlotCount + _count > 8)
		{
			Battle.NotifyMessage(BattleMessage.DollSlotFull);
			player.SetDollSlot(8);
		}
		else
		{
			player.SetDollSlot(player.DollSlotCount + _count);
		}
	}

	public override string ExportDebugDetails()
	{
		return _count.ToString();
	}
}
