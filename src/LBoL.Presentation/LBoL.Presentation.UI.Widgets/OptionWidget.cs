using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Dialogs;
using LBoL.Presentation.UI.Panels;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class OptionWidget : MonoBehaviour
{
	[SerializeField]
	private Button mainButton;

	[SerializeField]
	private Button tooltipButton;

	[SerializeField]
	private Image tradeImage;

	private bool _isSeijaTrade;

	private DialogOption _option;

	private readonly List<Card> _sourceCard = new List<Card>();

	private readonly List<Exhibit> _sourceExhibit = new List<Exhibit>();

	public bool isSeijaTrade
	{
		get
		{
			return _isSeijaTrade;
		}
		set
		{
			if (_isSeijaTrade != value)
			{
				tradeImage.gameObject.SetActive(value);
				_isSeijaTrade = value;
			}
		}
	}

	public DialogOption Option => _option;

	public IEnumerable<Card> SourceCard => _sourceCard;

	public IEnumerable<Exhibit> SourceExhibit => _sourceExhibit;

	public bool IsThisSourceActive { get; set; }

	private void Awake()
	{
		tooltipButton.onClick.AddListener(UI_TooltipButtonClick);
	}

	private void UI_TooltipButtonClick()
	{
		if (IsThisSourceActive)
		{
			UiManager.GetPanel<VnPanel>().ClearOptionSource();
		}
		else
		{
			UiManager.GetPanel<VnPanel>().ShowOptionSource(this);
		}
	}

	public void AddListener(UnityAction call)
	{
		mainButton.onClick.AddListener(call);
	}

	public void SetOptionData(DialogOption option)
	{
		_option = option;
		UpdateData();
	}

	public void UpdateData()
	{
		bool showRandomResult = GameMaster.ShowRandomResult;
		_sourceCard.Clear();
		_sourceExhibit.Clear();
		if (_option != null)
		{
			_sourceCard.AddRange(_option.Data.GetCards(showRandomResult));
			_sourceExhibit.AddRange(_option.Data.GetExhibits(showRandomResult));
		}
		if (_sourceCard.Count > 0 || _sourceExhibit.Count > 0)
		{
			tooltipButton.gameObject.SetActive(value: true);
		}
		else
		{
			tooltipButton.gameObject.SetActive(value: false);
		}
	}
}
