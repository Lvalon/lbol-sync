using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using LBoL.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class StartupSelectLocalePanel : UiPanel<Locale>
{
	private class LocaleItem
	{
		public string Name { get; set; }

		public Locale Locale { get; set; }
	}

	private static readonly Dictionary<Locale, string> TitleTable = new Dictionary<Locale, string>
	{
		{
			Locale.En,
			"Please select game language:"
		},
		{
			Locale.ZhHans,
			"请选择游戏语言："
		},
		{
			Locale.Ru,
			"Пожалуйста, выберите язык игры:"
		}
	};

	private static readonly Dictionary<Locale, string> ConfirmTable = new Dictionary<Locale, string>
	{
		{
			Locale.En,
			"Confirm"
		},
		{
			Locale.ZhHans,
			"确认"
		},
		{
			Locale.Ru,
			"Принять"
		}
	};

	private readonly List<LocaleItem> _locales = new List<LocaleItem>
	{
		new LocaleItem
		{
			Name = "English",
			Locale = Locale.En
		},
		new LocaleItem
		{
			Name = "简体中文",
			Locale = Locale.ZhHans
		},
		new LocaleItem
		{
			Name = "Русский",
			Locale = Locale.Ru
		}
	};

	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TMP_Dropdown dropDown;

	[SerializeField]
	private Button continueButton;

	[SerializeField]
	private TextMeshProUGUI continueText;

	private Locale _locale;

	private void Awake()
	{
		dropDown.AddOptions(_locales.Select((LocaleItem l) => l.Name).ToList());
	}

	private void Start()
	{
		dropDown.onValueChanged.AddListener((int value) =>
		{
			_locale = _locales[value].Locale;
			title.text = TitleTable[_locale];
			continueText.text = ConfirmTable[_locale];
		});
		continueButton.onClick.AddListener(Hide);
	}

	protected override void OnShowing(Locale payload)
	{
		int num = _locales.FindIndex((LocaleItem i) => i.Locale == payload);
		if (num >= 0)
		{
			_locale = payload;
			dropDown.SetValueWithoutNotify(num);
			title.text = TitleTable[payload];
			continueText.text = ConfirmTable[payload];
		}
		else
		{
			_locale = Locale.En;
			title.text = TitleTable[_locale];
			continueText.text = ConfirmTable[_locale];
		}
	}

	public async UniTask<Locale> ShowAsync(Locale locale)
	{
		Show(locale);
		await UniTask.WaitWhile(() => IsVisible);
		return _locale;
	}
}
