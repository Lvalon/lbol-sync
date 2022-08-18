using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class ExhibitInfoPanel : UiPanel<(List<Exhibit>, Exhibit)>, IInputActionHandler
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

	private List<Exhibit> _currentExhibits;

	private int _index;

	private CanvasGroup _canvasGroup;

	public override PanelLayer Layer => PanelLayer.Top;

	protected override void OnShowing((List<Exhibit>, Exhibit) valueTuple)
	{
		Exhibit item = valueTuple.Item2;
		_currentExhibits = valueTuple.Item1;
		_index = _currentExhibits.IndexOf(item);
		SetInfo(_index);
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	private void SetInfo(int index)
	{
		Exhibit exhibit = _currentExhibits[index];
		infoExhibit.Exhibit = exhibit;
		infoExhibitName.text = exhibit.Name;
		infoExhibitRarity.text = ("Rarity." + exhibit.Config.Rarity).Localize();
		infoExhibitBg.sprite = boothList[exhibit.Config.Rarity] ?? boothList[Rarity.Common];
		exhibitTooltipWidget.SetExhibit(exhibit);
	}

	public void Awake()
	{
		infoPanelMask.onClick.AddListener(Hide);
		leftButton.onClick.AddListener(PageLeftClick);
		rightButton.onClick.AddListener(PageRightClick);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	private void Update()
	{
		leftButton.interactable = _index > 0;
		rightButton.interactable = _index < _currentExhibits.Count - 1;
	}

	public void PageLeftClick()
	{
		_index--;
		SetInfo(_index);
	}

	public void PageRightClick()
	{
		_index++;
		SetInfo(_index);
	}

	void IInputActionHandler.OnCancel()
	{
		Hide();
	}
}
