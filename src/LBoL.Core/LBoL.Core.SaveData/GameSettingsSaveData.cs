using System;
using System.Collections.Generic;
using System.ComponentModel;
using YamlDotNet.Serialization;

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
	public bool IsAnimatingEnvironmentEnabled = true;

	[DefaultValue(false)]
	public bool SingleEnemyAutoSelect;

	[DefaultValue(true)]
	public bool ShowXCostEmptyUseWarning = true;

	[DefaultValue(true)]
	public bool ShowShortcut;

	[DefaultValue(HintLevel.Detailed)]
	public HintLevel HintLevel;

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public Dictionary<string, string> KeyboardBindings = new Dictionary<string, string>();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public Dictionary<string, string> PreferredCardIllustrators = new Dictionary<string, string>();
}
