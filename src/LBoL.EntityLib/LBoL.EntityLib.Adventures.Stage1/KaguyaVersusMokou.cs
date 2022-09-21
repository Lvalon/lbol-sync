using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Exhibits.Adventure;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage1;

public sealed class KaguyaVersusMokou : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		JingesiYushou jingesiYushou = LBoL.Core.Library.CreateExhibit<JingesiYushou>();
		storage.SetValue("$jingesiYushou", jingesiYushou.Id);
		storage.SetValue("$jingesiYushouName", jingesiYushou.Name);
		Dahuoji dahuoji = LBoL.Core.Library.CreateExhibit<Dahuoji>();
		storage.SetValue("$dahuoji", dahuoji.Id);
		storage.SetValue("$dahuojiName", dahuoji.Name);
		int num = GameRun.AdventureRng.NextInt(15, 18);
		storage.SetValue("$hpLose", num);
		int num2 = num / 2;
		storage.SetValue("$hpLoseLow", num2);
	}
}
