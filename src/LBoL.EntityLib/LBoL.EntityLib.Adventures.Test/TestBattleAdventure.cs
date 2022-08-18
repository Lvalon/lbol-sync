using LBoL.Core.Adventures;
using LBoL.Core.Randoms;
using Yarn;

namespace LBoL.EntityLib.Adventures.Test;

public sealed class TestBattleAdventure : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		string[] array = new UniqueRandomPool<string>(fallback: true)
		{
			"1WhiteFairy",
			"2Yinyangyu",
			"2Raven",
			"2Guihuo",
			"2PureDrone"
		}.SampleMany(GameRun.AdventureRng, 2);
		storage.SetValue("$randomEnemy1", array[0]);
		storage.SetValue("$randomEnemy2", array[1]);
	}
}
