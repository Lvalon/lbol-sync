using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Core;
using LBoL.Core.Units;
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

	private Dictionary<string, RectTransform> _characterLine = new Dictionary<string, RectTransform>();

	private int _order;

	private RectTransform _parentRect;

	public float TargetHeight => isOnClickExpand ? (95 + 60 * _order) : 90;

	public float CurrentHeight => (!isOnClickExpand) ? (95 + 60 * _order) : 90;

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
		foreach (KeyValuePair<string, string> item in status)
		{
			if (_characterLine.ContainsKey(item.Key))
			{
				_characterLine[item.Key].GetComponent<CharacterLifetimeWidget>().SetValue(item.Value);
			}
		}
	}

	public void Awake()
	{
		mainButton.onClick.AddListener(HandleButtonClick);
		_parentRect = transform.parent.GetComponentInParent<RectTransform>();
		foreach (PlayerUnit item in from player in Library.GetSelectablePlayers()
			orderby player.Config.Order
			select player)
		{
			RectTransform rectTransform = Object.Instantiate(characterLifetimeTemplate, characterList);
			rectTransform.gameObject.SetActive(value: true);
			CharacterLifetimeWidget component = rectTransform.GetComponent<CharacterLifetimeWidget>();
			component.SetName(item.Name);
			_characterLine.Add(item.Id, rectTransform);
			component.Order = _order;
			_order++;
			rectTransform.gameObject.GetOrAddComponent<CanvasGroup>().alpha = 0f;
		}
	}

	private void HandleButtonClick()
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
		foreach (KeyValuePair<string, RectTransform> pair in _characterLine)
		{
			CanvasGroup component2 = pair.Value.GetComponent<CanvasGroup>();
			float num = 0.04125f;
			int order = pair.Value.GetComponent<CharacterLifetimeWidget>().Order;
			float delay = (isOnClickExpand ? ((float)order * num) : (0.28599998f - (float)order * num));
			if (currentExpand)
			{
				pair.Value.gameObject.SetActive(value: true);
			}
			DOTween.Sequence().Join(component2.DOFade(isOnClickExpand ? 1f : 0f, 0.275f).SetDelay(delay).SetEase(Ease.OutCubic)).Join(pair.Value.DOLocalMoveX(isOnClickExpand ? 0f : (100f * (float)((order % 2 != 0) ? 1 : (-1))), 0.275f).SetDelay(delay).SetEase(Ease.OutCubic))
				.OnComplete(() =>
				{
					if (!currentExpand)
					{
						pair.Value.gameObject.SetActive(value: false);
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
			component.SetName("Lifetime.OldData".Localize());
			component.SetValue(Singleton<GameMaster>.Instance.CurrentProfile.BluePoint.ToString());
			_characterLine.Add("OldData", rectTransform);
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
