using System;
using System.Collections.Generic;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class TooltipsLayer : UiPanel
{
	private sealed class VisualSuppression : IDisposable
	{
		private TooltipsLayer _owner;

		public VisualSuppression(TooltipsLayer owner)
		{
			_owner = owner;
		}

		public void Dispose()
		{
			TooltipsLayer owner = _owner;
			_owner = null;
			if ((bool)owner)
			{
				owner.ReleaseVisualSuppression();
			}
		}
	}

	private const float RelativeCardRatio = 0.85f;

	private const float RelativeCardGap = 10f;

	[SerializeField]
	private TooltipWidget tooltipTemplate;

	[SerializeField]
	private EntityTooltipWidget entityTooltipTemplate;

	[SerializeField]
	private CardWidget cardTemplate;

	private int _currentId;

	private readonly List<GameObject> _currentTooltip = new List<GameObject>();

	private RectTransform _rectTransform;

	private CanvasGroup _canvasGroup;

	private int _visualSuppressionCount;

	private float _alphaBeforeSuppression = 1f;

	private bool _blocksRaycastsBeforeSuppression;

	private bool _interactableBeforeSuppression;

	public override PanelLayer Layer => PanelLayer.Tooltip;

	private void Awake()
	{
		_rectTransform = GetComponent<RectTransform>();
		EnsureCanvasGroup();
	}

	private CanvasGroup EnsureCanvasGroup()
	{
		if (!_canvasGroup)
		{
			_canvasGroup = GetComponent<CanvasGroup>();
		}
		if (!_canvasGroup)
		{
			_canvasGroup = gameObject.AddComponent<CanvasGroup>();
		}
		return _canvasGroup;
	}

	public static IDisposable SuppressVisuals()
	{
		return UiManager.GetPanel<TooltipsLayer>().InternalSuppressVisuals();
	}

	private IDisposable InternalSuppressVisuals()
	{
		CanvasGroup canvasGroup = EnsureCanvasGroup();
		if (_visualSuppressionCount++ == 0)
		{
			_alphaBeforeSuppression = canvasGroup.alpha;
			_blocksRaycastsBeforeSuppression = canvasGroup.blocksRaycasts;
			_interactableBeforeSuppression = canvasGroup.interactable;
			canvasGroup.alpha = 0f;
			canvasGroup.blocksRaycasts = false;
			canvasGroup.interactable = false;
		}
		return new VisualSuppression(this);
	}

	private void ReleaseVisualSuppression()
	{
		if (_visualSuppressionCount != 0 && --_visualSuppressionCount == 0 && (bool)_canvasGroup)
		{
			_canvasGroup.alpha = _alphaBeforeSuppression;
			_canvasGroup.blocksRaycasts = _blocksRaycastsBeforeSuppression;
			_canvasGroup.interactable = _interactableBeforeSuppression;
		}
	}

	private static Card GetSingleReferenceCard(IEnumerable<Card> referenceCards, string debugName)
	{
		using IEnumerator<Card> enumerator = referenceCards.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return null;
		}
		return enumerator.Current;
	}

	private RectTransform CreateReferenceCardWidget(RectTransform tooltipTrans, Card relativeCard)
	{
		CardWidget cardWidget = UnityEngine.Object.Instantiate(cardTemplate, tooltipTrans);
		cardWidget.GetComponentInChildren<GamepadCardCursor>().GetComponent<Selectable>().interactable = false;
		CanvasGroup component = cardWidget.GetComponent<CanvasGroup>();
		component.blocksRaycasts = false;
		component.DOFade(1f, 0.1f).From(0f).SetDelay(0.2f)
			.SetUpdate(isIndependentUpdate: true)
			.SetTarget(cardWidget);
		cardWidget.Card = relativeCard;
		RectTransform rectTransform = cardWidget.RectTransform;
		rectTransform.localScale = new Vector3(0.85f, 0.85f, 1f);
		return rectTransform;
	}

	public static int ShowNormal(TooltipSource source)
	{
		return UiManager.GetPanel<TooltipsLayer>().InternalShowNormal(source);
	}

	private int InternalShowNormal(TooltipSource source)
	{
		HideTooltip(_currentId);
		TooltipWidget tooltipWidget = UnityEngine.Object.Instantiate(tooltipTemplate, transform);
		tooltipWidget.Set(source);
		GameObject gameObject = tooltipWidget.gameObject;
		TooltipPositioner tooltipPositioner = gameObject.AddComponent<TooltipPositioner>();
		tooltipPositioner.TargetTransform = source.TargetRectTransform;
		tooltipPositioner.TooltipPositions = source.TooltipPositions;
		tooltipPositioner.TooltipSize = tooltipWidget.Size;
		tooltipPositioner.Gap = source.Gap;
		_currentTooltip.Add(gameObject);
		return ++_currentId;
	}

	public static int ShowCard(ICardTooltipSource source, bool showSelfInstead = false)
	{
		return UiManager.GetPanel<TooltipsLayer>().InternalShowCard(source, showSelfInstead);
	}

	private int InternalShowCard(ICardTooltipSource source, bool showSelfInstead)
	{
		HideTooltip(_currentId);
		Card card = source.Card;
		GameObject gameObject = Utils.CreateGameObject(_rectTransform, "CardTooltip: " + card.DebugName);
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		_currentTooltip.Add(gameObject);
		_currentId++;
		EntityTooltipWidget entityTooltipWidget = UnityEngine.Object.Instantiate(entityTooltipTemplate, rectTransform);
		entityTooltipWidget.SetCard(card);
		Vector2 sizeDelta = entityTooltipWidget.RectTransform.sizeDelta;
		if (GameMaster.IsLargeTooltips)
		{
			entityTooltipWidget.RectTransform.localScale = new Vector3(1.5f, 1.5f, 1f);
			sizeDelta *= 1.5f;
		}
		sizeDelta.Deconstruct(out var x, out var y);
		float num = x;
		float num2 = y;
		RectTransform rectTransform2 = null;
		if (showSelfInstead)
		{
			rectTransform2 = CreateReferenceCardWidget(rectTransform, card);
		}
		else
		{
			Card singleReferenceCard = GetSingleReferenceCard(card.EnumerateRelativeCards(), card.DebugName);
			if (singleReferenceCard != null)
			{
				rectTransform2 = CreateReferenceCardWidget(rectTransform, singleReferenceCard);
			}
		}
		Vector2 tooltipSize;
		if (!(rectTransform2 != null))
		{
			tooltipSize = (rectTransform.sizeDelta = new Vector2(num, num2));
		}
		else
		{
			(rectTransform2.sizeDelta * 0.85f).Deconstruct(out y, out x);
			float num3 = y;
			float num4 = x;
			float num5 = num + 10f + num3;
			float num6 = Math.Max(num2, num4);
			tooltipSize = new Vector2(num5, num6);
			rectTransform.sizeDelta = new Vector2(num5, num6);
			rectTransform2.localPosition = new Vector3((0f - (num5 - num3)) / 2f, (num6 - num4) / 2f);
			entityTooltipWidget.RectTransform.localPosition = new Vector3((num5 - num) / 2f, (num6 - num2) / 2f);
		}
		TooltipPositioner tooltipPositioner = gameObject.AddComponent<TooltipPositioner>();
		tooltipPositioner.TargetTransform = source.RectTransform;
		tooltipPositioner.TooltipPositions = source.TooltipPositions;
		tooltipPositioner.TooltipSize = tooltipSize;
		tooltipPositioner.Gap = 10f;
		return _currentId;
	}

	public static int ShowCardMultiple(IMultiCardTooltipSource source)
	{
		return UiManager.GetPanel<TooltipsLayer>().InternalShowCardMultiple(source);
	}

	private int InternalShowCardMultiple(IMultiCardTooltipSource source)
	{
		HideTooltip(_currentId);
		GameObject gameObject = Utils.CreateGameObject(_rectTransform, "MultiCardTooltip");
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		_currentTooltip.Add(gameObject);
		_currentId++;
		Vector2 tooltipSize = Vector2.zero;
		foreach (Card card in source.Cards)
		{
			RectTransform rectTransform2 = CreateReferenceCardWidget(rectTransform, card);
			var (num3, num4) = rectTransform2.sizeDelta * 0.85f;
			float num5 = 10f + num3;
			float num6 = num4;
			tooltipSize = new Vector2(num5, num6);
			rectTransform.sizeDelta = new Vector2(num5, num6);
			rectTransform2.localPosition = new Vector3((0f - (num5 - num3)) / 2f, (num6 - num4) / 2f);
		}
		TooltipPositioner tooltipPositioner = gameObject.AddComponent<TooltipPositioner>();
		tooltipPositioner.TargetTransform = source.RectTransform;
		tooltipPositioner.TooltipPositions = source.TooltipPositions;
		tooltipPositioner.TooltipSize = tooltipSize;
		tooltipPositioner.Gap = 10f;
		return _currentId;
	}

	public static int ShowExhibit(ExhibitTooltipSource source)
	{
		return UiManager.GetPanel<TooltipsLayer>().InternalShowExhibit(source);
	}

	private int InternalShowExhibit(ExhibitTooltipSource source)
	{
		HideTooltip(_currentId);
		Exhibit exhibit = source.Exhibit;
		GameObject gameObject = Utils.CreateGameObject(transform, "ExhibitTooltip: " + exhibit.Name);
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		_currentTooltip.Add(gameObject);
		_currentId++;
		EntityTooltipWidget entityTooltipWidget = UnityEngine.Object.Instantiate(entityTooltipTemplate, rectTransform);
		entityTooltipWidget.SetExhibit(exhibit);
		Vector2 sizeDelta = entityTooltipWidget.RectTransform.sizeDelta;
		if (GameMaster.IsLargeTooltips)
		{
			entityTooltipWidget.RectTransform.localScale = new Vector3(1.5f, 1.5f, 1f);
			sizeDelta *= 1.5f;
		}
		sizeDelta.Deconstruct(out var x, out var y);
		float num = x;
		float num2 = y;
		Card singleReferenceCard = GetSingleReferenceCard(exhibit.EnumerateRelativeCards(), exhibit.DebugName);
		Vector2 tooltipSize;
		if (singleReferenceCard == null)
		{
			tooltipSize = (rectTransform.sizeDelta = new Vector2(num, num2));
		}
		else
		{
			RectTransform rectTransform2 = CreateReferenceCardWidget(rectTransform, singleReferenceCard);
			(rectTransform2.sizeDelta * 0.85f).Deconstruct(out y, out x);
			float num3 = y;
			float num4 = x;
			float num5 = num + 10f + num3;
			float num6 = Math.Max(num2, num4);
			tooltipSize = new Vector2(num5, num6);
			rectTransform.sizeDelta = new Vector2(num5, num6);
			rectTransform2.localPosition = new Vector3((0f - (num5 - num3)) / 2f, (num6 - num4) / 2f);
			entityTooltipWidget.RectTransform.localPosition = new Vector3((num5 - num) / 2f, (num6 - num2) / 2f);
		}
		TooltipPositioner tooltipPositioner = gameObject.AddComponent<TooltipPositioner>();
		tooltipPositioner.TargetTransform = source.TargetRectTransform;
		tooltipPositioner.TooltipPositions = source.TooltipPositions;
		tooltipPositioner.TooltipSize = tooltipSize;
		tooltipPositioner.Gap = source.Gap;
		return _currentId;
	}

	public static int ShowUltimateSkill(UltimateSkillTooltipSource source)
	{
		return UiManager.GetPanel<TooltipsLayer>().InternalShowUltimateSkill(source);
	}

	private int InternalShowUltimateSkill(UltimateSkillTooltipSource source)
	{
		HideTooltip(_currentId);
		UltimateSkill skill = source.Skill;
		GameObject gameObject = Utils.CreateGameObject(transform, "UltimateTooltip: " + source.Skill.Title);
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		_currentTooltip.Add(gameObject);
		_currentId++;
		EntityTooltipWidget entityTooltipWidget = UnityEngine.Object.Instantiate(entityTooltipTemplate, rectTransform);
		entityTooltipWidget.SetUltimateSkill(skill);
		Vector2 sizeDelta = entityTooltipWidget.RectTransform.sizeDelta;
		if (GameMaster.IsLargeTooltips)
		{
			entityTooltipWidget.RectTransform.localScale = new Vector3(1.5f, 1.5f, 1f);
			sizeDelta *= 1.5f;
		}
		sizeDelta.Deconstruct(out var x, out var y);
		float num = x;
		float num2 = y;
		Card singleReferenceCard = GetSingleReferenceCard(skill.EnumerateRelativeCards(), skill.DebugName);
		Vector2 tooltipSize;
		if (singleReferenceCard == null)
		{
			tooltipSize = (rectTransform.sizeDelta = new Vector2(num, num2));
		}
		else
		{
			RectTransform rectTransform2 = CreateReferenceCardWidget(rectTransform, singleReferenceCard);
			(rectTransform2.sizeDelta * 0.85f).Deconstruct(out y, out x);
			float num3 = y;
			float num4 = x;
			float num5 = num + 10f + num3;
			float num6 = Math.Max(num2, num4);
			tooltipSize = new Vector2(num5, num6);
			rectTransform.sizeDelta = new Vector2(num5, num6);
			rectTransform2.localPosition = new Vector3((0f - (num5 - num3)) / 2f, (num6 - num4) / 2f);
			entityTooltipWidget.RectTransform.localPosition = new Vector3((num5 - num) / 2f, (num6 - num2) / 2f);
		}
		TooltipPositioner tooltipPositioner = gameObject.AddComponent<TooltipPositioner>();
		tooltipPositioner.TargetTransform = source.TargetRectTransform;
		tooltipPositioner.TooltipPositions = source.TooltipPositions;
		tooltipPositioner.TooltipSize = tooltipSize;
		return _currentId;
	}

	public static int ShowStatus(StatusTooltipSource source)
	{
		return UiManager.GetPanel<TooltipsLayer>().InternalShowStatus(source);
	}

	private int InternalShowStatus(StatusTooltipSource source)
	{
		HideTooltip(_currentId);
		StatusEffect statusEffect = source.StatusEffect;
		EntityTooltipWidget entityTooltipWidget = UnityEngine.Object.Instantiate(entityTooltipTemplate, transform);
		GameObject gameObject = entityTooltipWidget.gameObject;
		gameObject.name = "StatusEffectTooltip: " + source.StatusEffect.Name;
		_currentTooltip.Add(gameObject);
		_currentId++;
		entityTooltipWidget.SetStatusEffect(statusEffect);
		Vector2 sizeDelta = entityTooltipWidget.RectTransform.sizeDelta;
		if (GameMaster.IsLargeTooltips)
		{
			Vector3 vector = new Vector3(1.5f, 1.5f, 1f);
			entityTooltipWidget.RectTransform.localScale = vector;
			sizeDelta *= (Vector2)vector;
		}
		TooltipPositioner tooltipPositioner = gameObject.AddComponent<TooltipPositioner>();
		tooltipPositioner.TargetTransform = source.TargetRectTransform;
		tooltipPositioner.TooltipPositions = source.TooltipPositions;
		tooltipPositioner.TooltipSize = sizeDelta;
		return _currentId;
	}

	public static int ShowDoll(DollTooltipSource source)
	{
		return UiManager.GetPanel<TooltipsLayer>().InternalShowDoll(source);
	}

	private int InternalShowDoll(DollTooltipSource source)
	{
		HideTooltip(_currentId);
		Doll doll = source.Doll;
		EntityTooltipWidget entityTooltipWidget = UnityEngine.Object.Instantiate(entityTooltipTemplate, transform);
		GameObject gameObject = entityTooltipWidget.gameObject;
		gameObject.name = "DollTooltip: " + doll.Name;
		_currentTooltip.Add(gameObject);
		_currentId++;
		entityTooltipWidget.SetDoll(doll);
		Vector2 sizeDelta = entityTooltipWidget.RectTransform.sizeDelta;
		if (GameMaster.IsLargeTooltips)
		{
			Vector3 vector = new Vector3(1.5f, 1.5f, 1f);
			entityTooltipWidget.RectTransform.localScale = vector;
			sizeDelta *= (Vector2)vector;
		}
		TooltipPositioner tooltipPositioner = gameObject.AddComponent<TooltipPositioner>();
		tooltipPositioner.TargetTransform = source.TargetRectTransform;
		tooltipPositioner.TooltipPositions = source.TooltipPositions;
		tooltipPositioner.TooltipSize = sizeDelta;
		return _currentId;
	}

	public static int ShowAchievement(AchievementTooltipSource source)
	{
		return UiManager.GetPanel<TooltipsLayer>().InternalShowAchievement(source);
	}

	private int InternalShowAchievement(AchievementTooltipSource source)
	{
		HideTooltip(_currentId);
		EntityTooltipWidget entityTooltipWidget = UnityEngine.Object.Instantiate(entityTooltipTemplate, transform);
		GameObject gameObject = entityTooltipWidget.gameObject;
		gameObject.name = "AchievementTooltip: " + source.Id;
		_currentTooltip.Add(gameObject);
		_currentId++;
		entityTooltipWidget.SetAchievement(source.Title, source.Description);
		Vector2 sizeDelta = entityTooltipWidget.RectTransform.sizeDelta;
		if (GameMaster.IsLargeTooltips)
		{
			Vector3 vector = new Vector3(1.5f, 1.5f, 1f);
			entityTooltipWidget.RectTransform.localScale = vector;
			sizeDelta *= (Vector2)vector;
		}
		TooltipPositioner tooltipPositioner = gameObject.AddComponent<TooltipPositioner>();
		tooltipPositioner.TargetTransform = source.TargetRectTransform;
		tooltipPositioner.TooltipPositions = source.TooltipPositions;
		tooltipPositioner.TooltipSize = sizeDelta;
		tooltipPositioner.Gap = source.Gap;
		return _currentId;
	}

	public static void Hide(int id)
	{
		try
		{
			UiManager.GetPanel<TooltipsLayer>().HideTooltip(id);
		}
		catch (Exception arg)
		{
			Debug.Log($"Try hide tooltips {arg}");
		}
	}

	private void HideTooltip(int id)
	{
		if (id < _currentId)
		{
			return;
		}
		foreach (GameObject item in _currentTooltip)
		{
			UnityEngine.Object.Destroy(item);
		}
		_currentTooltip.Clear();
	}

	public void Refresh()
	{
		List<TooltipWidget> list = new List<TooltipWidget>();
		foreach (GameObject item in _currentTooltip)
		{
			TooltipWidget component = item.GetComponent<TooltipWidget>();
			if (component != null)
			{
				list.Add(component);
			}
		}
		foreach (TooltipWidget item2 in list)
		{
			if (item2.Source != null)
			{
				item2.Source.Refresh();
			}
		}
	}
}
