using System;
using System.ComponentModel;

namespace LBoL.Core.SaveData;

[Serializable]
public sealed class GameSettingsSaveData
{
	[DefaultValue(false)]
	public bool IsTurboMode;

	[DefaultValue(true)]
	public bool ShowVerboseKeywords = true;

	[DefaultValue(false)]
	public bool ShowIllustrator;

	[DefaultValue(false)]
	public bool IsLargeTooltips;

	[DefaultValue(false)]
	public bool ShowRandomResult;

	[DefaultValue(true)]
	public bool ShowXCostEmptyUseWarning = true;

	[DefaultValue(HintLevel.Detailed)]
	public HintLevel HintLevel;
}
