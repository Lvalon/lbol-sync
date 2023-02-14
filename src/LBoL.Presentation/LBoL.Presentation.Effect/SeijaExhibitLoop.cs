using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.StatusEffects;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class SeijaExhibitLoop : MonoBehaviour
{
	[SerializeField]
	private GameObject particleTemplate;

	[SerializeField]
	private Transform root;

	[SerializeField]
	private Material particleMaterial;

	private readonly Dictionary<string, GameObject> _particleDic = new Dictionary<string, GameObject>();

	private void Start()
	{
		root.DestroyChildren();
		particleTemplate.SetActive(value: false);
	}

	[UsedImplicitly]
	public void OnPropertyChanged(StatusEffect effect)
	{
		Sprite sprite = ResourcesHelper.TryGetSprite<StatusEffect>(effect.Id);
		if (sprite != null)
		{
			GameObject gameObject = Object.Instantiate(particleTemplate, root);
			gameObject.transform.localEulerAngles = new Vector3(Random.Range(-180, 180), Random.Range(-180, 180), 0f);
			ParticleSystemRenderer componentInChildren = gameObject.GetComponentInChildren<ParticleSystemRenderer>();
			Material material = new Material(particleMaterial)
			{
				mainTexture = sprite.texture
			};
			componentInChildren.material = material;
			gameObject.SetActive(value: true);
			_particleDic.Add(effect.Id, gameObject);
		}
	}

	public GameObject GetParticle(string id)
	{
		if (_particleDic.TryGetValue(id, out var value))
		{
			return value.GetComponentInChildren<ParticleSystem>().gameObject;
		}
		return null;
	}
}
