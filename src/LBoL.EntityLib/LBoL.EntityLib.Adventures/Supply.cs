using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Exhibits.Adventure;
using LBoL.EntityLib.Exhibits.Rare;
using Yarn;

namespace LBoL.EntityLib.Adventures;

public sealed class Supply : Adventure
{
	private string _yesDialogues;

	private string _noDialogues;

	private int[] _dialoguesIndices;

	protected override void InitVariables(IVariableStorage storage)
	{
		int num = GameRun.CurrentStage.Level switch
		{
			1 => 1, 
			2 => 2, 
			3 => 3, 
			_ => 1, 
		};
		Exhibit exhibit = ((num == 1) ? LBoL.Core.Library.CreateExhibit<WaijieYanjing>() : Stage.GetSupplyExhibit());
		Exhibit supplyExhibit = Stage.GetSupplyExhibit();
		storage.SetValue("$stageNo", num);
		storage.SetValue("$exhibitA", exhibit.Id);
		storage.SetValue("$exhibitAName", exhibit.Name);
		storage.SetValue("$exhibitB", supplyExhibit.Id);
		storage.SetValue("$exhibitBName", supplyExhibit.Name);
		bool boolValue = GameRun.Player.HasExhibit<GaodangShoubao>();
		storage.SetValue("$bothFlag", boolValue);
	}

	[UsedImplicitly]
	[RuntimeCommand("getDialogues", "")]
	public void GetDialogues()
	{
		_dialoguesIndices = new RepeatableRandomPool<int>
		{
			0,
			1,
			2,
			3,
			4
		}.SampleMany(GameRun.AdventureRng, 2);
		_yesDialogues = Storage.GetValue<string>($"$Yes{_dialoguesIndices[0] + 1}Dialogue");
		_noDialogues = Storage.GetValue<string>($"$No{_dialoguesIndices[1] + 1}Dialogue");
		Storage.SetValue("$YesDialogue", _yesDialogues);
		Storage.SetValue("$NoDialogue", _noDialogues);
	}
}
