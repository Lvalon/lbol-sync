namespace LBoL.Core.Battle.BattleActions;

public class PlayerEscapeAction : SimpleAction
{
	private readonly int _money;

	public PlayerEscapeAction(int money)
	{
		_money = money;
	}

	protected override void ResolvePhase()
	{
		Battle.PlayerEscape(_money);
	}
}
