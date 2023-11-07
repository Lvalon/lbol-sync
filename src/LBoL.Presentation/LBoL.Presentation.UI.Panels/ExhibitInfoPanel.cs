using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class ExhibitInfoPanel : UiPanel<Exhibit>, IInputActionHandler
{
	[SerializeField]
	private Button leftButton;

	[SerializeField]
	private Button rightButton;

	[SerializeField]
	private MuseumExhibitTooltip exhibitTooltipWidget;

	[SerializeField]
	private ExhibitWidget infoExhibit;

	[SerializeField]
	private TextMeshProUGUI infoExhibitName;

	[SerializeField]
	private TextMeshProUGUI infoExhibitRarity;

	[SerializeField]
	private Image infoExhibitBg;

	[SerializeField]
	private Button infoPanelMask;

	[SerializeField]
	private AssociationList<Rarity, Sprite> boothList;

	private List<Exhibit> _currentPlayerExhibits;

	private CanvasGroup _canvasGroup;

	private int _index;

	public override PanelLayer Layer => PanelLayer.Top;

	void IInputActionHandler.OnCancel()
	{
		Hide();
	}

	public void Awake()
	{
		infoPanelMask.onClick.AddListener(Hide);
		leftButton.onClick.AddListener(PageLeftClick);
		rightButton.onClick.AddListener(PageRightClick);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	protected override void OnShowing(Exhibit payload)
	{
		_currentPlayerExhibits = UiManager.GetPanel<SystemBoard>().sortedExhibitWidgets.Select((ExhibitWidget w) => w.Exhibit).ToList();
		if (_currentPlayerExhibits.Contains(payload))
		{
			_index = _currentPlayerExhibits.IndexOf(payload);
			ArrowsActive(on: true);
			SetExhibitByIndex(_index);
		}
		else
		{
			ArrowsActive(on: false);
			SetExhibit(payload);
		}
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	private void SetExhibitByIndex(int index)
	{
		Exhibit exhibit = _currentPlayerExhibits[index];
		SetExhibit(exhibit);
		SetArrows();
	}

	private void SetExhibit(Exhibit exhibit)
	{
		infoExhibit.Exhibit = exhibit;
		infoExhibitName.text = exhibit.Name;
		infoExhibitRarity.text = ("Rarity." + exhibit.Config.Rarity).Localize();
		infoExhibitBg.sprite = boothList[exhibit.Config.Rarity] ?? boothList[Rarity.Common];
		exhibitTooltipWidget.SetExhibit(exhibit);
	}

	private void SetArrows()
	{
		leftButton.interactable = _index > 0;
		rightButton.interactable = _index < _currentPlayerExhibits.Count - 1;
	}

	private void ArrowsActive(bool on)
	{
		leftButton.gameObject.SetActive(on);
		rightButton.gameObject.SetActive(on);
	}

	private void PageLeftClick()
	{
		_index = Math.Max(_index - 1, 0);
		SetExhibitByIndex(_index);
	}

	private void PageRightClick()
	{
		_index = Math.Min(_index + 1, _currentPlayerExhibits.Count);
		SetExhibitByIndex(_index);
	}
}
