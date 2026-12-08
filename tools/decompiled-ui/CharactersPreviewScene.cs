using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class CharactersPreviewScene : MonoBehaviour
{
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class uv
	{
		public (CharactersPreviewScenePosition, CharacterInfo, CharacterIdlePose)[] nki;

		public Func<KeyValuePair<CharactersPreviewScenePosition, Character3DPreview>, bool> nkj;

		internal bool hcd(KeyValuePair<CharactersPreviewScenePosition, Character3DPreview> a)
		{
			uw uw = new uw
			{
				nkk = a
			};
			return !nki.Any(uw.hce);
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class uw
	{
		public KeyValuePair<CharactersPreviewScenePosition, Character3DPreview> nkk;

		internal bool hce((CharactersPreviewScenePosition, CharacterInfo, CharacterIdlePose) a)
		{
			return a.Item1 == nkk.Key;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Camera;

	private Vector3 nkl;

	private Vector3? nkm;

	private Vector3? nkn;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Character3DPreview CenterCharacter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Character3DPreview LeftCharacter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Character3DPreview LeftPairACharacter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Character3DPreview LeftPairBCharacter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Character3DPreview RightCharacter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Character3DPreview RightPairACharacter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Character3DPreview RightPairBCharacter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject LeftLight;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject CenterLight;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject RightLight;

	private Dictionary<CharactersPreviewScenePosition, Character3DPreview> nko;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Awake()
	{
		nkl = Camera.transform.position;
		nko = new Dictionary<CharactersPreviewScenePosition, Character3DPreview>
		{
			{
				CharactersPreviewScenePosition.Center,
				CenterCharacter
			},
			{
				CharactersPreviewScenePosition.Left,
				LeftCharacter
			},
			{
				CharactersPreviewScenePosition.LeftPairA,
				LeftPairACharacter
			},
			{
				CharactersPreviewScenePosition.LeftPairB,
				LeftPairBCharacter
			},
			{
				CharactersPreviewScenePosition.Right,
				RightCharacter
			},
			{
				CharactersPreviewScenePosition.RightPairA,
				RightPairACharacter
			},
			{
				CharactersPreviewScenePosition.RightPairB,
				RightPairBCharacter
			}
		};
		foreach (Character3DPreview value in nko.Values)
		{
			value.njh = Camera;
		}
	}

	public void hcf(CharactersPreviewScenePosition a, CharacterInfo b, CharacterIdlePose c)
	{
		hcg((a, b, c));
	}

	public void hcg(params (CharactersPreviewScenePosition, CharacterInfo, CharacterIdlePose)[] items)
	{
		foreach (KeyValuePair<CharactersPreviewScenePosition, Character3DPreview> item in nko.Where(delegate(KeyValuePair<CharactersPreviewScenePosition, Character3DPreview> a)
		{
			uw uw = new uw();
			uw.nkk = a;
			return !items.Any(uw.hce);
		}))
		{
			item.Deconstruct(out var _, out var value);
			value.gameObject.SetActive(value: false);
		}
		(CharactersPreviewScenePosition, CharacterInfo, CharacterIdlePose)[] array = items;
		for (int num = 0; num < array.Length; num++)
		{
			(CharactersPreviewScenePosition, CharacterInfo, CharacterIdlePose) tuple = array[num];
			Character3DPreview character3DPreview = nko[tuple.Item1];
			character3DPreview.gameObject.SetActive(value: true);
			character3DPreview.gzn(tuple.Item2, tuple.Item3);
		}
		LeftLight.SetActive(LeftCharacter.gameObject.activeInHierarchy || LeftPairACharacter.gameObject.activeInHierarchy || LeftPairBCharacter.gameObject.activeInHierarchy);
		RightLight.SetActive(RightCharacter.gameObject.activeInHierarchy || RightPairACharacter.gameObject.activeInHierarchy || RightPairBCharacter.gameObject.activeInHierarchy);
		CenterLight.SetActive(CenterCharacter.gameObject.activeInHierarchy);
	}

	public void hch()
	{
		foreach (Character3DPreview value in nko.Values)
		{
			value.gameObject.SetActive(value: false);
		}
		LeftLight.SetActive(value: false);
		RightLight.SetActive(value: false);
		CenterLight.SetActive(value: false);
	}

	public void hci(Vector3? a = null)
	{
		Vector3 vector = a ?? nkl;
		if (!((Camera.transform.position - vector).magnitude < 0.2f))
		{
			nkm = Camera.transform.position;
			nkn = vector;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (nkn.HasValue && nkm.HasValue)
		{
			float num = 0.3f;
			float num2 = (nkn.Value - nkm.Value).magnitude * Time.deltaTime / num;
			float magnitude = (Camera.transform.position - nkn.Value).magnitude;
			if (num2 > magnitude)
			{
				Camera.transform.position = nkn.Value;
				nkn = (nkm = null);
			}
			else
			{
				Camera.transform.position += (nkn.Value - Camera.transform.position).normalized * num2;
			}
		}
	}
}
