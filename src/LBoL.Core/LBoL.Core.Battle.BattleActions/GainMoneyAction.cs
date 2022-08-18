namespace LBoL.Core.Battle.BattleActions;

public sealed class GainMoneyAction : SimpleAction
{
	public int Money { get; }

	public SpecialSourceType SpecialSource { get; }

	public GainMoneyAction(int money, SpecialSourceType type = SpecialSourceType.None)
	{
		Money = money;
		SpecialSource = type;
	}

	protected override void ResolvePhase()
	{
		Battle.GameRun.GainMoney(Money);
	}
}
