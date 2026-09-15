using System;
using System.Collections.Generic;
using DG.Tweening;
using LBoL.Presentation.UI;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace LBoL.Presentation;

public sealed class HighlightManager : MonoBehaviour
{
	[Serializable]
	public class OutlineSet
	{
		public string identifier;

		public string layerName;

		public Vector3 outlineParameter = new Vector3(2f, 2f, 0f);

		[ColorUsage(true, true)]
		public Color color = new Color(1f, 1f, 1f, 1f);
	}

	private sealed class OutlineLayer : IDisposable
	{
		private readonly string _name;

		private readonly Camera _camera;

		private RenderTexture _renderTexture;

		private readonly RawImage _rawImage;

		private bool _isDisposed;

		public int LayerIndex { get; }

		private void EnsureNotDisposed()
		{
			if (_isDisposed)
			{
				throw new ObjectDisposedException(_name, "OutlineLayer is already disposed");
			}
		}

		public OutlineLayer(string id, int layerIndex, Shader shader)
		{
			_name = "OutlineLayer " + id;
			LayerIndex = layerIndex;
			RenderTextureDescriptor desc = new RenderTextureDescriptor(Screen.width / 2, Screen.height / 2, RenderTextureFormat.ARGB32)
			{
				depthStencilFormat = SystemInfo.GetGraphicsFormat(DefaultFormat.DepthStencil),
				msaaSamples = 1,
				useMipMap = false,
				autoGenerateMips = false
			};
			_renderTexture = new RenderTexture(desc)
			{
				filterMode = FilterMode.Bilinear
			};
			_camera = CameraController.DuplicateSceneCamera("Highlight Camera: " + _name);
			_camera.GetUniversalAdditionalCameraData().renderShadows = false;
			_camera.useOcclusionCulling = false;
			_camera.cullingMask = 1 << layerIndex;
			_camera.targetTexture = _renderTexture;
			_rawImage = UiManager.CreateHighlightRawImage("Highlight RawImage: " + _name);
			Material material = CoreUtils.CreateEngineMaterial(shader);
			material.SetTexture(MainTex, _renderTexture);
			_rawImage.material = material;
		}

		public void ResetRenderTexture()
		{
			EnsureNotDisposed();
			if ((bool)_renderTexture)
			{
				UnityEngine.Object.Destroy(_renderTexture);
			}
			RenderTextureDescriptor renderTextureDescriptor = new RenderTextureDescriptor(Screen.width / 2, Screen.height / 2, RenderTextureFormat.ARGB32);
			renderTextureDescriptor.depthStencilFormat = SystemInfo.GetGraphicsFormat(DefaultFormat.DepthStencil);
			renderTextureDescriptor.msaaSamples = 1;
			renderTextureDescriptor.useMipMap = false;
			renderTextureDescriptor.autoGenerateMips = false;
			RenderTextureDescriptor desc = renderTextureDescriptor;
			_renderTexture = new RenderTexture(desc)
			{
				filterMode = FilterMode.Bilinear
			};
			_camera.targetTexture = _renderTexture;
			_rawImage.material.SetTexture(MainTex, _renderTexture);
		}

		public void SetColor(Color color)
		{
			EnsureNotDisposed();
			_rawImage.material.SetColor(OutlineColor, color);
		}

		public void SetOutlineWidth(Vector3 width)
		{
			EnsureNotDisposed();
			_rawImage.material.SetVector(OutlineParameter, width);
		}

		public void SetActive(bool active)
		{
			EnsureNotDisposed();
			_camera.gameObject.SetActive(active);
			_rawImage.gameObject.SetActive(active);
			if (active)
			{
				PlayFadeInMotion();
			}
		}

		private void PlayFadeInMotion()
		{
			EnsureNotDisposed();
			DOTween.Sequence("FadeIn").Append(_rawImage.material.DOFloat(1f, MotionValue, 0.66f).From(0f).SetEase(Ease.OutCubic)).SetUpdate(isIndependentUpdate: true)
				.SetAutoKill(autoKillOnCompletion: true)
				.SetLink(_rawImage.gameObject);
		}

		public void Dispose()
		{
			if (!_isDisposed)
			{
				_isDisposed = true;
				if ((bool)_camera)
				{
					UnityEngine.Object.Destroy(_camera.gameObject);
				}
				if ((bool)_renderTexture)
				{
					UnityEngine.Object.Destroy(_renderTexture);
				}
				if ((bool)_rawImage)
				{
					UnityEngine.Object.Destroy(_rawImage.gameObject);
				}
			}
		}
	}

	[SerializeField]
	private Shader outlineShader;

	[SerializeField]
	private OutlineSet[] outlineSets;

	private static HighlightManager _instance;

	private readonly List<OutlineLayer> _outlineLayers = new List<OutlineLayer>();

	private readonly Dictionary<GameObject, LayerMask> _originLayerMaskTable = new Dictionary<GameObject, LayerMask>();

	private Vector2Int _currentScreenSize;

	private static readonly int OutlineParameter = Shader.PropertyToID("_OutlineParameter");

	private static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");

	private static readonly int MainTex = Shader.PropertyToID("_MainTex");

	private static readonly int MotionValue = Shader.PropertyToID("_Motion");

	public void Awake()
	{
		if (_instance != null)
		{
			Debug.LogError("Multiple HighlightManager exists");
			UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			_instance = this;
		}
	}

	private void OnValidate()
	{
		OutlineSet[] array = outlineSets;
		foreach (OutlineSet outlineSet in array)
		{
			if (LayerMask.NameToLayer(outlineSet.layerName) < 0)
			{
				Debug.LogError("[HighlightManager] Invalid layer name " + outlineSet.layerName);
			}
		}
	}

	private void Start()
	{
		foreach (OutlineLayer outlineLayer2 in _outlineLayers)
		{
			outlineLayer2.Dispose();
		}
		_outlineLayers.Clear();
		_currentScreenSize = new Vector2Int(Screen.width, Screen.height);
		OutlineSet[] array = outlineSets;
		foreach (OutlineSet outlineSet in array)
		{
			int num = LayerMask.NameToLayer(outlineSet.layerName);
			if (num < 0)
			{
				Debug.LogError("[HighlightManager] Invalid layer name " + outlineSet.layerName);
				continue;
			}
			OutlineLayer outlineLayer = new OutlineLayer(outlineSet.identifier, num, outlineShader);
			outlineLayer.SetColor(outlineSet.color);
			outlineLayer.SetOutlineWidth(outlineSet.outlineParameter);
			outlineLayer.SetActive(active: false);
			_outlineLayers.Add(outlineLayer);
		}
	}

	private void Update()
	{
		Vector2Int vector2Int = new Vector2Int(Screen.width, Screen.height);
		if (_currentScreenSize != vector2Int)
		{
			_currentScreenSize = vector2Int;
			ResetRenderTextures();
		}
	}

	public void ResetRenderTextures()
	{
		foreach (OutlineLayer outlineLayer in _outlineLayers)
		{
			outlineLayer.ResetRenderTexture();
		}
	}

	public static void SetOutlineEnabled(GameObject go, int outlineType, bool enabled)
	{
		OutlineLayer outlineLayer = _instance._outlineLayers[outlineType];
		outlineLayer.SetActive(enabled);
		LayerMask value;
		if (enabled)
		{
			if (_instance._originLayerMaskTable.TryAdd(go, go.layer))
			{
				Transform[] componentsInChildren = go.transform.GetComponentsInChildren<Transform>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = outlineLayer.LayerIndex;
				}
			}
		}
		else if (_instance._originLayerMaskTable.Remove(go, out value))
		{
			Transform[] componentsInChildren = go.transform.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = value;
			}
		}
	}
}
