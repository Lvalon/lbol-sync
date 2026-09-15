using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Helpers;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.Presentation.I10N;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class EntityTooltipWidget : MonoBehaviour
{
	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private Image rarityBar;

	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private TextMeshProUGUI rarityText;

	[SerializeField]
	private TextMeshProUGUI mainDescription;

	[SerializeField]
	private TextMeshProUGUI dwNameTemplate;

	[SerializeField]
	private TextMeshProUGUI dwDescriptionTemplate;

	[SerializeField]
	private TextMeshProUGUI flavorText;

	[SerializeField]
	private RectTransform extraTextRoot;

	[SerializeField]
	private TextMeshProUGUI upgradeText;

	[SerializeField]
	private TextMeshProUGUI packText;

	[SerializeField]
	private TextMeshProUGUI poolText;

	[SerializeField]
	private float minHeight;

	[SerializeField]
	private AssociationList<Rarity, Sprite> raritySpriteTable;

	private float _initWidth;

	private float _initHeight;

	private Vector2 _dwOffsetBase;

	public bool withExtraHeight = true;

	private const float FadeInDuration = 0.1f;

	private const float FadeInDelay = 0.2f;

	[Header("Appearance")]
	public bool instantShow;

	private const float MaxHeight = 900f;

	private readonly List<TextMeshProUGUI> _dws = new List<TextMeshProUGUI>();

	public RectTransform RectTransform => (RectTransform)transform;

	private void Awake()
	{
		Vector2 sizeDelta = root.sizeDelta;
		_initWidth = sizeDelta.x;
		_initHeight = sizeDelta.y - dwNameTemplate.rectTransform.sizeDelta.y - dwDescriptionTemplate.rectTransform.sizeDelta.y - flavorText.rectTransform.sizeDelta.y;
		_dwOffsetBase = dwNameTemplate.transform.localPosition;
		dwNameTemplate.gameObject.SetActive(value: false);
		dwDescriptionTemplate.gameObject.SetActive(value: false);
		extraTextRoot.gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		if (!instantShow)
		{
			canvasGroup.DOFade(1f, 0.1f).From(0f).SetDelay(0.2f)
				.SetUpdate(isIndependentUpdate: true);
		}
	}

	private void OnDisable()
	{
		canvasGroup.DOKill();
	}

	private bool SetContent(string title, Rarity rarity, IEnumerable<Keyword> keyWords, IEnumerable<IDisplayWord> displayWords, [CanBeNull] string flvText = null, [CanBeNull] string mainText = null)
	{
		bool result = false;
		float num = _initWidth;
		float num2 = InternalSetContent(title, rarity, keyWords, displayWords, flvText, mainText);
		if (num2 > 900f || GameMaster.PreferWideTooltips)
		{
			num = _initWidth * 1.5f;
			num2 = ResetWidth(num);
			result = true;
		}
		root.sizeDelta = new Vector2(num, (num2 > minHeight) ? num2 : minHeight);
		return result;
	}

	private float InternalSetContent(string title, Rarity rarity, IEnumerable<Keyword> keyWords, IEnumerable<IDisplayWord> displayWords, string flvText, string mainText)
	{
		float num = _initHeight;
		Vector2 dwOffsetBase = _dwOffsetBase;
		titleText.text = title;
		rarityText.text = ("Rarity." + rarity).Localize();
		if (raritySpriteTable.TryGetValue(rarity, out var value))
		{
			rarityBar.sprite = value;
		}
		else
		{
			Debug.Log($"Sprite for rarity '{rarity}' not found");
			rarityBar.sprite = null;
		}
		if (mainText != null)
		{
			mainDescription.text = mainText;
			float y = UiUtils.GetPreferredSize(mainDescription, _initWidth, float.MaxValue).y;
			num += y;
			dwOffsetBase.y -= y;
		}
		bool showVerboseKeywords = GameMaster.ShowVerboseKeywords;
		foreach (Keyword keyWord in keyWords)
		{
			KeywordDisplayWord displayWord = Keywords.GetDisplayWord(keyWord);
			if (!displayWord.IsHidden && (!displayWord.IsVerbose || showVerboseKeywords))
			{
				TextMeshProUGUI textMeshProUGUI = UnityEngine.Object.Instantiate(dwNameTemplate, root);
				textMeshProUGUI.gameObject.SetActive(value: true);
				textMeshProUGUI.text = displayWord.Name;
				textMeshProUGUI.transform.localPosition = dwOffsetBase;
				float y2 = UiUtils.GetPreferredSize(textMeshProUGUI, _initWidth, float.MaxValue).y;
				num += y2;
				dwOffsetBase.y -= y2;
				TextMeshProUGUI textMeshProUGUI2 = UnityEngine.Object.Instantiate(dwDescriptionTemplate, root);
				textMeshProUGUI2.gameObject.SetActive(value: true);
				textMeshProUGUI2.text = displayWord.Description;
				textMeshProUGUI2.transform.localPosition = dwOffsetBase;
				float y3 = UiUtils.GetPreferredSize(textMeshProUGUI2, _initWidth, float.MaxValue).y;
				num += y3;
				dwOffsetBase.y -= y3;
				_dws.Add(textMeshProUGUI);
				_dws.Add(textMeshProUGUI2);
			}
		}
		foreach (IDisplayWord displayWord2 in displayWords)
		{
			TextMeshProUGUI textMeshProUGUI3 = UnityEngine.Object.Instantiate(dwNameTemplate, root);
			textMeshProUGUI3.gameObject.SetActive(value: true);
			textMeshProUGUI3.text = displayWord2.Name;
			textMeshProUGUI3.transform.localPosition = dwOffsetBase;
			float y4 = UiUtils.GetPreferredSize(textMeshProUGUI3, _initWidth, float.MaxValue).y;
			num += y4;
			dwOffsetBase.y -= y4;
			TextMeshProUGUI textMeshProUGUI4 = UnityEngine.Object.Instantiate(dwDescriptionTemplate, root);
			textMeshProUGUI4.gameObject.SetActive(value: true);
			textMeshProUGUI4.text = displayWord2.Description;
			textMeshProUGUI4.transform.localPosition = dwOffsetBase;
			float y5 = UiUtils.GetPreferredSize(textMeshProUGUI4, _initWidth, float.MaxValue).y;
			num += y5;
			dwOffsetBase.y -= y5;
			_dws.Add(textMeshProUGUI3);
			_dws.Add(textMeshProUGUI4);
		}
		flavorText.text = flvText ?? "";
		if (L10nManager.Info.PreferItalicInFlavor)
		{
			flavorText.fontStyle |= FontStyles.Italic;
		}
		else if ((flavorText.fontStyle & FontStyles.Italic) != 0)
		{
			flavorText.fontStyle ^= FontStyles.Italic;
		}
		float y6 = UiUtils.GetPreferredSize(flavorText, _initWidth, float.MaxValue).y;
		y6 = Mathf.Max(10f, y6);
		flavorText.rectTransform.sizeDelta = new Vector2(0f, y6);
		num += y6;
		dwOffsetBase.y -= y6 + 10f;
		return num;
	}

	private float ResetWidth(float width)
	{
		float num = _initHeight;
		Vector2 dwOffsetBase = _dwOffsetBase;
		if (mainDescription.text != null)
		{
			float y = UiUtils.GetPreferredSize(mainDescription, width, float.MaxValue).y;
			num += y;
			dwOffsetBase.y -= y;
		}
		foreach (TextMeshProUGUI dw in _dws)
		{
			dw.transform.localPosition = dwOffsetBase;
			float y2 = UiUtils.GetPreferredSize(dw, width, float.MaxValue).y;
			num += y2;
			dwOffsetBase.y -= y2;
		}
		float y3 = UiUtils.GetPreferredSize(flavorText, width, float.MaxValue).y;
		y3 = Mathf.Max(10f, y3);
		flavorText.rectTransform.sizeDelta = new Vector2(0f, y3);
		num += y3;
		dwOffsetBase.y -= y3 + 10f;
		return num;
	}

	public void SetCard(Card card, bool topLeftAlign = false)
	{
		mainDescription.enabled = card.DetailText != null;
		IReadOnlyList<ManaColor> colors = card.Config.Colors;
		string text = "";
		bool flag = false;
		int count = colors.Count;
		if (count <= 2)
		{
			switch (count)
			{
			case 0:
				text = "Colorless";
				break;
			case 1:
			{
				ManaColor manaColor4 = colors[0];
				if (manaColor4 == ManaColor.Any || manaColor4 == ManaColor.Philosophy)
				{
					Debug.LogError($"Invalid card color for {card.DebugName}: {manaColor4}");
					flag = true;
				}
				text = manaColor4.ToLongName();
				break;
			}
			case 2:
			{
				ManaColor firstOut = colors[0];
				ManaColor secondOut = colors[1];
				if (firstOut == secondOut)
				{
					Debug.LogError($"Invalid card color for {card.DebugName}: Two same color {firstOut}");
					flag = true;
					break;
				}
				if (firstOut == ManaColor.Any || firstOut == ManaColor.Philosophy || secondOut == ManaColor.Any || secondOut == ManaColor.Philosophy)
				{
					Debug.LogError($"Invalid card color for {card.DebugName}: {firstOut} {secondOut}");
					flag = true;
					break;
				}
				if (firstOut == ManaColor.Colorless || secondOut == ManaColor.Colorless)
				{
					text = "MultiColor";
					break;
				}
				if (firstOut > secondOut)
				{
					ManaColor manaColor = secondOut;
					ManaColor manaColor2 = firstOut;
					firstOut = manaColor;
					secondOut = manaColor2;
				}
				if (GameMaster.IsLoopOrder)
				{
					ManaColors.GetLoopOrder(firstOut, secondOut, out firstOut, out secondOut);
				}
				else if (firstOut > secondOut)
				{
					ManaColor manaColor3 = secondOut;
					ManaColor manaColor2 = firstOut;
					firstOut = manaColor3;
					secondOut = manaColor2;
				}
				text = firstOut.ToShortName().ToString() + secondOut.ToShortName();
				break;
			}
			}
		}
		else
		{
			text = "MultiColor";
		}
		string title;
		if (flag)
		{
			title = "<Invalid Color>";
		}
		else
		{
			text = "Tooltip.EntityTitle." + text;
			string owner = card.Config.Owner;
			if (string.IsNullOrEmpty(owner))
			{
				title = "Tooltip.EntityTitle.NeutralTitle".LocalizeFormat(text.Localize(), "Tooltip.EntityTitle.Neutral".Localize());
			}
			else
			{
				UnitName unitName = UnitNameTable.GetName(owner);
				title = "Tooltip.EntityTitle.CharacterTitle".LocalizeFormat(L10nManager.Info.PreferShortName ? unitName.ToString("s") : unitName.ToString(), "Tooltip.EntityTitle.Character".Localize(), text.Localize());
			}
		}
		SetContent(title, card.Config.Rarity, card.EnumerateCardKeywords(), card.EnumerateDisplayWords(GameMaster.ShowVerboseKeywords), card.FlavorText, card.DetailText);
		float num = 0f;
		if (card.IsUpgraded)
		{
			upgradeText.gameObject.SetActive(value: true);
			upgradeText.color = new Color32(95, byte.MaxValue, 153, byte.MaxValue);
			upgradeText.text = "Cards.IsUpgraded".Localize();
		}
		else if (!card.CanUpgrade)
		{
			upgradeText.gameObject.SetActive(value: true);
			upgradeText.color = new Color32(240, 84, 85, byte.MaxValue);
			upgradeText.text = "Cards.UnUpgradable".Localize();
		}
		else
		{
			upgradeText.gameObject.SetActive(value: false);
		}
		if (card.Config.Pack.IsNullOrEmpty())
		{
			packText.gameObject.SetActive(value: false);
		}
		else
		{
			string pack = card.Config.Pack;
			IDisplayWord packDisplayWord = Packs.GetPackDisplayWord(pack);
			bool flag2 = false;
			if (Singleton<GameMaster>.Instance.CurrentGameRun != null)
			{
				flag2 = Singleton<GameMaster>.Instance.CurrentGameRun.Packs.Contains(pack);
			}
			else if (Singleton<GameMaster>.Instance.CurrentProfile != null)
			{
				flag2 = Singleton<GameMaster>.Instance.CurrentProfile.Settings.Packs.Contains(pack);
			}
			packText.gameObject.SetActive(value: true);
			packText.SetText("Cards.PackTooltip".LocalizeFormat(packDisplayWord.Name, (flag2 ? "Cards.PackEnabledSuffix" : "Cards.PackDisabledSuffix").Localize()));
		}
		poolText.gameObject.SetActive(!card.Config.IsPooled);
		if (upgradeText.gameObject.activeSelf || poolText.gameObject.activeSelf || packText.gameObject.activeSelf)
		{
			extraTextRoot.gameObject.SetActive(value: true);
			Canvas.ForceUpdateCanvases();
			num = extraTextRoot.sizeDelta.y;
		}
		else
		{
			extraTextRoot.gameObject.SetActive(value: false);
		}
		if (!topLeftAlign && withExtraHeight)
		{
			root.localPosition = new Vector3(0f, num / 2f, 0f);
		}
		else
		{
			root.localPosition = Vector3.zero;
		}
		RectTransform.sizeDelta = root.sizeDelta + new Vector2(0f, num);
	}

	public void SetStatusEffect(StatusEffect effect)
	{
		string text = effect.Name;
		if (effect.ShowPlusByLimit && effect.Limit == 1)
		{
			text += "+";
		}
		SetContent(text, Rarity.Common, new List<Keyword>(), effect.EnumerateDisplayWords(GameMaster.ShowVerboseKeywords), null, effect.Description);
		TextMeshProUGUI textMeshProUGUI = rarityText;
		textMeshProUGUI.text = effect.Type switch
		{
			StatusEffectType.Positive => "StatusEffectType.Positive".Localize(), 
			StatusEffectType.Negative => "StatusEffectType.Negative".Localize(), 
			StatusEffectType.Special => "StatusEffectType.Special".Localize(), 
			_ => throw new ArgumentOutOfRangeException("Type", effect.Type, null), 
		};
		textMeshProUGUI = rarityText;
		textMeshProUGUI.color = effect.Type switch
		{
			StatusEffectType.Positive => new Color32(124, 241, 88, byte.MaxValue), 
			StatusEffectType.Negative => new Color32(231, 58, 75, byte.MaxValue), 
			StatusEffectType.Special => new Color32(116, 193, byte.MaxValue, byte.MaxValue), 
			_ => throw new ArgumentOutOfRangeException("Type", effect.Type, null), 
		};
		root.localPosition = Vector3.zero;
		RectTransform.sizeDelta = root.sizeDelta;
	}

	public void SetExhibit(Exhibit exhibit)
	{
		bool flag = SetContent(exhibit.Name, exhibit.Config.Rarity, Enumerable.Empty<Keyword>(), exhibit.EnumerateDisplayWords(GameMaster.ShowVerboseKeywords), exhibit.FlavorText, exhibit.Description);
		rarityText.gameObject.SetActive(!L10nManager.Info.HideExhibitRarity | flag);
		root.localPosition = Vector3.zero;
		RectTransform.sizeDelta = root.sizeDelta;
	}

	public void SetUltimateSkill(UltimateSkill skill)
	{
		string description = skill.Description;
		description += "<color=#C0C0D0A0>\n\n";
		description += string.Format("Ultimate.ConsumePower".Localize(), skill.PowerCost);
		description += "\n";
		description += string.Format("Ultimate.MaxPower".Localize(), skill.MaxPowerLevel);
		description += "\n";
		description += ("Ultimate." + skill.UsRepeatableType).Localize();
		description += "</color>";
		SetContent("Tooltip.UsTitle".LocalizeFormat(skill.Title, skill.Content), Rarity.Shining, Enumerable.Empty<Keyword>(), skill.EnumerateDisplayWords(GameMaster.ShowVerboseKeywords), null, description);
		rarityText.gameObject.SetActive(value: false);
		root.localPosition = Vector3.zero;
		RectTransform.sizeDelta = root.sizeDelta;
	}

	public void SetDoll(Doll doll)
	{
		SetContent(doll.Name, Rarity.Common, Enumerable.Empty<Keyword>(), doll.EnumerateDisplayWords(GameMaster.ShowVerboseKeywords), null, doll.Description);
		rarityText.gameObject.SetActive(value: false);
		root.localPosition = Vector3.zero;
		RectTransform.sizeDelta = root.sizeDelta;
	}

	public void SetAchievement(string title, string des)
	{
		SetContent(title, Rarity.Common, Enumerable.Empty<Keyword>(), ArraySegment<IDisplayWord>.Empty, null, des);
		rarityText.gameObject.SetActive(value: false);
		root.localPosition = Vector3.zero;
		RectTransform.sizeDelta = root.sizeDelta;
	}
}
