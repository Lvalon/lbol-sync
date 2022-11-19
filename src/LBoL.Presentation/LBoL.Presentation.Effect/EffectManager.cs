using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using LBoL.ConfigData;
using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class EffectManager : Singleton<EffectManager>
{
	private bool _initialized;

	private EffectBulletView _effectBulletViewTemplate;

	private EffectUIBulletView _effectUIBulletViewTemplate;

	private readonly List<EffectBullet> _activeEffectBullets = new List<EffectBullet>();

	private readonly List<EffectBullet> _dyingEbs = new List<EffectBullet>();

	private readonly Dictionary<string, EffectWidget> _effectDictionary = new Dictionary<string, EffectWidget>();

	public static bool IsLowPerformance { get; }

	private static EffectManager GetInstance()
	{
		EffectManager instance = Singleton<EffectManager>.Instance;
		if (instance._initialized)
		{
			return instance;
		}
		throw new InvalidOperationException("EffectManager is not initialized, call 'InitializeAsync()' is required");
	}

	public static UniTask InitializeAsync()
	{
		return Singleton<EffectManager>.Instance.InternalInitializeAsync();
	}

	private async UniTask InternalInitializeAsync()
	{
		if (_initialized)
		{
			return;
		}
		_effectBulletViewTemplate = (EffectBulletView)(await Resources.LoadAsync<EffectBulletView>("Template/EffectBulletTemplate"));
		if (!_effectBulletViewTemplate)
		{
			throw new NullReferenceException("EffectBullet Template Lost!");
		}
		_effectUIBulletViewTemplate = (EffectUIBulletView)(await Resources.LoadAsync<EffectUIBulletView>("Template/EffectUIBulletTemplate"));
		if (!_effectUIBulletViewTemplate)
		{
			throw new NullReferenceException("EffectBullet Template Lost!");
		}
		foreach (EffectConfig item in EffectConfig.AllConfig())
		{
			string path = item.Path;
			if (!_effectDictionary.ContainsKey(path))
			{
				try
				{
					_effectDictionary.Add(path, ResourcesHelper.LoadEffect(path));
				}
				catch (Exception ex)
				{
					Debug.LogError("Cannot load effect " + path + ": " + ex.Message);
				}
			}
		}
		_initialized = true;
	}

	public static EffectWidget CreateEffect(string effectName, Transform trans, float delay = 0f, float? life = null, bool local = false, bool startActive = true)
	{
		return GetInstance().InternalCreateEffect(effectName, trans, delay, life, local, startActive);
	}

	private EffectWidget InternalCreateEffect(string effectName, Transform trans, float delay, float? life, bool local, bool startActive)
	{
		if (string.IsNullOrEmpty(effectName) || effectName == "Empty")
		{
			return null;
		}
		EffectConfig effectConfig = EffectConfig.FromName(effectName);
		if (effectConfig == null)
		{
			Debug.LogError("Effect '" + effectName + "' not found");
			return null;
		}
		string path = effectConfig.Path;
		if (!_effectDictionary.TryGetValue(path, out var value))
		{
			Debug.LogError("Effect at '" + path + "' is not loaded");
			return null;
		}
		EffectWidget effectWidget = (local ? UnityEngine.Object.Instantiate(value, trans) : UnityEngine.Object.Instantiate(value, trans.position, trans.rotation, Singleton<EffectManager>.Instance.transform));
		GameObject gameObject = effectWidget.gameObject;
		float num = 0f;
		if (startActive)
		{
			if (delay > 0f)
			{
				gameObject.SetActive(value: false);
				num = delay;
				StartCoroutine(ActiveDelay(gameObject, num));
			}
			else
			{
				gameObject.SetActive(value: true);
			}
		}
		float num2 = life ?? effectConfig.Life;
		if (num2 > 0f)
		{
			num2 += num;
			UnityEngine.Object.Destroy(effectWidget.gameObject, num2);
		}
		return effectWidget;
	}

	public static EffectWidget CreateEffect(string effectName, Transform trans, bool local)
	{
		return CreateEffect(effectName, trans, 0f, null, local);
	}

	private static IEnumerator ActiveDelay(GameObject clone, float delay)
	{
		yield return new WaitForSeconds(delay);
		clone.SetActive(value: true);
	}

	public static void ModifyEffect(EffectWidget effect, float scale = 1f, int color = 0)
	{
		if ((object)effect == null || !effect)
		{
			return;
		}
		effect.transform.localScale *= scale;
		if (color != 0)
		{
			bool isDecolor = false;
			float hue = 0f;
			switch (color)
			{
			case 1:
				hue = 0f;
				break;
			case 2:
				hue = 1f / 12f;
				break;
			case 3:
				hue = 1f / 6f;
				break;
			case 4:
				hue = 0.25f;
				break;
			case 5:
				hue = 1f / 3f;
				break;
			case 6:
				hue = 5f / 12f;
				break;
			case 7:
				hue = 0.5f;
				break;
			case 8:
				hue = 7f / 12f;
				break;
			case 9:
				hue = 2f / 3f;
				break;
			case 10:
				hue = 0.75f;
				break;
			case 11:
				hue = 5f / 6f;
				break;
			case 12:
				hue = 11f / 12f;
				break;
			case 13:
				isDecolor = true;
				break;
			case 14:
				hue = (float)UnityEngine.Random.Range(0, 360) / 360f;
				break;
			case 15:
				hue = (float)UnityEngine.Random.Range(0, 12) / 12f;
				break;
			}
			effect.Modify(hue, isDecolor);
		}
	}

	public static void LookForwardWorldPosition(EffectWidget effect, Transform target)
	{
		Transform transform = effect.transform;
		transform.LookAt(target);
		transform.Rotate(0f, 90f, 0f);
	}

	public static EffectBulletView CreateEffectBullet(EffectBullet eb, Vector3 position = default(Vector3), [CanBeNull] Transform parent = null)
	{
		EffectBulletView effectBulletView = ((!(parent != null) || !parent.TryGetComponent<RectTransform>(out var _)) ? UnityEngine.Object.Instantiate(Singleton<EffectManager>.Instance._effectBulletViewTemplate, Singleton<EffectManager>.Instance.transform) : UnityEngine.Object.Instantiate(Singleton<EffectManager>.Instance._effectUIBulletViewTemplate, parent));
		effectBulletView.SetEffectBullet(eb);
		eb.Position = position;
		if (parent != null)
		{
			effectBulletView.transform.SetParent(parent);
		}
		Singleton<EffectManager>.Instance._activeEffectBullets.Add(eb);
		return effectBulletView;
	}

	public void Tick()
	{
		if (_dyingEbs.Count > 0)
		{
			foreach (EffectBullet dyingEb in _dyingEbs)
			{
				_activeEffectBullets.Remove(dyingEb);
			}
			_dyingEbs.Clear();
		}
		foreach (EffectBullet activeEffectBullet in _activeEffectBullets)
		{
			activeEffectBullet.Tick();
		}
	}

	public void Remove(EffectBullet eb)
	{
		_dyingEbs.Add(eb);
	}
}
