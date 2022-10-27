using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

[DisallowMultipleComponent]
public sealed class RecordCardCell : MonoBehaviour, ICardTooltipSource, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	private static readonly TooltipPosition[] DefaultTooltipPositions = new TooltipPosition[5]
	{
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Min),
		new TooltipPosition(TooltipDirection.Right, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Top, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Center)
	};

	[SerializeField]
	private RectTransform rectTransform;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private RawImage cardMainBg;

	[SerializeField]
	private RawImage cardSubBg;

	[SerializeField]
	private TextMeshProUGUI numText;

	private Card _card;

	private int _num;

	private int _tooltipId;

	public RectTransform RectTransform => rectTransform;

	public TooltipPosition[] TooltipPositions => DefaultTooltipPositions;

	public Card Card
	{
		get
		{
			return _card;
		}
		set
		{
			_card = value;
			nameText.color = (value.IsUpgraded ? GlobalConfig.UpgradedCardNameColor : Color.white);
			numText.color = (value.IsUpgraded ? GlobalConfig.UpgradedCardNameColor : Color.white);
			nameText.text = (value.IsUpgraded ? (value.Name + "+") : value.Name);
			var (texture, texture2D) = CardWidget.GetBgTexture(value);
			cardMainBg.texture = texture;
			cardSubBg.texture = texture2D;
			cardSubBg.gameObject.SetActive(texture2D != null);
		}
	}

	public int Num
	{
		get
		{
			return _num;
		}
		set
		{
			_num = value;
			numText.text = "x" + value;
			numText.gameObject.SetActive(_num > 1);
		}
	}

	private void OnDisable()
	{
		TooltipsLayer.Hide(_tooltipId);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_tooltipId = TooltipsLayer.ShowCard(this, showSelfInstead: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		TooltipsLayer.Hide(_tooltipId);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		AudioManager.Card(3);
		UiManager.GetPanel<CardDetailPanel>().Show(new CardDetailPayload(GetComponent<RectTransform>(), _card));
	}
}
