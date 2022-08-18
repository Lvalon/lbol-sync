using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Cards.Neutral.NoColor;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage3;

public sealed class WatatsukiPurify : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		int num = GameRun.Player.MaxHp / 4;
		storage.SetValue("$eatPeach", num);
		int num2 = GameRun.Player.MaxHp / 10;
		storage.SetValue("$loseMax", num2);
		MoonPurify moonPurify = LBoL.Core.Library.CreateCard<MoonPurify>();
		storage.SetValue("$mPurify", moonPurify.Id);
		storage.SetValue("$mPurifyName", moonPurify.Name);
		Yuebiao yuebiao = LBoL.Core.Library.CreateCard<Yuebiao>();
		storage.SetValue("$yueBiao", yuebiao.Id);
		storage.SetValue("$yueBiaoName", yuebiao.Name);
	}
}
