using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Units;
using LBoL.Presentation.I10N;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.Units;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public sealed class UnitInfoWidget : MonoBehaviour
{
	public enum SePopType
	{
		Add,
		Remove,
		Amulet
	}

	private class PopData
	{
		public string Content { get; }

		public StatusEffectType SeType { get; }

		public int Number { get; }

		public SePopType PopType { get; }

		public PopData(string content, StatusEffectType seType, int number, SePopType popType)
		{
			Content = content;
			SeType = seType;
			Number = number;
			PopType = popType;
		}
	}

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private TextMeshProUGUI unitNameText;

	[SerializeField]
	private TextMeshProUGUI moveOrderText;

	[SerializeField]
	private RectTransform intentionRoot;

	[SerializeField]
	private IntentionWidget intentionTemplate;

	[SerializeField]
	private Transform intentionLayout;

	[SerializeField]
	private TextMeshProUGUI moveNameText;

	[SerializeField]
	private TextMeshProUGUI movePopupText;

	[SerializeField]
	private Transform sePopupRoot;

	[SerializeField]
	private TextMeshProUGUI sePopupTemplate;

	[SerializeField]
	private GamepadButton unitInteractionButton;

	private Unit _unit;

	private ScenePositionTier _scenePositionTier;

	private readonly List<IntentionWidget> _intentionWidgets = new List<IntentionWidget>();

	private Vector3 _moveDefault;

	private Sequence _popupTween;

	private static readonly Color Green = new Color32(124, 241, 88, byte.MaxValue);

	private static readonly Color Red = new Color32(231, 58, 75, byte.MaxValue);

	private static readonly Color Blue = new Color32(116, 193, byte.MaxValue, byte.MaxValue);

	private const float Interval = 0.3f;

	private float _timer;

	private readonly Queue<PopData> _queue = new Queue<PopData>();

	private Coroutine _runner;

	private int _hoveringLevel;

	public UnitView UnitView { get; set; }

	public float Alpha
	{
		get
		{
			return canvasGroup.alpha;
		}
		set
		{
			canvasGroup.alpha = value;
		}
	}

	public GamepadButton GamepadInteractionButton => unitInteractionButton;

	public Unit Unit
	{
		get
		{
			return _unit;
		}
		set
		{
			if (_unit != null)
			{
				RemoveHandlers(_unit);
			}
			_unit = value;
			if (value != null)
			{
				unitNameText.text = _unit.Name;
				AddHandlers(value);
			}
		}
	}

	public Transform TargetTransform
	{
		get
		{
			return _scenePositionTier.TargetTransform;
		}
		set
		{
			_scenePositionTier.TargetTransform = value;
		}
	}

	public bool IsMoveOrderVisible
	{
		get
		{
			return moveOrderText.gameObject.activeSelf;
		}
		set
		{
			moveOrderText.gameObject.SetActive(value);
		}
	}

	public void SetVisible(bool visible, bool instant = false)
	{
		canvasGroup.DOKill();
		if (instant)
		{
			canvasGroup.alpha = (visible ? 1 : 0);
		}
		else
		{
			canvasGroup.DOFade(visible ? 1 : 0, 0.2f);
		}
	}

	private void Awake()
	{
		unitNameText.gameObject.SetActive(value: false);
		intentionTemplate.gameObject.SetActive(value: false);
		_scenePositionTier = GetComponent<ScenePositionTier>();
		if (_scenePositionTier == null)
		{
			_scenePositionTier = gameObject.AddComponent<ScenePositionTier>();
		}
		_moveDefault = movePopupText.transform.localPosition;
		moveOrderText.gameObject.SetActive(value: false);
		moveNameText.gameObject.SetActive(value: false);
		movePopupText.gameObject.SetActive(value: false);
		sePopupTemplate.gameObject.SetActive(value: false);
		intentionRoot.localPosition = Vector3.zero;
	}

	private void OnEnable()
	{
		L10nManager.LocaleChanged += OnLocaleChanged;
		if (_unit != null)
		{
			unitNameText.text = _unit.Name;
		}
	}

	private void OnDisable()
	{
		L10nManager.LocaleChanged -= OnLocaleChanged;
	}

	private void OnLocaleChanged()
	{
		if (_unit != null)
		{
			unitNameText.text = _unit.Name;
		}
	}

	private void OnDestroy()
	{
		canvasGroup.DOKill();
		if (_unit != null)
		{
			RemoveHandlers(_unit);
		}
	}

	private void AddHandlers(Unit unit)
	{
		if (unit is EnemyUnit enemyUnit)
		{
			enemyUnit.IntentionsChanged += OnIntentionChanged;
		}
	}

	private void RemoveHandlers(Unit unit)
	{
		if (unit is EnemyUnit enemyUnit)
		{
			enemyUnit.IntentionsChanged -= OnIntentionChanged;
		}
	}

	private void OnIntentionChanged(EnemyUnit enemy)
	{
		SetIntentions(enemy);
	}

	private void SetIntentions(EnemyUnit enemy)
	{
		ClearIntentions();
		List<Intention> intentions = enemy.Intentions;
		if (intentions == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (Intention item in intentions)
		{
			IntentionWidget intentionWidget = UnityEngine.Object.Instantiate(intentionTemplate, intentionLayout);
			intentionWidget.gameObject.SetActive(value: true);
			intentionWidget.SetIntention(item, forceUpdate: true);
			_intentionWidgets.Add(intentionWidget);
			list.Add(item.MoveName);
		}
		if (_unit.Battle.HideEnemyIntention)
		{
			moveNameText.gameObject.SetActive(value: false);
		}
		else
		{
			string text = list.FirstOrDefault((string s) => !s.IsNullOrEmpty());
			moveNameText.text = text;
			moveNameText.gameObject.SetActive(!text.IsNullOrEmpty());
		}
		UpdatePosition();
	}

	private void UpdatePosition()
	{
		float num = (0f - _intentionWidgets.Sum((IntentionWidget intention) => intention.GetWidth())) / 2f;
		foreach (IntentionWidget intentionWidget in _intentionWidgets)
		{
			RectTransform rectTransform = (RectTransform)intentionWidget.transform;
			rectTransform.anchoredPosition = new Vector2(num + rectTransform.sizeDelta.x / 2f, 0f);
			num += intentionWidget.GetWidth();
		}
	}

	public void ClearIntentions()
	{
		intentionLayout.DestroyChildren();
		_intentionWidgets.Clear();
	}

	public void UpdateIntentions()
	{
		foreach (IntentionWidget intentionWidget in _intentionWidgets)
		{
			intentionWidget.UpdateProperties();
		}
		UpdatePosition();
	}

	public void SetMoveOrder(int order)
	{
		moveOrderText.text = order.ToString();
	}

	public void ShowMovePopup(string moveName, bool closeMoveName)
	{
		Transform target = movePopupText.transform;
		if (_popupTween.IsActive())
		{
			_popupTween.Kill(complete: true);
		}
		movePopupText.gameObject.SetActive(value: true);
		moveNameText.gameObject.SetActive(value: false);
		movePopupText.text = moveName;
		movePopupText.transform.localPosition = _moveDefault;
		movePopupText.transform.localScale = Vector3.one;
		movePopupText.color = movePopupText.color.WithA(1f);
		_popupTween = DOTween.Sequence().Join(target.DOLocalMoveY(40f, 1f).SetRelative(isRelative: true).SetEase(Ease.OutSine)).Insert(0.7f, target.DOScale(1.2f, 0.3f).SetEase(Ease.InSine))
			.Insert(0.8f, movePopupText.DOFade(0f, 0.2f))
			.SetUpdate(isIndependentUpdate: true)
			.SetAutoKill(autoKillOnCompletion: true)
			.OnComplete(() =>
			{
				movePopupText.gameObject.SetActive(value: false);
				if (!closeMoveName)
				{
					moveNameText.gameObject.SetActive(value: true);
				}
			});
	}

	public void ShowSePopup(string content, StatusEffectType seType, int number = 0, SePopType popType = SePopType.Add)
	{
		_queue.Enqueue(new PopData(content, seType, number, popType));
		if (_runner == null)
		{
			_runner = StartCoroutine(ShowSePopupRunner());
		}
	}

	private IEnumerator ShowSePopupRunner()
	{
		_timer = 0f;
		while (_queue.Count > 0)
		{
			_timer += Time.deltaTime;
			if (_timer > 0.3f)
			{
				_timer = 0f;
				PopData popData = _queue.Dequeue();
				InternalShowPopup(popData.Content, popData.SeType, popData.Number, popData.PopType);
			}
			yield return null;
		}
		_runner = null;
	}

	private void InternalShowPopup(string content, StatusEffectType seType, int number, SePopType popType)
	{
		TextMeshProUGUI textMeshProUGUI = UnityEngine.Object.Instantiate(sePopupTemplate, sePopupRoot);
		GameObject obj = textMeshProUGUI.gameObject;
		if (number > 0)
		{
			content = "+" + number + " " + content;
		}
		switch (popType)
		{
		case SePopType.Add:
		{
			TextMeshProUGUI textMeshProUGUI2 = textMeshProUGUI;
			textMeshProUGUI2.color = seType switch
			{
				StatusEffectType.Positive => Green, 
				StatusEffectType.Negative => Red, 
				StatusEffectType.Special => Blue, 
				_ => throw new ArgumentOutOfRangeException("seType", seType, null), 
			};
			break;
		}
		case SePopType.Remove:
			textMeshProUGUI.color = Color.white;
			content = "UI.SeRemove".LocalizeFormat(content);
			break;
		case SePopType.Amulet:
			textMeshProUGUI.color = Color.white;
			content = "UI.SeAmulet".LocalizeFormat(content);
			break;
		default:
			throw new ArgumentOutOfRangeException("popType", popType, null);
		}
		textMeshProUGUI.text = content;
		Transform target = textMeshProUGUI.transform;
		obj.SetActive(value: true);
		DOTween.Sequence().Join(target.DOLocalMoveY(120f, 1f).SetRelative(isRelative: true).SetEase(Ease.OutSine)).Join(target.DOScale(1.3f, 0.5f).SetDelay(0.5f).SetEase(Ease.InSine))
			.SetLink(obj)
			.SetUpdate(isIndependentUpdate: true)
			.OnComplete(() =>
			{
				UnityEngine.Object.Destroy(obj);
			});
	}

	public void IncreaseHoveringLevel()
	{
		_hoveringLevel++;
		if (_hoveringLevel > 0)
		{
			intentionRoot.DOKill();
			intentionRoot.DOLocalMoveY(unitNameText.rectTransform.sizeDelta.y, 0.1f).SetUpdate(isIndependentUpdate: true).OnComplete(() =>
			{
				unitNameText.gameObject.SetActive(value: true);
			});
		}
	}

	public void DecreaseHoveringLevel()
	{
		_hoveringLevel--;
		if (_hoveringLevel < 0)
		{
			_hoveringLevel = 0;
		}
		if (_hoveringLevel <= 0)
		{
			unitNameText.gameObject.SetActive(value: false);
			intentionRoot.DOKill();
			intentionRoot.DOLocalMoveY(0f, 0.1f).SetUpdate(isIndependentUpdate: true);
		}
	}
}
