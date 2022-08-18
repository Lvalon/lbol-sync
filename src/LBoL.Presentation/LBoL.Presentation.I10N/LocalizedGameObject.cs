using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.I10N;

public class LocalizedGameObject : MonoBehaviour
{
	[SerializeField]
	private AssociationList<Locale, GameObject> gameObjectTable;

	private void OnEnable()
	{
		OnLocaleChanged();
		L10nManager.LocaleChanged += OnLocaleChanged;
	}

	private void OnDisable()
	{
		L10nManager.LocaleChanged -= OnLocaleChanged;
	}

	private void OnLocaleChanged()
	{
		foreach (KeyValuePair<Locale, GameObject> item in gameObjectTable)
		{
			item.Deconstruct(out var _, out var value);
			value.SetActive(value: false);
		}
		if (gameObjectTable.TryGetValue(Localization.CurrentLocale, out var value2) && (bool)value2)
		{
			value2.SetActive(value: true);
		}
	}

	public GameObject GetCurrentGameObject()
	{
		if (!gameObjectTable.TryGetValue(Localization.CurrentLocale, out var value))
		{
			return null;
		}
		return value;
	}

	public TComponent GetCurrentComponent<TComponent>() where TComponent : Component
	{
		if (!gameObjectTable.TryGetValue(Localization.CurrentLocale, out var value))
		{
			return null;
		}
		return value.GetComponent<TComponent>();
	}
}
