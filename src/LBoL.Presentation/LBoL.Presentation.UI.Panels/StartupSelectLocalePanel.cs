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
			"言語を選択してください:"
		},
		{
			Locale.Ru,
			"Пожалуйста, выберите язык игры:"
		},
		{
			Locale.Es,
			"Seleccione el idioma del juego:"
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
			"Lütfen oyun dilini seçiniz:"
		},
		{
			Locale.Ko,
			"게임 언어를 선택해 주세요."
		},
		{
			Locale.Vi,
			"Hãy chọn ngôn ngữ của trò chơi:"
		},
		{
			Locale.It,
			"Please select game language:"
		},
		{
			Locale.De,
			"Please select game language:"
		},
		{
			Locale.Uk,
			"Please select game language:"
		},
		{
			Locale.Hu,
			"Please select game language:"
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
			"はい"
		},
		{
			Locale.Ru,
			"Принять"
		},
		{
			Locale.Es,
			"Confirmar"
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
			"Onayla"
		},
		{
			Locale.Ko,
			"확인"
		},
		{
			Locale.Vi,
			"Xác nhận"
		},
		{
			Locale.It,
			"Confirm"
		},
		{
			Locale.De,
			"Confirm"
		},
		{
			Locale.Uk,
			"Confirm"
		},
		{
			Locale.Hu,
			"Confirm"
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
		dropDown.AddOptions(LocaleSettingItem.AllNoLocale.Select((LocaleSettingItem l) => l.Name).ToList());
	}

	private void Start()
	{
		dropDown.onValueChanged.AddListener((int value) =>
		{
			_locale = LocaleSettingItem.AllNoLocale[value].Locale;
			title.text = TitleTable[_locale];
			continueText.text = ConfirmTable[_locale];
		});
		continueButton.onClick.AddListener(Hide);
	}

	protected override void OnShowing(Locale payload)
	{
		int num = LocaleSettingItem.AllNoLocale.FindIndexOf((LocaleSettingItem i) => i.Locale == payload);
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
