using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using LBoL.Base.Extensions;
using LBoL.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class StartupSelectLocalePanel : UiPanel<Locale>
{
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
			Locale.Ja,
			"Please select game language:"
		},
		{
			Locale.Ru,
			"Пожалуйста, выберите язык игры:"
		},
		{
			Locale.Es,
			"Please select game language:"
		},
		{
			Locale.Pl,
			"Proszę wybrać język gry:"
		},
		{
			Locale.Pt,
			"Selecione o idioma do jogo:"
		},
		{
			Locale.Fr,
			"Veuillez sélectionner la langue du jeu:"
		},
		{
			Locale.Tr,
			"Please select game language:"
		},
		{
			Locale.Ko,
			"게임 언어를 선택해 주세요."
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
			Locale.Ja,
			"Confirm"
		},
		{
			Locale.Ru,
			"Принять"
		},
		{
			Locale.Es,
			"Confirm"
		},
		{
			Locale.Pl,
			"Akceptuj"
		},
		{
			Locale.Pt,
			"Confirmar"
		},
		{
			Locale.Fr,
			"Confirmer"
		},
		{
			Locale.Tr,
			"Confirm"
		},
		{
			Locale.Ko,
			"확인"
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
		dropDown.AddOptions(LocaleSettingItem.All.Select((LocaleSettingItem l) => l.Name).ToList());
	}

	private void Start()
	{
		dropDown.onValueChanged.AddListener((int value) =>
		{
			_locale = LocaleSettingItem.All[value].Locale;
			title.text = TitleTable[_locale];
			continueText.text = ConfirmTable[_locale];
		});
		continueButton.onClick.AddListener(Hide);
	}

	protected override void OnShowing(Locale payload)
	{
		int num = LocaleSettingItem.All.FindIndexOf((LocaleSettingItem i) => i.Locale == payload);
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
