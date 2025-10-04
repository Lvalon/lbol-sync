using System;
using System.Collections.Generic;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.Presentation.InputSystemExtend;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class MapNodeWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public enum WidgetStatus
	{
		NotVisited,
		Active,
		CrossActive,
		Visiting,
		Visited,
		Passed
	}

	[SerializeField]
	private AssociationList<StationType, Sprite> iconTable;

	[SerializeField]
	private List<Sprite> tradeSprites;

	[SerializeField]
	private List<Sprite> normalEnemySprites1;

	[SerializeField]
	private List<Sprite> normalEnemySprites2;

	[SerializeField]
	private List<Sprite> normalEnemySprites3;

	[SerializeField]
	private List<Sprite> eliteEnemySprites;

	[SerializeField]
	private Sprite defaultBase;

	[SerializeField]
	private Sprite colorBase;

	[SerializeField]
	private Sprite bossBase;

	[SerializeField]
	private Sprite bossOuter;

	[SerializeField]
	private Sprite bossUnselect;

	[SerializeField]
	private TextMeshProUGUI bossName;

	[SerializeField]
	private Button button;

	[SerializeField]
	private Transform root;

	[SerializeField]
	private Image baseImage;

	[SerializeField]
	private Image outerImage;

	[SerializeField]
	private Image crossingOuterImage;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private Image signalImage;

	private readonly Color _passedColor = Color.gray;

	public Vector2 Grid { get; set; }

	public MapNode MapNode { get; private set; }

	public WidgetStatus Status { get; private set; }

	private bool ButtonActive { get; set; }

	public int X => MapNode.X;

	public int Y => MapNode.Y;

	public int StageLevel { get; set; }

	public event Action Click;

	private void Awake()
	{
		button.onClick.AddListener(OnButtonClicked);
	}

	public void Initialize(MapNode mapNode, WidgetStatus status, RandomGen uiRng, int stageLevel)
	{
		MapNode = mapNode;
		Status = status;
		StageLevel = stageLevel;
		if ((bool)signalImage)
		{
			signalImage.fillAmount = ((Status == WidgetStatus.Visited) ? 1 : 0);
		}
		if ((bool)outerImage)
		{
			outerImage.color = ((Status == WidgetStatus.Visiting) ? Color.white : new Color(1f, 1f, 1f, 0f));
		}
		if (Status == WidgetStatus.Passed)
		{
			baseImage.color = _passedColor;
			iconImage.color = _passedColor;
		}
		switch (mapNode.StationType)
		{
		case StationType.Boss:
		{
			iconImage.gameObject.SetActive(value: true);
			ConvertToBossWidget();
			string bossId = mapNode.Map.BossId;
			if (bossId != null)
			{
				Sprite sprite = ResourcesHelper.TryGetBossIcon(bossId);
				if ((bool)sprite)
				{
					iconImage.sprite = sprite;
					break;
				}
				bossName.text = bossId;
				iconImage.gameObject.SetActive(value: false);
				bossName.gameObject.SetActive(value: true);
			}
			break;
		}
		case StationType.Enemy:
		{
			iconImage.gameObject.SetActive(value: true);
			List<Sprite> source = mapNode.Act switch
			{
				1 => normalEnemySprites1, 
				2 => normalEnemySprites2, 
				3 => normalEnemySprites3, 
				_ => throw new ArgumentOutOfRangeException($"Invalid map node act: {mapNode.Act}"), 
			};
			iconImage.sprite = source.Sample(uiRng);
			break;
		}
		case StationType.EliteEnemy:
			iconImage.gameObject.SetActive(value: true);
			iconImage.sprite = eliteEnemySprites.Sample(uiRng);
			break;
		case StationType.Trade:
			iconImage.gameObject.SetActive(value: true);
			iconImage.sprite = ((stageLevel == 3) ? tradeSprites[1] : tradeSprites[0]);
			break;
		default:
			SetIconDefault();
			break;
		}
	}

	private void SetIconDefault()
	{
		if (iconTable.ContainsKey(MapNode.StationType))
		{
			iconImage.sprite = iconTable[MapNode.StationType];
			iconImage.gameObject.SetActive(value: true);
		}
		else
		{
			iconImage.gameObject.SetActive(value: false);
		}
	}

	private void ConvertToBossWidget()
	{
		GetComponent<RectTransform>().sizeDelta = new Vector2(800f, 800f);
		baseImage.sprite = bossBase;
		iconImage.sprite = bossUnselect;
		outerImage.sprite = bossOuter;
	}

	private void OnButtonClicked()
	{
		if (ButtonActive)
		{
			AudioManager.Button();
			Click?.Invoke();
			EventSystem.current.SetSelectedGameObject(null);
		}
		else
		{
			Debug.Log("Mapnode button is inactive.");
		}
	}

	public void SetStatus(WidgetStatus status)
	{
		Status = status;
		outerImage.color = ((Status == WidgetStatus.Visiting) ? Color.white : new Color(1f, 1f, 1f, 0f));
		if (Status == WidgetStatus.Visited && signalImage.fillAmount < 1f)
		{
			signalImage.fillAmount = 1f;
		}
		if (Status == WidgetStatus.Passed)
		{
			baseImage.color = _passedColor;
			iconImage.color = _passedColor;
		}
		StartRootScaleTween();
		if (Status == WidgetStatus.Active || Status == WidgetStatus.CrossActive)
		{
			ButtonActive = true;
		}
		else
		{
			EndRootScaleTween();
			ButtonActive = false;
		}
		GetComponent<GamepadNavigationOrigin>().enabled = ButtonActive || Status == WidgetStatus.Visiting;
	}

	public void SetStatus(MapNode node)
	{
		switch (node.Status)
		{
		case MapNodeStatus.NotVisited:
			SetStatus(WidgetStatus.NotVisited);
			break;
		case MapNodeStatus.Active:
			SetStatus(WidgetStatus.Active);
			break;
		case MapNodeStatus.CrossActive:
			SetStatus(WidgetStatus.CrossActive);
			break;
		case MapNodeStatus.Visiting:
			SetStatus(WidgetStatus.Visiting);
			break;
		case MapNodeStatus.Visited:
			SetStatus(WidgetStatus.Visited);
			break;
		case MapNodeStatus.Passed:
			SetStatus(WidgetStatus.Passed);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public void SetButtonInactive()
	{
		ButtonActive = false;
	}

	public void PlayFinish()
	{
		if (signalImage.fillAmount < 1f)
		{
			signalImage.DOFillAmount(1f, 0.5f).SetAutoKill().SetUpdate(isIndependentUpdate: true);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (Status == WidgetStatus.Active)
		{
			AudioManager.Button(2);
			outerImage.DOKill();
			outerImage.DOFade(1f, 0.1f).SetAutoKill().SetUpdate(isIndependentUpdate: true);
		}
		root.DOKill();
		root.DOScale(1.1f, 0.1f).SetAutoKill().SetUpdate(isIndependentUpdate: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (Status == WidgetStatus.Active)
		{
			outerImage.DOKill();
			outerImage.DOFade(0f, 0.1f).SetAutoKill().SetUpdate(isIndependentUpdate: true);
		}
		root.DOKill();
		root.DOScale(1f, 0.1f).SetAutoKill().OnComplete(StartRootScaleTween)
			.SetUpdate(isIndependentUpdate: true);
	}

	public void StartRootScaleTween()
	{
		if ((bool)root && (Status == WidgetStatus.Active || Status == WidgetStatus.CrossActive))
		{
			root.DOScale(1.1f, 0.5f).From(1f).SetLoops(-1, LoopType.Yoyo)
				.SetAutoKill()
				.SetUpdate(isIndependentUpdate: true);
		}
		if (Status == WidgetStatus.CrossActive)
		{
			crossingOuterImage.DOFade(1f, 0.1f).SetUpdate(isIndependentUpdate: true);
		}
		else
		{
			crossingOuterImage.DOFade(0f, 0.1f).SetUpdate(isIndependentUpdate: true);
		}
	}

	public void EndRootScaleTween()
	{
		root.DOKill();
		root.localScale = Vector3.one;
	}

	public void SetBoss(string bossId)
	{
		iconImage.sprite = ResourcesHelper.TryGetBossIcon(bossId);
	}
}
