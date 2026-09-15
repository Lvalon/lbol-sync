using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Helpers;
using LBoL.Core.SaveData;
using LBoL.EntityLib.Cards.Others;
using LBoL.EntityLib.Exhibits;
using LBoL.Presentation.I10N;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Panels;

[DisallowMultipleComponent]
public sealed class HistoryPanel : UiPanel, IInputActionHandler
{
	[Serializable]
	public sealed class AvatarGroup
	{
		public Sprite Normal;

		public Sprite TrueEnd;

		public Sprite Failure;
	}

	[SerializeField]
	private CanvasGroup rootCanvasGroup;

	[SerializeField]
	private ScrollRect listScrollRect;

	[SerializeField]
	private RectTransform listContent;

	[SerializeField]
	private RecordRow recordRowTemplate;

	[Header("Details Page")]
	[SerializeField]
	private CanvasGroup detailPageGroup;

	[SerializeField]
	private Image difficultyIcon;

	[SerializeField]
	private GameObject puzzlesParent;

	[SerializeField]
	private TextMeshProUGUI modeText;

	[SerializeField]
	private TextMeshProUGUI puzzleText;

	[SerializeField]
	private GameObject[] puzzleIcons;

	[SerializeField]
	private GameObject jadeBoxParent;

	[SerializeField]
	private TextMeshProUGUI jadeBoxNamesText;

	[SerializeField]
	private TextMeshProUGUI manaText;

	[SerializeField]
	private RectTransform baseManaParent;

	[SerializeField]
	private TextMeshProUGUI moneyText;

	[SerializeField]
	private RectTransform entityArea;

	[SerializeField]
	private RectTransform manaMoneyTitle;

	[SerializeField]
	private RectTransform exhibitsTitle;

	[SerializeField]
	private TextMeshProUGUI exhibitText;

	[SerializeField]
	private TextMeshProUGUI exhibitStatsText;

	[SerializeField]
	private RectTransform exhibitsParent;

	[SerializeField]
	private RectTransform cardsTitle;

	[SerializeField]
	private TextMeshProUGUI cardText;

	[SerializeField]
	private TextMeshProUGUI cardStatsText;

	[SerializeField]
	private RectTransform cardsParent;

	[SerializeField]
	private RecordCardCell cardCellTemplate;

	[SerializeField]
	private TextMeshProUGUI seedText;

	[SerializeField]
	private TextMeshProUGUI seedCopyHint;

	[SerializeField]
	private Button seedButton;

	[SerializeField]
	private TextMeshProUGUI playedTimeText;

	[SerializeField]
	private Image packImage;

	[SerializeField]
	private Sprite packSprite;

	[SerializeField]
	private Sprite noPackSprite;

	[Header("Resources")]
	[SerializeField]
	private BaseManaWidget baseManaTemplate;

	[SerializeField]
	private ExhibitWidget exhibitTemplate;

	[SerializeField]
	private AssociationList<GameDifficulty, Sprite> difficultyIcons;

	[SerializeField]
	private AssociationList<string, AvatarGroup> avatarTable;

	[Header("Text Colors")]
	[SerializeField]
	private AssociationList<Rarity, Color> rarityColors;

	[SerializeField]
	private Color misfortuneColor;

	private List<GameRunRecordSaveData> _records;

	private RecordRow _prevSelected;

	private string seedString;

	private SimpleTooltipSource _packTooltipSource;

	private Sequence _sequence;

	private void Awake()
	{
		recordRowTemplate.gameObject.SetActive(value: false);
		cardCellTemplate.gameObject.SetActive(value: false);
		seedButton.onClick.AddListener(CopySeed);
		_packTooltipSource = SimpleTooltipSource.CreateDirect(packImage.gameObject, "Cards.PackTitle".Localize(), "Cards.PackNone".Localize()).WithPosition(TooltipDirection.Top, TooltipAlignment.Center);
	}

	protected override void OnShowing()
	{
		_records = GameMaster.GetGameRunHistory();
		listContent.DestroyChildren();
		float num = 10f;
		float num2 = 10f;
		_prevSelected = null;
		foreach (GameRunRecordSaveData record in _records)
		{
			RecordRow row = UnityEngine.Object.Instantiate(recordRowTemplate, listContent);
			row.gameObject.SetActive(value: true);
			RectTransform rectTransform = (RectTransform)row.transform;
			rectTransform.anchoredPosition = new Vector2(0f, 0f - num);
			AvatarGroup valueOrDefault = avatarTable.GetValueOrDefault(record.Player, null);
			Sprite sprite = ((valueOrDefault == null) ? null : (record.ResultType switch
			{
				GameResultType.Failure => valueOrDefault.Failure, 
				GameResultType.NormalEnd => valueOrDefault.Normal, 
				GameResultType.TrueEndFail => valueOrDefault.Normal, 
				GameResultType.TrueEnd => valueOrDefault.TrueEnd, 
				_ => throw new ArgumentOutOfRangeException(), 
			}));
			Sprite avatar = sprite;
			row.Set(avatar, record);
			row.SetSelected(selected: false, tween: false);
			num += rectTransform.sizeDelta.y + num2;
			row.Click += () =>
			{
				OnRecordRowClick(row, record);
			};
			row.GetComponent<GamepadButtonCursor>().OnClick.AddListener(() =>
			{
				OnRecordRowClick(row, record);
			});
			_prevSelected = row;
			row.GetComponent<GamepadButtonCursor>().gameObject.AddComponent<GamepadScrollRectItem>();
		}
		listContent.sizeDelta = listContent.sizeDelta.WithY(num);
		listScrollRect.ScrollToBottom();
		if ((bool)_prevSelected)
		{
			_prevSelected.SetSelected(selected: true, tween: false);
			SetRecord(_prevSelected.Record);
			_prevSelected.gameObject.AddComponent<GamepadNavigationOrigin>();
		}
		else
		{
			ClearRecord();
		}
		rootCanvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	public override void OnLocaleChanged()
	{
		if (_prevSelected != null)
		{
			SetRecord(_prevSelected.Record);
		}
		foreach (var item2 in PuzzleFlags.AllPuzzleFlags.WithIndices())
		{
			int item = item2.index;
			PuzzleFlagDisplayWord displayWord = PuzzleFlags.GetDisplayWord(item2.elem);
			SimpleTooltipSource.CreateDirect(puzzleIcons[item], displayWord.Name, displayWord.Description);
		}
	}

	protected override void OnHiding()
	{
		rootCanvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	protected override void OnHided()
	{
		listContent.DestroyChildren();
		ClearRecord();
	}

	void IInputActionHandler.OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
		Hide();
	}

	public void OnRecordRowClick(RecordRow row, GameRunRecordSaveData record)
	{
		if ((bool)_prevSelected)
		{
			if (_prevSelected == row)
			{
				return;
			}
			_prevSelected.SetSelected(selected: false, tween: true);
		}
		_prevSelected = row;
		row.SetSelected(selected: true, tween: true);
		SetRecord(record);
	}

	private unsafe void SetRecord(GameRunRecordSaveData record)
	{
		try
		{
			detailPageGroup.gameObject.SetActive(value: true);
			detailPageGroup.DOKill();
			detailPageGroup.DOFade(1f, 0.5f).From(0f).SetLink(detailPageGroup.gameObject)
				.SetTarget(detailPageGroup);
			StringBuilder stringBuilder = new StringBuilder();
			if (Utils.TryParseIso8601Timestamp(record.SaveTimestamp, out var result))
			{
				stringBuilder.AppendLine(result.ToString(L10nManager.Info.Culture));
			}
			else
			{
				stringBuilder.AppendLine("？时？刻");
			}
			stringBuilder.AppendLine($"Tooltip.Difficulty{record.Difficulty}.Name".Localize());
			if (record.ResultType == GameResultType.Failure)
			{
				string failingEnemyGroup = record.FailingEnemyGroup;
				if (failingEnemyGroup != null)
				{
					stringBuilder.Append("<color=#ff0000>").Append("GameResult.FailReason".Localize()).Append(failingEnemyGroup)
						.Append("</color>")
						.AppendLine();
				}
				else
				{
					string failingAdventure = record.FailingAdventure;
					if (failingAdventure != null)
					{
						Adventure adventure = Library.TryCreateAdventure(failingAdventure);
						if (adventure != null)
						{
							stringBuilder.Append("<color=#ff0000>").Append("GameResult.FailReason".Localize()).Append(adventure.Title)
								.Append("</color>")
								.AppendLine();
						}
						else
						{
							stringBuilder.Append("<color=#ff0000>").Append("GameResult.FailReason".Localize()).Append("GameResult.Deprecated".Localize())
								.Append("</color>")
								.AppendLine();
						}
					}
					else
					{
						stringBuilder.AppendLine("<color=#ffff00>Abandon</color>");
					}
				}
			}
			else
			{
				StringBuilder stringBuilder2 = stringBuilder;
				stringBuilder2.AppendLine(record.ResultType switch
				{
					GameResultType.NormalEnd => "GameResult.NormalEnd".Localize(), 
					GameResultType.TrueEndFail => "GameResult.TrueEndFail".Localize(), 
					GameResultType.TrueEnd => "GameResult.TrueEnd".Localize(), 
					_ => throw new ArgumentOutOfRangeException(), 
				});
			}
			difficultyIcon.sprite = difficultyIcons.GetValueOrDefault(record.Difficulty, null);
			string text = ((record.Mode == GameMode.StoryMode) ? "StartGame.StoryMode".Localize() : "StartGame.FreeMode".Localize());
			if (record.Puzzles != PuzzleFlag.None)
			{
				puzzlesParent.SetActive(value: true);
				string text2 = "UI.Numbers".LocalizeStrings()[PuzzleFlags.EnumerateComponents(record.Puzzles).Count()];
				puzzleText.text = "History.Puzzles".LocalizeFormat(text, text2);
				foreach (var (num, puzzleFlag) in PuzzleFlags.AllPuzzleFlags.WithIndices())
				{
					puzzleIcons[num].SetActive(record.Puzzles.HasFlag(puzzleFlag));
				}
				modeText.gameObject.SetActive(value: false);
			}
			else
			{
				puzzlesParent.SetActive(value: false);
				modeText.gameObject.SetActive(value: true);
				modeText.SetText(text);
			}
			string[] jadeBoxes = record.JadeBoxes;
			if (jadeBoxes != null && jadeBoxes.Length > 0)
			{
				jadeBoxParent.SetActive(value: true);
				List<string> list = new List<string>();
				jadeBoxes = record.JadeBoxes;
				foreach (string text3 in jadeBoxes)
				{
					JadeBox jadeBox = Library.TryCreateJadeBox(text3);
					if (jadeBox != null)
					{
						list.Add(jadeBox.Name);
					}
					else
					{
						Debug.LogError("JadeBox " + text3 + " not found");
					}
				}
				jadeBoxNamesText.text = string.Join(" ", list);
			}
			else
			{
				jadeBoxParent.SetActive(value: false);
			}
			manaText.text = "History.Mana".Localize();
			moneyText.text = "<sprite=\"Point\" name=\"Heart\"> " + record.MaxHp + "  <sprite=\"Point\" name=\"Gold\"> " + record.TotalMoney + "  <sprite=\"Point\" name=\"Point\"> " + record.BluePoint;
			baseManaParent.DestroyChildren();
			if (ManaGroup.TryParse(record.BaseMana, out var result2))
			{
				foreach (ManaColor item5 in result2.EnumerateComponents())
				{
					UnityEngine.Object.Instantiate(baseManaTemplate, baseManaParent).SetBaseMana(item5);
				}
			}
			Dictionary<Rarity, int> dictionary = new Dictionary<Rarity, int>();
			exhibitsParent.DestroyChildren();
			Vector2 sizeDelta = exhibitsParent.sizeDelta;
			int num2 = 100;
			int num3 = 20;
			int num4 = 20;
			int num5 = ((record.Exhibits.Length != 0) ? ((record.Exhibits.Length - 1) / num4 + 1) : 0);
			foreach (var item6 in record.Exhibits.WithIndices())
			{
				int item = item6.index;
				string item2 = item6.elem;
				Exhibit exhibit = Library.TryCreateExhibit(item2);
				if (exhibit == null)
				{
					Debug.LogError("[HistoryPanel] Missing " + item2 + " in current version");
					exhibit = Library.CreateExhibit<KongZhanpinhe>();
				}
				ExhibitWidget exhibitWidget = UnityEngine.Object.Instantiate(exhibitTemplate, exhibitsParent);
				exhibitWidget.Exhibit = exhibit;
				exhibitWidget.ShowCounter = false;
				RectTransform rectTransform = exhibitWidget.RectTransform;
				Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0f, 1f));
				rectTransform.anchorMin = anchorMin;
				int i = item % num4;
				int num6 = item / num4;
				int num7 = i;
				int num8 = num6;
				rectTransform.anchoredPosition = new Vector2((num2 + num3) * num7 + num2 / 2, -(num2 + num3) * num8 - num2 / 2);
				Rarity rarity = exhibit.Config.Rarity;
				dictionary[rarity] = dictionary.GetValueOrDefault(rarity, 0) + 1;
			}
			exhibitsParent.sizeDelta = new Vector2(sizeDelta.x, (num5 > 0) ? (num5 * (num2 + num3)) : 0);
			exhibitText.text = "History.Exhibit".LocalizeFormat(record.Exhibits.Length);
			List<string> list2 = new List<string>();
			byte* ptr = stackalloc byte[20];
			*(int*)ptr = 4;
			*(int*)(ptr + sizeof(Rarity)) = 3;
			*(int*)(ptr + (nint)2 * (nint)sizeof(Rarity)) = 2;
			*(int*)(ptr + (nint)3 * (nint)sizeof(Rarity)) = 1;
			*(int*)(ptr + (nint)4 * (nint)sizeof(Rarity)) = 0;
			Span<Rarity> span = new Span<Rarity>(ptr, 5);
			for (int i = 0; i < span.Length; i++)
			{
				Rarity key = span[i];
				if (dictionary.TryGetValue(key, out var value))
				{
					Color valueOrDefault = rarityColors.GetValueOrDefault(key, Color.white);
					string text4 = "History.StatsSegment".LocalizeFormat(("Rarity." + key).Localize(), value);
					list2.Add(UiUtils.WrapByColor(text4, valueOrDefault));
				}
			}
			exhibitStatsText.text = string.Join("   ", list2);
			Dictionary<Rarity, int> dictionary2 = new Dictionary<Rarity, int>();
			int num9 = 0;
			cardsParent.DestroyChildren();
			var list3 = (from c in record.Cards
				group c by (Id: c.Id, Upgraded: c.Upgraded, UpgradeCounter: c.UpgradeCounter) into g
				select new
				{
					Card = g.First(),
					Count = g.Count(),
					Upgraded = g.Key.Upgraded,
					UpgradeCounter = g.Key.UpgradeCounter
				}).ToList();
			foreach (var item7 in list3.WithIndices())
			{
				int item3 = item7.index;
				var item4 = item7.elem;
				Card card = Library.TryCreateCard(item4.Card.Id, item4.Upgraded, item4.UpgradeCounter);
				if (card == null)
				{
					HistoryCard historyCard = Library.CreateCard<HistoryCard>(item4.Upgraded);
					historyCard.CardId = item4.Card.Id;
					card = historyCard;
				}
				RecordCardCell recordCardCell = UnityEngine.Object.Instantiate(cardCellTemplate, cardsParent);
				recordCardCell.Card = card;
				recordCardCell.SetNum(item4.Count);
				recordCardCell.gameObject.SetActive(value: true);
				if (card.CardType == CardType.Misfortune)
				{
					recordCardCell.SetBorderColor(misfortuneColor);
					num9 += item4.Count;
				}
				else
				{
					Rarity rarity2 = card.Config.Rarity;
					Color valueOrDefault2 = rarityColors.GetValueOrDefault(rarity2, Color.white);
					recordCardCell.SetBorderColor(valueOrDefault2);
					dictionary2[rarity2] = dictionary2.GetValueOrDefault(rarity2, 0) + item4.Count;
				}
				int i = item3 / 4;
				int num10 = item3 % 4;
				int num11 = i;
				int num12 = num10;
				recordCardCell.RectTransform.anchoredPosition = new Vector2(656 * num12, -104 * num11);
			}
			int num13 = (list3.Count + 1) / 4 * 104;
			cardsParent.sizeDelta = cardsParent.sizeDelta.WithY(num13);
			cardText.text = "History.Card".LocalizeFormat(record.Cards.Length);
			List<string> list4 = new List<string>();
			byte* ptr2 = stackalloc byte[12];
			*(int*)ptr2 = 2;
			*(int*)(ptr2 + sizeof(Rarity)) = 1;
			*(int*)(ptr2 + (nint)2 * (nint)sizeof(Rarity)) = 0;
			span = new Span<Rarity>(ptr2, 3);
			for (int i = 0; i < span.Length; i++)
			{
				Rarity key2 = span[i];
				if (dictionary2.TryGetValue(key2, out var value2))
				{
					Color valueOrDefault3 = rarityColors.GetValueOrDefault(key2, Color.white);
					string text5 = "History.StatsSegment".LocalizeFormat(("Rarity." + key2).Localize(), value2);
					list4.Add(UiUtils.WrapByColor(text5, valueOrDefault3));
				}
			}
			if (num9 > 0)
			{
				string text6 = "History.StatsSegment".LocalizeFormat("CardType.Misfortune".Localize(), num9);
				list4.Add(UiUtils.WrapByColor(text6, misfortuneColor));
			}
			cardStatsText.text = string.Join("   ", list4);
			Vector2 zero = Vector2.zero;
			manaMoneyTitle.anchoredPosition = zero;
			zero.y -= manaMoneyTitle.sizeDelta.y;
			exhibitsTitle.anchoredPosition = zero;
			zero.y -= exhibitsTitle.sizeDelta.y;
			exhibitsParent.anchoredPosition = zero;
			zero.y -= exhibitsParent.sizeDelta.y;
			cardsTitle.anchoredPosition = zero;
			zero.y -= cardsTitle.sizeDelta.y;
			cardsParent.anchoredPosition = zero;
			zero.y -= cardsParent.sizeDelta.y;
			entityArea.sizeDelta = entityArea.sizeDelta.WithY(0f - zero.y);
			seedString = RandomGen.SeedToString(record.Seed);
			if (record.GameVersion.IsNullOrEmpty())
			{
				seedText.text = seedString;
			}
			else if (record.IsAutoSeed)
			{
				seedText.text = seedString + "    " + "History.AutoSeed".Localize();
			}
			else
			{
				seedText.text = seedString + "    " + "History.NotAutoSeed".Localize();
			}
			string text7 = "";
			if (!record.GameVersion.IsNullOrEmpty())
			{
				text7 = text7 + record.GameVersion + "    ";
				text7 = ((!record.ShowRandomResult) ? (text7 + UiUtils.WrapByColor("StartGame.NotShowRandomResult".Localize(), GlobalConfig.UiRed)) : (text7 + UiUtils.WrapByColor("StartGame.ShowRandomResult".Localize(), GlobalConfig.UiRed)));
				text7 = text7 + "    " + UiUtils.WrapByColor("History.ReloadTimes".LocalizeFormat(record.ReloadTimes), GlobalConfig.UiBlue) + "    ";
			}
			text7 += "History.PlayedTime".LocalizeFormat(Utils.SecondsToHHMMSS(record.TotalSeconds));
			playedTimeText.text = text7;
			if (record.Packs == null || record.Packs.Length == 0)
			{
				packImage.sprite = noPackSprite;
				_packTooltipSource.SetDirect("Cards.PackTitle".Localize(), "Cards.PackNone".Localize());
				return;
			}
			string[] packs = record.Packs;
			packImage.sprite = packSprite;
			StringBuilder stringBuilder3 = new StringBuilder();
			foreach (var (num14, key3) in packs.WithIndices())
			{
				stringBuilder3.Append((num14 + 1).ToString());
				stringBuilder3.Append(". ");
				IDisplayWord packDisplayWord = Packs.GetPackDisplayWord(key3);
				stringBuilder3.Append(packDisplayWord.Name);
				if (num14 < packs.Length - 1)
				{
					stringBuilder3.Append("\\n");
				}
			}
			_packTooltipSource.SetDirect("Cards.PackTitle".Localize(), stringBuilder3.ToString());
		}
		catch (Exception exception)
		{
			Debug.LogError("[RecordPanel] Failed to show record on " + record.SaveTimestamp);
			Debug.LogException(exception);
			ClearRecord();
		}
	}

	private void ClearRecord()
	{
		detailPageGroup.gameObject.SetActive(value: false);
		detailPageGroup.DOKill();
	}

	private void CopySeed()
	{
		GUIUtility.systemCopyBuffer = seedString;
		seedCopyHint.gameObject.SetActive(value: true);
		_sequence.Kill();
		_sequence = DOTween.Sequence().Append(seedCopyHint.DOFade(1f, 0.2f).From(0f)).AppendInterval(0.6f)
			.Append(seedCopyHint.DOFade(0f, 0.2f))
			.AppendCallback(() =>
			{
				seedCopyHint.gameObject.SetActive(value: false);
			})
			.SetUpdate(isIndependentUpdate: true);
	}
}
