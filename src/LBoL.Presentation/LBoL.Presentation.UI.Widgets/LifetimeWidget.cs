using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Core;
using LBoL.Core.Units;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Widgets;

public class LifetimeWidget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI nameTmp;

	[SerializeField]
	private TextMeshProUGUI valueTmp;

	[SerializeField]
	private Button mainButton;

	[SerializeField]
	private RectTransform arrowRect;

	[SerializeField]
	private RectTransform characterList;

	[SerializeField]
	private RectTransform characterLifetimeTemplate;

	private bool isOnClickExpand = true;

	private bool isMotioning;

	private const float FADE_TIME = 0.55f;

	private Dictionary<string, (RectTransform rect, CharacterLifetimeWidget widget)> _characterLine = new Dictionary<string, (RectTransform, CharacterLifetimeWidget)>();

	private int _order;

	private RectTransform _parentRect;

	private string _nameKey;

	private bool _noDataHint;

	private float TargetHeight => isOnClickExpand ? (95 + 60 * (_order + 1)) : 90;

	private float TargetArrowRectZRotation
	{
		get
		{
			if (!isOnClickExpand)
			{
				return -90f;
			}
			return -180f;
		}
	}

	public void UpdateCharacterStatus(Dictionary<string, string> status)
	{
		nameTmp.text = ("Lifetime." + _nameKey).Localize() + " " + (_noDataHint ? "<sprite=\"TextIcon\" name=\"Info\">" : "");
		foreach (KeyValuePair<string, (RectTransform, CharacterLifetimeWidget)> item in _characterLine)
		{
			if (item.Value.Item2.isOld)
			{
				item.Value.Item2.SetValue(Singleton<GameMaster>.Instance.CurrentProfile.BluePoint.ToString());
				item.Value.Item2.Refresh();
				continue;
			}
			if (status.TryGetValue(item.Value.Item2.Chara.Id, out var value))
			{
				item.Value.Item2.SetValue(value);
			}
			else
			{
				item.Value.Item2.SetValue("-");
			}
			item.Value.Item2.Refresh();
		}
	}

	public void Awake()
	{
		mainButton.onClick.AddListener(HandleButtonClick);
		gameObject.AddComponent<GamepadScrollRectItem>();
		_parentRect = transform.parent.GetComponentInParent<RectTransform>();
		foreach (PlayerUnit item in from player in Library.GetSelectablePlayers()
			orderby player.Config.Order
			select player)
		{
			RectTransform rectTransform = Object.Instantiate(characterLifetimeTemplate, characterList);
			rectTransform.gameObject.SetActive(value: true);
			CharacterLifetimeWidget component = rectTransform.GetComponent<CharacterLifetimeWidget>();
			component.SetTitle(item, isOld: false);
			_characterLine.Add(item.Id, (rectTransform, component));
			component.Order = _order;
			_order++;
			rectTransform.gameObject.GetOrAddComponent<CanvasGroup>().alpha = 0f;
			rectTransform.gameObject.SetActive(value: false);
		}
	}

	public void HandleButtonClick()
	{
		if (isMotioning)
		{
			return;
		}
		mainButton.enabled = false;
		AudioManager.PlayUi(isOnClickExpand ? "MapRoll0" : "MapRoll1");
		isMotioning = true;
		RectTransform component = GetComponent<RectTransform>();
		arrowRect.DORotate(new Vector3(0f, 0f, TargetArrowRectZRotation), 0.1375f).SetEase(Ease.OutCubic).SetDelay(isOnClickExpand ? 0f : 0.165f);
		bool currentExpand = isOnClickExpand;
		foreach (KeyValuePair<string, (RectTransform, CharacterLifetimeWidget)> pair in _characterLine)
		{
			CanvasGroup component2 = pair.Value.Item1.GetComponent<CanvasGroup>();
			float num = 0.04125f;
			int order = pair.Value.Item2.Order;
			float delay = (isOnClickExpand ? ((float)order * num) : (0.28599998f - (float)order * num));
			if (currentExpand)
			{
				pair.Value.Item1.gameObject.SetActive(value: true);
			}
			DOTween.Sequence().Join(component2.DOFade(isOnClickExpand ? 1f : 0f, 0.275f).From((!isOnClickExpand) ? 1f : 0f).SetDelay(delay)
				.SetEase(Ease.OutCubic)).Join(pair.Value.Item1.DOLocalMoveX(isOnClickExpand ? 0f : (50f * (float)((order % 2 != 0) ? 1 : (-1))), 0.275f).From((!isOnClickExpand) ? 0f : (50f * (float)((order % 2 != 0) ? 1 : (-1)))).SetEase(Ease.OutCubic))
				.OnComplete(() =>
				{
					if (!currentExpand)
					{
						pair.Value.Item1.gameObject.SetActive(value: false);
					}
				});
		}
		VerticalLayoutGroup grid = GetComponentInParent<VerticalLayoutGroup>();
		MuseumPanel museum = GetComponentInParent<MuseumPanel>();
		grid.CalculateLayoutInputVertical();
		grid.SetLayoutVertical();
		DOTween.Sequence().Append(component.DOSizeDelta(new Vector2(component.sizeDelta.x, TargetHeight), 0.55f * (isOnClickExpand ? 0.8f : 1f)).SetDelay(isOnClickExpand ? 0f : 0.165f).SetEase(Ease.OutCubic)).OnUpdate(() =>
		{
			grid.CalculateLayoutInputVertical();
			grid.SetLayoutVertical();
			museum.UpdateLifetimeGrid();
		})
			.OnComplete(() =>
			{
				isMotioning = false;
				isOnClickExpand = !isOnClickExpand;
				mainButton.enabled = true;
			});
	}

	public void Initialize(string nameKey, bool noDataHint = false, bool oldDataHint = false)
	{
		_nameKey = nameKey;
		_noDataHint = noDataHint;
		nameTmp.text = ("Lifetime." + nameKey).Localize() + " " + (noDataHint ? "<sprite=\"TextIcon\" name=\"Info\">" : "");
		if (noDataHint)
		{
			SimpleTooltipSource.CreateWithGeneralKey(GetComponentInChildren<Button>().gameObject, "Lifetime.NoData", "Lifetime.NoDataHint");
		}
		if (oldDataHint)
		{
			RectTransform rectTransform = Object.Instantiate(characterLifetimeTemplate, characterList);
			rectTransform.gameObject.SetActive(value: true);
			CharacterLifetimeWidget component = rectTransform.GetComponent<CharacterLifetimeWidget>();
			component.SetTitle(null, isOld: true);
			component.SetValue(Singleton<GameMaster>.Instance.CurrentProfile.BluePoint.ToString());
			_characterLine.Add("OldData", (rectTransform, component));
			component.Order = _order;
			_order++;
			rectTransform.gameObject.GetOrAddComponent<CanvasGroup>().alpha = 0f;
			SimpleTooltipSource.CreateWithGeneralKey(rectTransform.gameObject, "Lifetime.OldData", "Lifetime.OldDataHint");
			rectTransform.gameObject.SetActive(value: false);
		}
	}

	public void SetTotalValue(int intValue)
	{
		valueTmp.text = intValue.ToString();
	}

	public void SetTotalValue(string valueText)
	{
		valueTmp.text = valueText;
	}
}
