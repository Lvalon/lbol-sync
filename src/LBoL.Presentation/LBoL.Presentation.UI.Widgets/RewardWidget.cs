using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class RewardWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[Serializable]
	public class Pair
	{
		public StationRewardType type;

		public Sprite sprite;
	}

	[SerializeField]
	private List<Pair> BgTable;

	[SerializeField]
	private Button button;

	[SerializeField]
	private ExhibitWidget exhibit;

	[SerializeField]
	private Image bg;

	[SerializeField]
	private TextMeshProUGUI text;

	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private GameObject toolCardIcon;

	[SerializeField]
	private CardWidget toolCard;

	private RectTransform _rectTransform;

	private StationReward _stationReward;

	public Vector3? ApproachingPosition { get; set; }

	public CardWidget ToolCardWidget => toolCard;

	public StationReward StationReward
	{
		get
		{
			return _stationReward;
		}
		set
		{
			_stationReward = value;
			if (value != null)
			{
				bg.sprite = BgTable.FirstOrDefault((Pair pair) => pair.type == value.Type)?.sprite;
				toolCardIcon.SetActive(value: false);
				switch (value.Type)
				{
				case StationRewardType.Money:
					text.text = "Reward.Money".LocalizeFormat(value.Money);
					title.text = "Game.Money".Localize();
					break;
				case StationRewardType.Card:
					text.text = "Reward.Card".Localize();
					title.text = "Game.Card".Localize();
					break;
				case StationRewardType.Exhibit:
					exhibit.gameObject.SetActive(value: true);
					exhibit.Exhibit = value.Exhibit;
					text.text = value.Exhibit.Name;
					title.text = "Game.Exhibit".Localize();
					break;
				case StationRewardType.Tool:
					text.text = "";
					title.text = "";
					toolCard.Card = value.Cards.FirstOrDefault();
					toolCardIcon.SetActive(value: true);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}
	}

	public event Action Click;

	private void Awake()
	{
		_rectTransform = GetComponent<RectTransform>();
		button.onClick.AddListener(() =>
		{
			Click?.Invoke();
		});
		toolCard.GetComponent<ShowingCard>().SetScale(1f, 1.1f);
	}

	private void Update()
	{
		Vector3? approachingPosition = ApproachingPosition;
		if (approachingPosition.HasValue)
		{
			Vector3 valueOrDefault = approachingPosition.GetValueOrDefault();
			if (_rectTransform.localPosition != valueOrDefault)
			{
				_rectTransform.localPosition = Vector3.Lerp(_rectTransform.localPosition, valueOrDefault, 0.2f);
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		text.color = new Color(0.94f, 0.78f, 0.32f);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		text.color = Color.white;
	}
}
