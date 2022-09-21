using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class PuzzleToggleWidget : CommonButtonWidget
{
	[SerializeField]
	private Toggle toggle;

	[SerializeField]
	private Image lockImage;

	[SerializeField]
	private Image lineImage;

	private bool _isLock;

	private SimpleTooltipSource _tooltip;

	private PuzzleFlag _puzzleFlag;

	public bool IsLock
	{
		get
		{
			return _isLock;
		}
		set
		{
			_isLock = value;
			lockImage.gameObject.SetActive(value);
			toggle.interactable = !value;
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

	public Toggle Toggle => toggle;

	public void SetEnd()
	{
		lineImage.gameObject.SetActive(value: false);
	}

	public void Init(PuzzleFlag flag)
	{
		_puzzleFlag = flag;
		PuzzleFlagDisplayWord displayWord = PuzzleFlags.GetDisplayWord(flag);
		_tooltip = SimpleTooltipSource.CreateDirect(gameObject, displayWord.Name, displayWord.Description);
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
		AudioManager.Button(audioIndex);
	}
}
