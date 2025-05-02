using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI;

public class LocalizationManager : MonoBehaviour
{
	public List<LocaleFontReplaceEntry> localeFontReplaceTable;

	private static readonly int FaceColor = Shader.PropertyToID("_FaceColor");

	private static readonly int FaceDilate = Shader.PropertyToID("_FaceDilate");

	private static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");

	private static readonly int OutlineWidth = Shader.PropertyToID("_OutlineWidth");

	private static readonly int OutlineSoftness = Shader.PropertyToID("_OutlineSoftness");

	private static readonly int UnderlayColor = Shader.PropertyToID("_UnderlayColor");

	private static readonly int UnderlayOffsetX = Shader.PropertyToID("_UnderlayOffsetX");

	private static readonly int UnderlayOffsetY = Shader.PropertyToID("_UnderlayOffsetY");

	private static readonly int UnderlayDilate = Shader.PropertyToID("_UnderlayDilate");

	private static readonly int UnderlaySoftness = Shader.PropertyToID("_UnderlaySoftness");

	private static readonly int GlowColor = Shader.PropertyToID("_GlowColor");

	private static readonly int GlowOffset = Shader.PropertyToID("_GlowOffset");

	private static readonly int GlowInner = Shader.PropertyToID("_GlowInner");

	private static readonly int GlowOuter = Shader.PropertyToID("_GlowOuter");

	private static readonly int GlowPower = Shader.PropertyToID("_GlowPower");

	public static LocalizationManager Instance { get; private set; }

	private void Awake()
	{
		if ((bool)Instance)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			Instance = this;
		}
	}

	public Material CopyFontMatStyle(Material written, Material read)
	{
		written.SetColor(FaceColor, read.GetColor(FaceColor));
		written.SetFloat(FaceDilate, read.GetFloat(FaceDilate));
		written.SetColor(OutlineColor, read.GetColor(OutlineColor));
		written.SetFloat(OutlineWidth, read.GetFloat(OutlineWidth));
		written.SetFloat(OutlineSoftness, read.GetFloat(OutlineSoftness));
		if (read.IsKeywordEnabled("UNDERLAY_ON"))
		{
			written.EnableKeyword("UNDERLAY_ON");
			written.SetColor(UnderlayColor, read.GetColor(UnderlayColor));
			written.SetFloat(UnderlayOffsetX, read.GetFloat(UnderlayOffsetX));
			written.SetFloat(UnderlayOffsetY, read.GetFloat(UnderlayOffsetY));
			written.SetFloat(UnderlayDilate, read.GetFloat(UnderlayDilate));
			written.SetFloat(UnderlaySoftness, read.GetFloat(UnderlaySoftness));
		}
		if (read.IsKeywordEnabled("GLOW_ON"))
		{
			written.EnableKeyword("GLOW_ON");
			written.SetColor(GlowColor, read.GetColor(GlowColor));
			written.SetFloat(GlowOffset, read.GetFloat(GlowOffset));
			written.SetFloat(GlowInner, read.GetFloat(GlowInner));
			written.SetFloat(GlowOuter, read.GetFloat(GlowOuter));
			written.SetFloat(GlowPower, read.GetFloat(GlowPower));
		}
		return written;
	}

	public (TMP_FontAsset font, Material mat, float resize)? GetCurrentLocaleFontAndMaterial(TMP_FontAsset originFont, Material originMaterial)
	{
		Locale locale = Localization.CurrentLocale;
		LocaleFontReplaceEntry localeFontReplaceEntry = localeFontReplaceTable.FirstOrDefault((LocaleFontReplaceEntry e) => e.font == originFont && e.material.name == originMaterial.name.Replace(" (Instance)", ""));
		if (localeFontReplaceEntry == null)
		{
			return null;
		}
		LocaleFontReplacePair localeFontReplacePair = localeFontReplaceEntry.pairs.FirstOrDefault((LocaleFontReplacePair p) => p.locale == locale);
		if (localeFontReplacePair != null)
		{
			return (localeFontReplacePair.font, localeFontReplacePair.material, localeFontReplacePair.resize);
		}
		return (originFont, originMaterial, 1f);
	}

	public void FillEmptyMaterial()
	{
		if (ValidateFontTable())
		{
			foreach (LocaleFontReplaceEntry item in localeFontReplaceTable)
			{
				if (item.pairs != null && !(item.font == null) && !(item.material == null))
				{
					foreach (LocaleFontReplacePair pair in item.pairs)
					{
						if (pair.material == null || pair.material.ToString() == "null")
						{
							Material material = UnityEngine.Object.Instantiate(pair.font.material);
							CopyFontMatStyle(material, item.material);
							string fileName = pair.locale.ToTag() + " " + pair.font.name + " " + item.name;
							pair.material = GenerateMaterialFile(fileName, material);
						}
					}
				}
			}
			return;
		}
		Debug.LogWarning("localeFontReplaceTable存在非法数据，Fill Empty Material取消。");
	}

	public void ValidateAllLocalizedText()
	{
	}

	private Material GenerateMaterialFile(string fileName, Material mat)
	{
		_ = "Assets/TextMesh Pro/Resources/Fonts & Materials/Generated/" + fileName + ".mat";
		try
		{
			Debug.LogWarning("Material saving is only supported in Editor mode.");
		}
		catch (Exception ex)
		{
			Debug.LogError("Failed to save material: " + ex.Message);
		}
		return null;
	}

	private void OnValidate()
	{
	}

	private bool ValidateFontTable()
	{
		bool result = true;
		foreach (LocaleFontReplaceEntry item in localeFontReplaceTable)
		{
			if (item.name == "")
			{
				Debug.LogWarning("localeFontReplaceTable有未起名的entry name。");
				result = false;
			}
			if ((from locale in item.pairs
				group locale by locale.locale into @group
				where @group.Count() > 1
				select @group).ToList().Count > 0)
			{
				Debug.LogWarning("localeFontReplaceTable的 " + item.name + " 的pair存在相同的locale。");
				result = false;
			}
		}
		if ((from entry in localeFontReplaceTable
			group entry by entry.material into @group
			where @group.Count() > 1
			select @group).ToList().Count > 0)
		{
			Debug.LogWarning("localeFontReplaceTable存在相同的被继承字体材质。");
			result = false;
		}
		return result;
	}
}
