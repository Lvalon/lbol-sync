using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.SaveData;
using LBoL.Core.Stations;
using LBoL.Core.Units;
using LBoL.EntityLib.Exhibits;
using LBoL.Presentation.I10N;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Panels;

[DisallowMultipleComponent]
public sealed class HistoryPanel : UiPanel, IInputActionHandler
{
	[SerializeField]
	private CanvasGroup rootCanvasGroup;

	[SerializeField]
	private ScrollRect listScrollRect;

	[SerializeField]
	private RectTransform listContent;

	[SerializeField]
	private RecordRow recordRowTemplate;

	[SerializeField]
	private RectTransform dataParent;

	[SerializeField]
	private Image characterImage;

	[SerializeField]
	private TextMeshProUGUI characterNameText;

	[SerializeField]
	private TextMeshProUGUI topInfoText;

	[SerializeField]
	private TextMeshProUGUI seedText;

	[SerializeField]
	private TextMeshProUGUI seedCopyHint;

	[SerializeField]
	private Button seedButton;

	[SerializeField]
	private RectTransform exhibitsParent;

	[SerializeField]
	private RectTransform cardsParent;

	[SerializeField]
	private RectTransform baseManaParent;

	[SerializeField]
	private RectTransform mapNodeParent;

	[SerializeField]
	private RecordCardCell cardCellTemplate;

	[Header("Resources")]
	[SerializeField]
	private MapNodeWidget mapNodeTemplate;

	[SerializeField]
	private BaseManaWidget baseManaTemplate;

	[SerializeField]
	private ExhibitWidget exhibitTemplate;

	[SerializeField]
	private AssociationList<string, Sprite> characterPortraits;

	[SerializeField]
	private AssociationList<string, Sprite> characterDefeatPortraits;

	[SerializeField]
	private AssociationList<StationType, Sprite> mapIconTable;

	private List<GameRunRecordSaveData> _records;

	private RecordRow _prevSelected;

	private void Awake()
	{
		recordRowTemplate.gameObject.SetActive(value: false);
		cardCellTemplate.gameObject.SetActive(value: false);
		mapNodeTemplate.gameObject.SetActive(value: false);
		seedButton.onClick.AddListener(CopySeed);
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
			row.Set(record);
			row.IsSelected = false;
			num += rectTransform.sizeDelta.y + num2;
			row.Click += () =>
			{
				if ((bool)_prevSelected)
				{
					_prevSelected.IsSelected = false;
				}
				_prevSelected = row;
				row.IsSelected = true;
				SetRecord(record);
			};
			_prevSelected = row;
		}
		listContent.sizeDelta = listContent.sizeDelta.WithY(num);
		listScrollRect.ScrollToBottom();
		if ((bool)_prevSelected)
		{
			_prevSelected.IsSelected = true;
			SetRecord(_prevSelected.Record);
		}
		else
		{
			ClearRecord();
		}
		rootCanvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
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
		Hide();
	}

	private void SetRecord(GameRunRecordSaveData record)
	{
		try
		{
			PlayerUnit playerUnit = Library.TryCreatePlayerUnit(record.Player);
			if (playerUnit != null)
			{
				characterNameText.text = playerUnit.Name;
			}
			else
			{
				characterNameText.text = "<Error>";
			}
			if (record.ResultType != GameResultType.Failure)
			{
				characterImage.sprite = (characterPortraits.TryGetValue(record.Player, out var value) ? value : null);
			}
			else
			{
				characterImage.sprite = (characterDefeatPortraits.TryGetValue(record.Player, out var value2) ? value2 : null);
			}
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
			seedText.text = RandomGen.SeedToString(record.Seed);
			topInfoText.text = stringBuilder.ToString();
			baseManaParent.DestroyChildren();
			if (ManaGroup.TryParse(record.BaseMana, out var result2))
			{
				foreach (ManaColor item in result2.EnumerateComponents())
				{
					UnityEngine.Object.Instantiate(baseManaTemplate, baseManaParent).SetColor(item);
				}
			}
			exhibitsParent.DestroyChildren();
			string[] exhibits = record.Exhibits;
			foreach (string text in exhibits)
			{
				Exhibit exhibit = Library.TryCreateExhibit(text);
				if (exhibit == null)
				{
					Debug.LogError("[HistoryPanel] Missing " + text + " in current version");
					exhibit = Library.CreateExhibit<KongZhanpinhe>();
				}
				UnityEngine.Object.Instantiate(exhibitTemplate, exhibitsParent).Exhibit = exhibit;
			}
			cardsParent.DestroyChildren();
			foreach (var item2 in from c in record.Cards
				group c by (Id: c.Id, Upgraded: c.Upgraded) into g
				select new
				{
					Card = g.First(),
					Count = g.Count(),
					Upgraded = g.Key.Upgraded
				})
			{
				Card card = Library.TryCreateCard(item2.Card.Id, item2.Upgraded);
				if (card == null)
				{
					Debug.LogError("[HistoryPanel] Missing " + item2.Card.Id + " in current version");
					continue;
				}
				RecordCardCell recordCardCell = UnityEngine.Object.Instantiate(cardCellTemplate, cardsParent);
				recordCardCell.Card = card;
				recordCardCell.Num = item2.Count;
				recordCardCell.gameObject.SetActive(value: true);
			}
			dataParent.gameObject.SetActive(value: true);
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
		dataParent.gameObject.SetActive(value: false);
	}

	private void CopySeed()
	{
		GUIUtility.systemCopyBuffer = seedText.text;
		StartCoroutine(CopySeedRunner());
	}

	private IEnumerator CopySeedRunner()
	{
		seedCopyHint.gameObject.SetActive(value: true);
		yield return new WaitForSeconds(0.5f);
		seedCopyHint.gameObject.SetActive(value: false);
	}
}
