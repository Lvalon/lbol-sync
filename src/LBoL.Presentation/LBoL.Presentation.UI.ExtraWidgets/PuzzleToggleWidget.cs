using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class PuzzleToggleWidget : CommonToggleWidget
{
	[SerializeField]
	private Image lineImage;

	private SimpleTooltipSource _tooltip;

	private PuzzleFlag _puzzleFlag;

	private bool _isLock;

	public Toggle Toggle => toggle;

	public bool IsLock
	{
		get
		{
			return _isLock;
		}
		set
		{
			_isLock = value;
			toggle.interactable = !value;
			SetLock(!value);
			if (value)
			{
				PuzzleConfig puzzleConfig = PuzzleConfig.FromId(_puzzleFlag.ToString());
				string description = string.Format("StartGame.LockPuzzle".Localize(), puzzleConfig.UnlockLevel.ToString());
				_tooltip.SetDirect("StartGame.Puzzle".Localize(), description);
			}
			else
			{
				PuzzleFlagDisplayWord displayWord = PuzzleFlags.GetDisplayWord(_puzzleFlag);
				_tooltip.SetDirect(displayWord.Name, displayWord.Description);
			}
		}
	}

	public void SetEnd()
	{
		lineImage.gameObject.SetActive(value: false);
	}

	public void SetPuzzle(PuzzleFlag flag)
	{
		_puzzleFlag = flag;
		PuzzleFlagDisplayWord displayWord = PuzzleFlags.GetDisplayWord(flag);
		_tooltip = SimpleTooltipSource.CreateDirect(gameObject, displayWord.Name, displayWord.Description);
	}
}
