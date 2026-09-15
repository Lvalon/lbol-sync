using System;
using System.Collections.Generic;

namespace LBoL.Core;

public static class LocaleExtensions
{
	private static readonly Dictionary<Locale, Dictionary<Locale, string>> LocaleNamesTable = new Dictionary<Locale, Dictionary<Locale, string>>
	{
		{
			Locale.En,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"English"
				},
				{
					Locale.ZhHans,
					"Simplified Chinese"
				},
				{
					Locale.ZhHant,
					"Traditional Chinese"
				},
				{
					Locale.Ja,
					"Japanese"
				},
				{
					Locale.Ru,
					"Russian"
				},
				{
					Locale.Es,
					"Spanish"
				},
				{
					Locale.Pl,
					"Polish"
				},
				{
					Locale.Pt,
					"Portuguese"
				},
				{
					Locale.Fr,
					"French"
				},
				{
					Locale.Tr,
					"Turkish"
				},
				{
					Locale.Ko,
					"Korean"
				},
				{
					Locale.Vi,
					"Vietnamese"
				},
				{
					Locale.It,
					"Italian"
				},
				{
					Locale.De,
					"German"
				},
				{
					Locale.Uk,
					"Ukrainian"
				},
				{
					Locale.Hu,
					"Hungarian"
				},
				{
					Locale.Celtic,
					"Celtic"
				}
			}
		},
		{
			Locale.ZhHans,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"英语"
				},
				{
					Locale.ZhHans,
					"简体中文"
				},
				{
					Locale.ZhHant,
					"繁体中文"
				},
				{
					Locale.Ja,
					"日语"
				},
				{
					Locale.Ru,
					"俄语"
				},
				{
					Locale.Es,
					"西班牙语"
				},
				{
					Locale.Pl,
					"波兰语"
				},
				{
					Locale.Pt,
					"葡萄牙语"
				},
				{
					Locale.Fr,
					"法语"
				},
				{
					Locale.Tr,
					"土耳其语"
				},
				{
					Locale.Ko,
					"韩语"
				},
				{
					Locale.Vi,
					"越南语"
				},
				{
					Locale.It,
					"意大利语"
				},
				{
					Locale.De,
					"德语"
				},
				{
					Locale.Uk,
					"乌克兰语"
				},
				{
					Locale.Hu,
					"匈牙利语"
				}
			}
		},
		{
			Locale.ZhHant,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"英文"
				},
				{
					Locale.ZhHans,
					"簡體中文"
				},
				{
					Locale.ZhHant,
					"繁體中文"
				},
				{
					Locale.Ja,
					"日文"
				},
				{
					Locale.Ru,
					"俄文"
				},
				{
					Locale.Es,
					"西班牙文"
				},
				{
					Locale.Pl,
					"波蘭文"
				},
				{
					Locale.Pt,
					"葡萄牙文"
				},
				{
					Locale.Fr,
					"法文"
				},
				{
					Locale.Tr,
					"土耳其文"
				},
				{
					Locale.Ko,
					"韓文"
				},
				{
					Locale.Vi,
					"越南文"
				},
				{
					Locale.It,
					"意大利文"
				},
				{
					Locale.De,
					"德文"
				},
				{
					Locale.Uk,
					"烏克蘭文"
				},
				{
					Locale.Hu,
					"匈牙利文"
				}
			}
		},
		{
			Locale.Ja,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"英語"
				},
				{
					Locale.ZhHans,
					"簡体字中国語"
				},
				{
					Locale.ZhHant,
					"繁体字中国語"
				},
				{
					Locale.Ja,
					"日本語"
				},
				{
					Locale.Ru,
					"ロシア語"
				},
				{
					Locale.Es,
					"スペイン語"
				},
				{
					Locale.Pl,
					"ポーランド語"
				},
				{
					Locale.Pt,
					"ポルトガル語"
				},
				{
					Locale.Fr,
					"フランス語"
				},
				{
					Locale.Tr,
					"トルコ語"
				},
				{
					Locale.Ko,
					"韓国語"
				},
				{
					Locale.Vi,
					"ベトナム語"
				},
				{
					Locale.It,
					"イタリア語"
				},
				{
					Locale.De,
					"ドイツ語"
				},
				{
					Locale.Uk,
					"ウクライナ語"
				},
				{
					Locale.Hu,
					"ハンガリー語"
				}
			}
		},
		{
			Locale.Ru,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Английский"
				},
				{
					Locale.ZhHans,
					"Упрощённый китайский"
				},
				{
					Locale.ZhHant,
					"Традиционный китайский"
				},
				{
					Locale.Ja,
					"Японский"
				},
				{
					Locale.Ru,
					"Русский"
				},
				{
					Locale.Es,
					"Испанский"
				},
				{
					Locale.Pl,
					"Польский"
				},
				{
					Locale.Pt,
					"Португальский"
				},
				{
					Locale.Fr,
					"Французский"
				},
				{
					Locale.Tr,
					"Турецкий"
				},
				{
					Locale.Ko,
					"Корейский"
				},
				{
					Locale.Vi,
					"Вьетнамский"
				},
				{
					Locale.It,
					"Итальянский"
				},
				{
					Locale.De,
					"Немецкий"
				},
				{
					Locale.Uk,
					"Украинский"
				},
				{
					Locale.Hu,
					"Венгерский"
				}
			}
		},
		{
			Locale.Es,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Inglés"
				},
				{
					Locale.ZhHans,
					"Chino simplificado"
				},
				{
					Locale.ZhHant,
					"Chino tradicional"
				},
				{
					Locale.Ja,
					"Japonés"
				},
				{
					Locale.Ru,
					"Ruso"
				},
				{
					Locale.Es,
					"Español"
				},
				{
					Locale.Pl,
					"Polaco"
				},
				{
					Locale.Pt,
					"Portugués"
				},
				{
					Locale.Fr,
					"Francés"
				},
				{
					Locale.Tr,
					"Turco"
				},
				{
					Locale.Ko,
					"Coreano"
				},
				{
					Locale.Vi,
					"Vietnamita"
				},
				{
					Locale.It,
					"Italiano"
				},
				{
					Locale.De,
					"Alemán"
				},
				{
					Locale.Uk,
					"Ucraniano"
				},
				{
					Locale.Hu,
					"Húngaro"
				}
			}
		},
		{
			Locale.Pl,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Angielski"
				},
				{
					Locale.ZhHans,
					"Chiński uproszczony"
				},
				{
					Locale.ZhHant,
					"Chiński tradycyjny"
				},
				{
					Locale.Ja,
					"Japoński"
				},
				{
					Locale.Ru,
					"Rosyjski"
				},
				{
					Locale.Es,
					"Hiszpański"
				},
				{
					Locale.Pl,
					"Polski"
				},
				{
					Locale.Pt,
					"Portugalski"
				},
				{
					Locale.Fr,
					"Francuski"
				},
				{
					Locale.Tr,
					"Turecki"
				},
				{
					Locale.Ko,
					"Koreański"
				},
				{
					Locale.Vi,
					"Wietnamski"
				},
				{
					Locale.It,
					"Włoski"
				},
				{
					Locale.De,
					"Niemiecki"
				},
				{
					Locale.Uk,
					"Ukraiński"
				},
				{
					Locale.Hu,
					"Węgierski"
				}
			}
		},
		{
			Locale.Pt,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Inglês"
				},
				{
					Locale.ZhHans,
					"Chinês simplificado"
				},
				{
					Locale.ZhHant,
					"Chinês tradicional"
				},
				{
					Locale.Ja,
					"Japonês"
				},
				{
					Locale.Ru,
					"Russo"
				},
				{
					Locale.Es,
					"Espanhol"
				},
				{
					Locale.Pl,
					"Polonês"
				},
				{
					Locale.Pt,
					"Português"
				},
				{
					Locale.Fr,
					"Francês"
				},
				{
					Locale.Tr,
					"Turco"
				},
				{
					Locale.Ko,
					"Coreano"
				},
				{
					Locale.Vi,
					"Vietnamita"
				},
				{
					Locale.It,
					"Italiano"
				},
				{
					Locale.De,
					"Alemão"
				},
				{
					Locale.Uk,
					"Ucraniano"
				},
				{
					Locale.Hu,
					"Húngaro"
				}
			}
		},
		{
			Locale.Fr,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Anglais"
				},
				{
					Locale.ZhHans,
					"Chinois simplifié"
				},
				{
					Locale.ZhHant,
					"Chinois traditionnel"
				},
				{
					Locale.Ja,
					"Japonais"
				},
				{
					Locale.Ru,
					"Russe"
				},
				{
					Locale.Es,
					"Espagnol"
				},
				{
					Locale.Pl,
					"Polonais"
				},
				{
					Locale.Pt,
					"Portugais"
				},
				{
					Locale.Fr,
					"Français"
				},
				{
					Locale.Tr,
					"Turc"
				},
				{
					Locale.Ko,
					"Coréen"
				},
				{
					Locale.Vi,
					"Vietnamien"
				},
				{
					Locale.It,
					"Italien"
				},
				{
					Locale.De,
					"Allemand"
				},
				{
					Locale.Uk,
					"Ukrainien"
				},
				{
					Locale.Hu,
					"Hongrois"
				}
			}
		},
		{
			Locale.Tr,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"İngilizce"
				},
				{
					Locale.ZhHans,
					"Basitleştirilmiş Çince"
				},
				{
					Locale.ZhHant,
					"Geleneksel Çince"
				},
				{
					Locale.Ja,
					"Japonca"
				},
				{
					Locale.Ru,
					"Rusça"
				},
				{
					Locale.Es,
					"İspanyolca"
				},
				{
					Locale.Pl,
					"Lehçe"
				},
				{
					Locale.Pt,
					"Portekizce"
				},
				{
					Locale.Fr,
					"Fransızca"
				},
				{
					Locale.Tr,
					"Türkçe"
				},
				{
					Locale.Ko,
					"Korece"
				},
				{
					Locale.Vi,
					"Vietnamca"
				},
				{
					Locale.It,
					"İtalyanca"
				},
				{
					Locale.De,
					"Almanca"
				},
				{
					Locale.Uk,
					"Ukraynaca"
				},
				{
					Locale.Hu,
					"Macarca"
				}
			}
		},
		{
			Locale.Ko,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"영어"
				},
				{
					Locale.ZhHans,
					"간체 중국어"
				},
				{
					Locale.ZhHant,
					"번체 중국어"
				},
				{
					Locale.Ja,
					"일본어"
				},
				{
					Locale.Ru,
					"러시아어"
				},
				{
					Locale.Es,
					"스페인어"
				},
				{
					Locale.Pl,
					"폴란드어"
				},
				{
					Locale.Pt,
					"포르투갈어"
				},
				{
					Locale.Fr,
					"프랑스어"
				},
				{
					Locale.Tr,
					"터키어"
				},
				{
					Locale.Ko,
					"한국어"
				},
				{
					Locale.Vi,
					"베트남어"
				},
				{
					Locale.It,
					"이탈리아어"
				},
				{
					Locale.De,
					"독일어"
				},
				{
					Locale.Uk,
					"우크라이나어"
				},
				{
					Locale.Hu,
					"헝가리어"
				}
			}
		},
		{
			Locale.Vi,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Tiếng Anh"
				},
				{
					Locale.ZhHans,
					"Tiếng Trung Giản thể"
				},
				{
					Locale.ZhHant,
					"Tiếng Trung Phồn thể"
				},
				{
					Locale.Ja,
					"Tiếng Nhật"
				},
				{
					Locale.Ru,
					"Tiếng Nga"
				},
				{
					Locale.Es,
					"Tiếng Tây Ban Nha"
				},
				{
					Locale.Pl,
					"Tiếng Ba Lan"
				},
				{
					Locale.Pt,
					"Tiếng Bồ Đào Nha"
				},
				{
					Locale.Fr,
					"Tiếng Pháp"
				},
				{
					Locale.Tr,
					"Tiếng Thổ Nhĩ Kỳ"
				},
				{
					Locale.Ko,
					"Tiếng Hàn"
				},
				{
					Locale.Vi,
					"Tiếng Việt"
				},
				{
					Locale.It,
					"Tiếng Ý"
				},
				{
					Locale.De,
					"Tiếng Đức"
				},
				{
					Locale.Uk,
					"Tiếng Ukraina"
				},
				{
					Locale.Hu,
					"Tiếng Hungary"
				}
			}
		},
		{
			Locale.It,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Inglese"
				},
				{
					Locale.ZhHans,
					"Cinese semplificato"
				},
				{
					Locale.ZhHant,
					"Cinese tradizionale"
				},
				{
					Locale.Ja,
					"Giapponese"
				},
				{
					Locale.Ru,
					"Russo"
				},
				{
					Locale.Es,
					"Spagnolo"
				},
				{
					Locale.Pl,
					"Polacco"
				},
				{
					Locale.Pt,
					"Portoghese"
				},
				{
					Locale.Fr,
					"Francese"
				},
				{
					Locale.Tr,
					"Turco"
				},
				{
					Locale.Ko,
					"Coreano"
				},
				{
					Locale.Vi,
					"Vietnamita"
				},
				{
					Locale.It,
					"Italiano"
				},
				{
					Locale.De,
					"Tedesco"
				},
				{
					Locale.Uk,
					"Ucraino"
				},
				{
					Locale.Hu,
					"Ungherese"
				}
			}
		},
		{
			Locale.De,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Englisch"
				},
				{
					Locale.ZhHans,
					"Vereinfachtes Chinesisch"
				},
				{
					Locale.ZhHant,
					"Traditionelles Chinesisch"
				},
				{
					Locale.Ja,
					"Japanisch"
				},
				{
					Locale.Ru,
					"Russisch"
				},
				{
					Locale.Es,
					"Spanisch"
				},
				{
					Locale.Pl,
					"Polnisch"
				},
				{
					Locale.Pt,
					"Portugiesisch"
				},
				{
					Locale.Fr,
					"Französisch"
				},
				{
					Locale.Tr,
					"Türkisch"
				},
				{
					Locale.Ko,
					"Koreanisch"
				},
				{
					Locale.Vi,
					"Vietnamesisch"
				},
				{
					Locale.It,
					"Italienisch"
				},
				{
					Locale.De,
					"Deutsch"
				},
				{
					Locale.Uk,
					"Ukrainisch"
				},
				{
					Locale.Hu,
					"Ungarisch"
				}
			}
		},
		{
			Locale.Uk,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Англійська"
				},
				{
					Locale.ZhHans,
					"Спрощена китайська"
				},
				{
					Locale.ZhHant,
					"Традиційна китайська"
				},
				{
					Locale.Ja,
					"Японська"
				},
				{
					Locale.Ru,
					"Російська"
				},
				{
					Locale.Es,
					"Іспанська"
				},
				{
					Locale.Pl,
					"Польська"
				},
				{
					Locale.Pt,
					"Португальська"
				},
				{
					Locale.Fr,
					"Французька"
				},
				{
					Locale.Tr,
					"Турецька"
				},
				{
					Locale.Ko,
					"Корейська"
				},
				{
					Locale.Vi,
					"В’єтнамська"
				},
				{
					Locale.It,
					"Італійська"
				},
				{
					Locale.De,
					"Німецька"
				},
				{
					Locale.Uk,
					"Українська"
				},
				{
					Locale.Hu,
					"Угорська"
				}
			}
		},
		{
			Locale.Hu,
			new Dictionary<Locale, string>
			{
				{
					Locale.En,
					"Angol"
				},
				{
					Locale.ZhHans,
					"Egyszerűsített kínai"
				},
				{
					Locale.ZhHant,
					"Hagyományos kínai"
				},
				{
					Locale.Ja,
					"Japán"
				},
				{
					Locale.Ru,
					"Orosz"
				},
				{
					Locale.Es,
					"Spanyol"
				},
				{
					Locale.Pl,
					"Lengyel"
				},
				{
					Locale.Pt,
					"Portugál"
				},
				{
					Locale.Fr,
					"Francia"
				},
				{
					Locale.Tr,
					"Török"
				},
				{
					Locale.Ko,
					"Koreai"
				},
				{
					Locale.Vi,
					"Vietnámi"
				},
				{
					Locale.It,
					"Olasz"
				},
				{
					Locale.De,
					"Német"
				},
				{
					Locale.Uk,
					"Ukrán"
				},
				{
					Locale.Hu,
					"Magyar"
				}
			}
		}
	};

	public static string ToTag(this Locale locale)
	{
		return locale switch
		{
			Locale.En => "en", 
			Locale.ZhHans => "zh-Hans", 
			Locale.ZhHant => "zh-Hant", 
			Locale.Ja => "ja", 
			Locale.Ru => "ru", 
			Locale.Es => "es", 
			Locale.Pl => "pl", 
			Locale.Pt => "pt", 
			Locale.Fr => "fr", 
			Locale.Tr => "tr", 
			Locale.Ko => "ko", 
			Locale.Vi => "vi", 
			Locale.It => "it", 
			Locale.De => "de", 
			Locale.Uk => "uk", 
			Locale.Hu => "hu", 
			Locale.Celtic => "celtic", 
			_ => throw new ArgumentOutOfRangeException("locale", locale, null), 
		};
	}

	public static string ToAlpha2Name(this Locale locale)
	{
		return locale switch
		{
			Locale.En => "en", 
			Locale.ZhHans => "zh", 
			Locale.ZhHant => "zh", 
			Locale.Ja => "ja", 
			Locale.Ru => "ru", 
			Locale.Es => "es", 
			Locale.Pl => "pl", 
			Locale.Pt => "pt", 
			Locale.Fr => "fr", 
			Locale.Tr => "tr", 
			Locale.Ko => "ko", 
			Locale.Vi => "vi", 
			Locale.It => "it", 
			Locale.De => "de", 
			Locale.Uk => "uk", 
			Locale.Hu => "hu", 
			Locale.Celtic => "en", 
			_ => throw new ArgumentOutOfRangeException("locale", locale, null), 
		};
	}

	public static Locale? TryParseLocaleTag(this string tag)
	{
		return tag switch
		{
			"en" => (Locale?)Locale.En, 
			"zh-Hans" => Locale.ZhHans, 
			"zh-Hant" => Locale.ZhHant, 
			"ja" => Locale.Ja, 
			"ru" => Locale.Ru, 
			"es" => Locale.Es, 
			"pl" => Locale.Pl, 
			"pt" => Locale.Pt, 
			"fr" => Locale.Fr, 
			"tr" => Locale.Tr, 
			"ko" => Locale.Ko, 
			"vi" => Locale.Vi, 
			"it" => Locale.It, 
			"de" => Locale.De, 
			"uk" => Locale.Uk, 
			"hu" => Locale.Hu, 
			"celtic" => Locale.Celtic, 
			_ => null, 
		};
	}

	public static string ToLocaleName(this Locale locale)
	{
		if (LocaleNamesTable.TryGetValue(Localization.CurrentLocale, out var value) && value.TryGetValue(locale, out var value2))
		{
			return value2;
		}
		return string.Empty;
	}
}
