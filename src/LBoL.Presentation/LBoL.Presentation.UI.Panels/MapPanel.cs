using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Helpers;
using LBoL.Core.Randoms;
using LBoL.Core.Stations;
using LBoL.Core.Stats;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class MapPanel : UiPanel, IInputActionHandler
{
	private struct EdgeKey(int sourceX, int sourceY, int targetX, int targetY)
	{
		public int SourceX = sourceX;

		public int SourceY = sourceY;

		public int TargetX = targetX;

		public int TargetY = targetY;

		public override string ToString()
		{
			return $"({SourceX}, {SourceY}, {TargetX}, {TargetY})";
		}
	}

	public const float MapLineAcrossTime = 0.5f;

	[SerializeField]
	private ScrollRect mapScrollRect;

	[SerializeField]
	private MapNodeWidget mapNodeTemplate;

	[SerializeField]
	private MapLineWidget lineTemplate;

	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private RectTransform lineHolder;

	[SerializeField]
	private RectTransform nodeHolder;

	[SerializeField]
	private Button mainHudReturn;

	[SerializeField]
	private TextMeshProUGUI hintText;

	[SerializeField]
	private TextMeshProUGUI powerText;

	[SerializeField]
	private TextMeshProUGUI bluePointText;

	[SerializeField]
	private TextMeshProUGUI moneyText;

	[SerializeField]
	private TextMeshProUGUI playedTimeText;

	[SerializeField]
	private TextMeshProUGUI historyStatusText;

	[SerializeField]
	private List<MapPageChangeWidget> pageWidgetList;

	[SerializeField]
	private List<Button> pageButtonList;

	[SerializeField]
	private List<Image> waveImageList;

	[SerializeField]
	private Transform packParent;

	[SerializeField]
	private Image packImage;

	[SerializeField]
	private Sprite packSprite;

	[SerializeField]
	private Sprite noPackSprite;

	[Header("Enemy In Stage")]
	[SerializeField]
	private Button enemyInStageButton;

	[SerializeField]
	private Transform enemyInStageRoot;

	[SerializeField]
	private Image enemyInStageTemplate;

	[SerializeField]
	private Transform enemyInsStageLayout;

	private CanvasGroup _canvasGroup;

	private int _page;

	private GameMap _map;

	private MapNodeWidget[,] _mapNodeWidgets;

	private Dictionary<EdgeKey, MapLineWidget> _mapLineWidgets;

	private SimpleTooltipSource _packTooltipSource;

	private float _timerUpdateInterval = 0.5f;

	private const float MaxFade = 0.9f;

	private const float MinFade = 0.1f;

	private const float MaxPauseTime = 1f;

	private const float FadeToMinTime = 0.7f;

	private const float MinPauseTime = 0.2f;

	private const float FadeToMaxTime = 0.7f;

	private const float Page1 = -1450f;

	private const float Page2 = -4450f;

	private const float Page3 = -7600f;

	private const float XInterval = 600f;

	private const float YInterval = 350f;

	private const float XEdge = 800f;

	private const float BossAddInterval = 400f;

	private const float XRandom = 40f;

	private const float YRandom = 40f;

	private bool _useRandom = true;

	private static readonly Color Title = new Color32(107, 147, 194, byte.MaxValue);

	public override PanelLayer Layer => PanelLayer.Top;

	private MapNodeWidget CurrentWidget => _mapNodeWidgets[_map.VisitingNode.X, _map.VisitingNode.Y];

	public MapNodeWidget FinalWidget
	{
		get
		{
			MapNode[,] nodes = _map.Nodes;
			foreach (MapNode mapNode in nodes)
			{
				if (mapNode != null && mapNode.StationType == StationType.Boss)
				{
					return _mapNodeWidgets[mapNode.X, mapNode.Y];
				}
			}
			return null;
		}
	}

	public void Awake()
	{
		mainHudReturn.onClick.AddListener(Hide);
		foreach (Image waveImage in waveImageList)
		{
			int num = waveImageList.IndexOf(waveImage);
			waveImage.transform.DOLocalMoveY(40f, 1f).SetRelative().SetLoops(-1, LoopType.Yoyo)
				.SetEase(Ease.InOutSine)
				.SetDelay((float)num * 0.33f)
				.SetLink(waveImage.gameObject)
				.SetUpdate(isIndependentUpdate: true);
		}
		for (int i = 0; i < 3; i++)
		{
			int page = i;
			pageWidgetList[i].button.onClick.AddListener(() =>
			{
				SetPage(page);
			});
		}
		foreach (Button pageButton in pageButtonList)
		{
			pageButton.gameObject.SetActive(value: false);
		}
		enemyInStageTemplate.gameObject.SetActive(value: false);
		enemyInStageButton.onClick.AddListener(OnEnemyInStageButtonClicked);
		enemyInStageButton.gameObject.SetActive(value: false);
		RefreshTimer();
		_packTooltipSource = SimpleTooltipSource.CreateDirect(packParent.gameObject, "Cards.PackTitle".Localize(), "Cards.PackNone".Localize()).WithPosition(TooltipDirection.Bottom, TooltipAlignment.Center);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	private void Update()
	{
		_timerUpdateInterval -= Time.deltaTime;
		if (_timerUpdateInterval < 0f)
		{
			_timerUpdateInterval = 0.5f;
			RefreshTimer();
		}
	}

	private void RefreshTimer()
	{
		int num = Math.DivRem(Math.DivRem(Singleton<GameMaster>.Instance.CurrentGameRunPlayedSeconds, 60, out var result), 60, out var result2);
		playedTimeText.text = $"{num}:{result2:00}:{result:00}";
	}

	protected override void OnShowing()
	{
		UpdateMapNodesStatus();
		foreach (Image waveImage in waveImageList)
		{
			waveImage.transform.DOPlay();
		}
		MapNodeWidget[,] mapNodeWidgets = _mapNodeWidgets;
		foreach (MapNodeWidget mapNodeWidget in mapNodeWidgets)
		{
			if ((bool)mapNodeWidget && mapNodeWidget.Status == MapNodeWidget.WidgetStatus.Active)
			{
				mapNodeWidget.StartRootScaleTween();
			}
		}
		AudioManager.PlayUi("MapRoll0");
		hintText.alpha = 0.9f;
		if (GameRun != null)
		{
			powerText.text = GameRun.Player.Power + "/" + GameRun.Player.PowerPerLevel;
			int num = 0;
			num += GameRun.Stats.Stages.Sum((StageStats s) => s.NormalEnemyBluePoint);
			num += GameRun.Stats.Stages.Sum((StageStats s) => s.EliteEnemyBluePoint);
			num += GameRun.Stats.Stages.Sum((StageStats s) => s.BossBluePoint);
			bluePointText.text = num.ToString();
			moneyText.text = GameRun.Money.ToString();
			if (GameMaster.ShowReload)
			{
				string text = "";
				text = ((!GameRun.ShowRandomResult) ? (text + UiUtils.WrapByColor("StartGame.NotShowRandomResult".Localize(), GlobalConfig.UiRed)) : (text + UiUtils.WrapByColor("StartGame.ShowRandomResult".Localize(), GlobalConfig.UiRed)));
				text = text + "    " + UiUtils.WrapByColor("History.ReloadTimes".LocalizeFormat(GameRun.ReloadTimes), GlobalConfig.UiBlue);
				historyStatusText.text = text;
				historyStatusText.gameObject.SetActive(value: true);
			}
			else
			{
				historyStatusText.gameObject.SetActive(value: false);
			}
		}
		DOTween.Sequence().AppendInterval(1f).Append(hintText.DOFade(0.1f, 0.7f).SetEase(Ease.OutSine))
			.Append(hintText.DOFade(0.9f, 0.7f).SetEase(Ease.InSine))
			.SetUpdate(isIndependentUpdate: true)
			.SetLoops(-1, LoopType.Restart)
			.SetTarget(this);
		float x = CurrentWidget.transform.localPosition.x / mapScrollRect.content.sizeDelta.x;
		mapScrollRect.normalizedPosition = new Vector2(x, 0f);
		ShowEnemyInStage(on: false);
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnShown()
	{
		mainHudReturn.interactable = true;
		if (GameRun.CurrentStation.Status == StationStatus.Finished)
		{
			CurrentWidget.PlayFinish();
		}
	}

	protected override void OnHiding()
	{
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
		mainHudReturn.interactable = false;
		AudioManager.PlayUi("MapRoll1");
	}

	protected override void OnHided()
	{
		this.DOKill(complete: true);
		foreach (Image waveImage in waveImageList)
		{
			waveImage.transform.DOPause();
		}
		MapNodeWidget[,] mapNodeWidgets = _mapNodeWidgets;
		foreach (MapNodeWidget mapNodeWidget in mapNodeWidgets)
		{
			if ((bool)mapNodeWidget && mapNodeWidget.Status == MapNodeWidget.WidgetStatus.Active)
			{
				mapNodeWidget.EndRootScaleTween();
			}
		}
	}

	void IInputActionHandler.OnCancel()
	{
		Hide();
	}

	void IInputActionHandler.OnToggleMap()
	{
		Hide();
	}

	private void SetPage(int page)
	{
		StartCoroutine(CoSetPage(page));
	}

	public void OnPreviousPageButtonClick(GameObject button)
	{
		SetPage(_page - 1);
		button.transform.DOScale(0.8f, 0.1f).From(1f).SetLoops(2, LoopType.Yoyo)
			.SetUpdate(isIndependentUpdate: true);
	}

	public void OnNextPageButtonClick(GameObject button)
	{
		SetPage(_page + 1);
		button.transform.DOScale(0.8f, 0.1f).From(1f).SetLoops(2, LoopType.Yoyo)
			.SetUpdate(isIndependentUpdate: true);
	}

	private IEnumerator CoSetPage(int page)
	{
		_page = page;
		if (_page < 0)
		{
			_page = 0;
			yield break;
		}
		if (_page > 2)
		{
			_page = 2;
			yield break;
		}
		for (int i = 0; i < 3; i++)
		{
			pageWidgetList[i].Animate(i == _page);
		}
		switch (_page)
		{
		case 0:
			content.DOLocalMoveX(-1450f, 0.1f).SetUpdate(isIndependentUpdate: true);
			break;
		case 1:
			content.DOLocalMoveX(-4450f, 0.1f).SetUpdate(isIndependentUpdate: true);
			break;
		case 2:
			content.DOLocalMoveX(-7600f, 0.1f).SetUpdate(isIndependentUpdate: true);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		yield return new WaitForSeconds(0.2f);
		pageButtonList[0].gameObject.SetActive(_page > 0);
		pageButtonList[1].gameObject.SetActive(_page < 2);
	}

	protected override void OnEnterGameRun()
	{
		HandleGameRunEvent(GameRun.StageEntered, OnStageEntered);
		HandleGameRunEvent(GameRun.StationFinished, OnStationFinished);
		List<string> packs = GameRun.Packs;
		if (packs.Count == 0)
		{
			packImage.sprite = noPackSprite;
			_packTooltipSource.SetDirect("Cards.PackTitle".Localize(), "Cards.PackNone".Localize());
			return;
		}
		packImage.sprite = packSprite;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (var (num, key) in packs.WithIndices())
		{
			stringBuilder.Append((num + 1).ToString());
			stringBuilder.Append(". ");
			IDisplayWord packDisplayWord = Packs.GetPackDisplayWord(key);
			stringBuilder.Append(packDisplayWord.Name);
			if (num < packs.Count - 1)
			{
				stringBuilder.Append("\\n");
			}
		}
		_packTooltipSource.SetDirect("Cards.PackTitle".Localize(), stringBuilder.ToString());
	}

	private void OnStationFinished(StationEventArgs args)
	{
		UpdateMapNodesStatus();
	}

	private void OnStageEntered(GameEventArgs args)
	{
		if (GameRun.CurrentMap != null)
		{
			GenerateMapUI();
		}
	}

	public MapNodeWidget GetMapNodeWidget(int x, int y)
	{
		return _mapNodeWidgets[x, y];
	}

	public void RequestEnterNode(MapNodeWidget enteringWidget)
	{
		StartCoroutine(RequestEnterNodeRunner(enteringWidget));
	}

	private IEnumerator RequestEnterNodeRunner(MapNodeWidget enteringWidget)
	{
		EnterNode(enteringWidget);
		yield return new WaitForSeconds(0.5f);
		GameMaster.RequestEnterMapNode(enteringWidget.X, enteringWidget.Y);
	}

	public void EnterNode(MapNodeWidget enteringWidget)
	{
		MapNodeWidget currentWidget = CurrentWidget;
		MapNodeWidget[,] mapNodeWidgets = _mapNodeWidgets;
		foreach (MapNodeWidget mapNodeWidget in mapNodeWidgets)
		{
			if ((bool)mapNodeWidget && !(mapNodeWidget == CurrentWidget) && mapNodeWidget.Status == MapNodeWidget.WidgetStatus.Active)
			{
				mapNodeWidget.SetButtonInactive();
			}
		}
		EdgeKey key = new EdgeKey(currentWidget.X, currentWidget.Y, enteringWidget.X, enteringWidget.Y);
		if (_mapLineWidgets.TryGetValue(key, out var value))
		{
			value.SetLineStatus(MapLineWidget.LineStatus.Acrossing);
			return;
		}
		RandomGen randomGen = new RandomGen(GameRun.UISeed);
		for (int k = 0; k < GameRun.CurrentStage.Level; k++)
		{
			randomGen.NextULong();
		}
		MapLineWidget mapLineWidget = UnityEngine.Object.Instantiate(lineTemplate, lineHolder);
		mapLineWidget.Initialize(currentWidget, enteringWidget, randomGen);
		_mapLineWidgets.Add(key, mapLineWidget);
		mapLineWidget.SetLineStatus(MapLineWidget.LineStatus.Acrossing);
		mapLineWidget.SetLineCrossing();
	}

	private void GenerateMapUI()
	{
		foreach (Transform item3 in nodeHolder)
		{
			UnityEngine.Object.Destroy(item3.gameObject);
		}
		foreach (Transform item4 in lineHolder)
		{
			UnityEngine.Object.Destroy(item4.gameObject);
		}
		_map = GameRun.CurrentMap;
		RandomGen randomGen = new RandomGen(GameRun.UISeed);
		for (int i = 0; i < GameRun.CurrentStage.Level; i++)
		{
			randomGen.NextULong();
		}
		float num = 0f;
		_mapNodeWidgets = new MapNodeWidget[_map.Levels, _map.Width];
		_mapLineWidgets = new Dictionary<EdgeKey, MapLineWidget>();
		MapNode[,] nodes = _map.Nodes;
		foreach (MapNode mapNode in nodes)
		{
			if (mapNode == null)
			{
				continue;
			}
			MapNodeWidget widget = UnityEngine.Object.Instantiate(mapNodeTemplate, nodeHolder);
			MapNodeWidget.WidgetStatus status = mapNode.Status switch
			{
				MapNodeStatus.NotVisited => MapNodeWidget.WidgetStatus.NotVisited, 
				MapNodeStatus.Active => MapNodeWidget.WidgetStatus.Active, 
				MapNodeStatus.CrossActive => MapNodeWidget.WidgetStatus.CrossActive, 
				MapNodeStatus.Visiting => MapNodeWidget.WidgetStatus.Visiting, 
				MapNodeStatus.Visited => MapNodeWidget.WidgetStatus.Visited, 
				MapNodeStatus.Passed => MapNodeWidget.WidgetStatus.Passed, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			widget.Initialize(mapNode, status, randomGen, GameRun.CurrentStage.Level);
			widget.SetStatus(status);
			widget.Click += () =>
			{
				if (widget.Status == MapNodeWidget.WidgetStatus.Active)
				{
					RequestEnterNode(widget);
					widget.SetStatus(MapNodeWidget.WidgetStatus.Visiting);
					MapNodeWidget[,] mapNodeWidgets2 = _mapNodeWidgets;
					foreach (MapNodeWidget mapNodeWidget4 in mapNodeWidgets2)
					{
						if (!(mapNodeWidget4 == null))
						{
							mapNodeWidget4.GetComponent<GamepadNavigationOrigin>().enabled = false;
						}
					}
				}
				else if (widget.Status == MapNodeWidget.WidgetStatus.CrossActive)
				{
					RequestEnterNode(widget);
					widget.SetStatus(MapNodeWidget.WidgetStatus.Visiting);
					MapNodeWidget[,] mapNodeWidgets2 = _mapNodeWidgets;
					foreach (MapNodeWidget mapNodeWidget5 in mapNodeWidgets2)
					{
						if (!(mapNodeWidget5 == null))
						{
							mapNodeWidget5.GetComponent<GamepadNavigationOrigin>().enabled = false;
						}
					}
				}
			};
			MapNodeWidget mapNodeWidget = widget;
			mapNodeWidget.Grid = _map.Type switch
			{
				GameMap.UiType.SingleRoute => new Vector2((float)mapNode.X * 600f + 800f, (float)mapNode.Y * 350f), 
				GameMap.UiType.ThreeRoute => (Vector2)(mapNode.Y switch
				{
					0 => new Vector3((float)mapNode.X * 600f + 800f, 0f), 
					1 => new Vector3((float)mapNode.X * 600f + 800f, 350f), 
					2 => new Vector3((float)mapNode.X * 600f + 800f, -350f), 
					_ => throw new ArgumentOutOfRangeException(), 
				}), 
				GameMap.UiType.NormalGame => (Vector2)((mapNode.Y == 0) ? new Vector3((float)mapNode.X * 600f + 800f, 0f) : new Vector3((float)mapNode.X * 600f + 800f, ((float)mapNode.Y - 2.5f) * 350f)), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			if (_useRandom)
			{
				widget.Grid = new Vector2(widget.Grid.x + UnityEngine.Random.Range(-40f, 40f), widget.Grid.y + UnityEngine.Random.Range(-40f, 40f));
			}
			if (mapNode.StationType == StationType.Boss)
			{
				widget.Grid = new Vector2(widget.Grid.x + 400f, widget.Grid.y);
			}
			if (widget.Grid.x > num)
			{
				num = widget.Grid.x;
			}
			_mapNodeWidgets[mapNode.X, mapNode.Y] = widget;
			SimpleTooltipSource.CreateDirect(widget.gameObject, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Center).SetDirect(("Map." + widget.MapNode.StationType).Localize());
		}
		content.sizeDelta = new Vector2(Mathf.Max(num + 800f, 3840f), content.sizeDelta.y);
		MapNodeWidget[,] mapNodeWidgets = _mapNodeWidgets;
		foreach (MapNodeWidget mapNodeWidget2 in mapNodeWidgets)
		{
			if (!mapNodeWidget2)
			{
				continue;
			}
			mapNodeWidget2.transform.localPosition = mapNodeWidget2.Grid;
			if (mapNodeWidget2.MapNode.FollowerList.Count <= 0)
			{
				continue;
			}
			foreach (int follower in mapNodeWidget2.MapNode.FollowerList)
			{
				MapLineWidget mapLineWidget = UnityEngine.Object.Instantiate(lineTemplate, lineHolder);
				MapNodeWidget mapNodeWidget3 = _mapNodeWidgets[mapNodeWidget2.MapNode.X + 1, follower];
				mapLineWidget.Initialize(mapNodeWidget2, mapNodeWidget3, randomGen);
				_mapLineWidgets.Add(new EdgeKey(mapNodeWidget2.X, mapNodeWidget2.Y, mapNodeWidget3.X, mapNodeWidget3.Y), mapLineWidget);
			}
		}
		foreach (var item5 in _map.Path.Zip(_map.Path.Skip(1)))
		{
			MapNode item = item5.Item1;
			MapNode item2 = item5.Item2;
			EdgeKey key = new EdgeKey(item.X, item.Y, item2.X, item2.Y);
			if (_mapLineWidgets.TryGetValue(key, out var value))
			{
				value.SetLineStatus(MapLineWidget.LineStatus.Acrossed);
				continue;
			}
			for (int num2 = 0; num2 < GameRun.CurrentStage.Level; num2++)
			{
				randomGen.NextULong();
			}
			MapLineWidget mapLineWidget2 = UnityEngine.Object.Instantiate(lineTemplate, lineHolder);
			mapLineWidget2.Initialize(_mapNodeWidgets[item.X, item.Y], _mapNodeWidgets[item2.X, item2.Y], randomGen);
			_mapLineWidgets.Add(key, mapLineWidget2);
			mapLineWidget2.SetLineStatus(MapLineWidget.LineStatus.Acrossing);
			mapLineWidget2.SetLineCrossing();
		}
		SetEnemyInStage(GameRun.CurrentStage);
	}

	private void UpdateMapNodesStatus()
	{
		if (_map != GameRun.CurrentMap)
		{
			GenerateMapUI();
		}
		else
		{
			if (_map == null)
			{
				return;
			}
			MapNodeWidget[,] mapNodeWidgets = _mapNodeWidgets;
			foreach (MapNodeWidget mapNodeWidget in mapNodeWidgets)
			{
				if ((object)mapNodeWidget != null)
				{
					MapNode status = _map.Nodes[mapNodeWidget.X, mapNodeWidget.Y];
					mapNodeWidget.SetStatus(status);
				}
			}
			foreach (MapLineWidget value in _mapLineWidgets.Values)
			{
				if ((value.SourceX < CurrentWidget.X && value.Status == MapLineWidget.LineStatus.NotAcrossed) || value.Status == MapLineWidget.LineStatus.Active)
				{
					value.SetLineStatus(MapLineWidget.LineStatus.Passed);
				}
			}
		}
	}

	private void OnEnemyInStageButtonClicked()
	{
		ShowEnemyInStage(!enemyInStageRoot.gameObject.activeSelf);
	}

	private void ShowEnemyInStage(bool on)
	{
		enemyInStageRoot.gameObject.SetActive(on);
	}

	private void SetEnemyInStage(Stage stage)
	{
		foreach (Transform item in enemyInsStageLayout)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		CreateWidget("第一节敌人", isTitle: true);
		foreach (RandomPoolEntry<string> item2 in stage.EnemyPoolAct1)
		{
			CreateWidgetForEnemy(item2.Elem);
		}
		CreateWidget("第二节敌人", isTitle: true);
		foreach (RandomPoolEntry<string> item3 in stage.EnemyPoolAct2)
		{
			CreateWidgetForEnemy(item3.Elem);
		}
		CreateWidget("第三节敌人", isTitle: true);
		foreach (RandomPoolEntry<string> item4 in stage.EnemyPoolAct3)
		{
			CreateWidgetForEnemy(item4.Elem);
		}
		CreateWidget("精英敌人", isTitle: true);
		foreach (RandomPoolEntry<string> item5 in stage.EliteEnemyPool)
		{
			CreateWidgetForEnemy(item5.Elem);
		}
		CreateWidget("Boss", isTitle: true);
		foreach (RandomPoolEntry<string> item6 in stage.BossPool)
		{
			CreateWidgetForEnemy(item6.Elem);
		}
		CreateWidget("冒险", isTitle: true);
		foreach (RandomPoolEntry<Type> item7 in stage.AdventurePool)
		{
			Adventure adventure = Library.CreateAdventure(item7.Elem.Name);
			CreateWidget(adventure.HostName + ": " + adventure.Title);
		}
		void CreateWidget(string text, bool isTitle = false)
		{
			Image image = UnityEngine.Object.Instantiate(enemyInStageTemplate, enemyInsStageLayout);
			TextMeshProUGUI component = image.transform.Find("Text").GetComponent<TextMeshProUGUI>();
			if (isTitle)
			{
				image.color = Title;
			}
			if (isTitle)
			{
				component.text = "——" + text;
			}
			else
			{
				component.text = text;
			}
			image.gameObject.SetActive(value: true);
		}
		void CreateWidgetForEnemy(string enemyGroupId)
		{
			EnemyGroupConfig enemyGroupConfig = EnemyGroupConfig.FromId(enemyGroupId);
			CreateWidget((enemyGroupConfig != null) ? enemyGroupConfig.Name : enemyGroupId);
		}
	}
}
