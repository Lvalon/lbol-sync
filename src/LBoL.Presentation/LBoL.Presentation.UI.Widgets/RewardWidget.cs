using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.Presentation.InputSystemExtend;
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
	private List<Pair> bgTable;

	[SerializeField]
	private Button button;

	[SerializeField]
	private ExhibitWidget exhibit;

	[SerializeField]
	private Image bg;

	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TextMeshProUGUI description;

	[SerializeField]
	private CardWidget toolCard;

	private RectTransform _rectTransform;

	private StationReward _stationReward;

	public Vector3? ApproachingPosition { get; set; }

	public CardWidget ToolCardWidget => toolCard;

	public GameObject GamepadTarget => button.gameObject;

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
				bg.sprite = bgTable.FirstOrDefault((Pair pair) => pair.type == value.Type)?.sprite;
				toolCard.gameObject.SetActive(value: false);
				switch (value.Type)
				{
				case StationRewardType.Money:
					title.text = "Game.Money".Localize();
					description.text = "Reward.Money".LocalizeFormat(value.Money);
					break;
				case StationRewardType.Card:
					title.text = "Game.Card".Localize();
					description.text = "Reward.Card".Localize();
					break;
				case StationRewardType.Exhibit:
					exhibit.gameObject.SetActive(value: true);
					exhibit.Exhibit = value.Exhibit;
					title.text = "Game.Exhibit".Localize();
					description.text = value.Exhibit.Name;
					break;
				case StationRewardType.Tool:
					title.text = "";
					description.text = "";
					toolCard.Card = value.Cards.FirstOrDefault();
					toolCard.gameObject.SetActive(value: true);
					break;
				case StationRewardType.RemoveCard:
					title.text = "Reward.RemoveCard".Localize();
					description.text = "Reward.RemoveCardDescription".Localize();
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
		toolCard.GetComponent<ShowingCard>().SetScale(1f);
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
		description.color = new Color(0.94f, 0.78f, 0.32f);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		description.color = Color.white;
	}

	public void SetGamepadNavigationOrigin()
	{
		button.gameObject.AddComponent<GamepadNavigationOrigin>();
	}
}
