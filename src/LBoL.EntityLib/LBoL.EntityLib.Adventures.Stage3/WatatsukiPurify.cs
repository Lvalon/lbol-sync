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
		storage.SetValue("$eatPeach", 16f);
		int num = GameRun.Player.MaxHp / 10;
		storage.SetValue("$loseMax", num);
		MoonPurify moonPurify = LBoL.Core.Library.CreateCard<MoonPurify>();
		storage.SetValue("$mPurify", moonPurify.Id);
		storage.SetValue("$mPurifyName", moonPurify.Name);
		Yuebiao yuebiao = LBoL.Core.Library.CreateCard<Yuebiao>();
		storage.SetValue("$yueBiao", yuebiao.Id);
		storage.SetValue("$yueBiaoName", yuebiao.Name);
	}
}
