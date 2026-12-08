using System.Collections;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class Character3DPreview : MonoBehaviour
{
	private GameObject nji;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CharacterIdlePose pose;

	private float? njj;

	private bool njk;

	private Coroutine njl;

	private Coroutine njm;

	public GameObject njh
	{
		get; [NotObfuscatedCause("Because the method might be a gui method.")]
		set;
	}

	public CharacterIdlePose ptw
	{
		get
		{
			return pose;
		}
		set
		{
			pose = value;
			if (nji != null)
			{
				Animator component = nji.GetComponent<Animator>();
				component.SetBool("CrossedArms", pose == CharacterIdlePose.CrossedArms);
				component.SetBool("Racket", pose == CharacterIdlePose.Racket);
				nji.GetComponent<CharacterRacket>().pms = pose == CharacterIdlePose.Racket;
			}
		}
	}

	public bool ptx
	{
		get
		{
			return njk;
		}
		set
		{
			njk = value;
			if (!njk && njj.HasValue)
			{
				base.transform.rotation = Quaternion.Euler(0f, njj.Value, 0f);
			}
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Start()
	{
		njj = base.transform.rotation.eulerAngles.y;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (njk && ModalManager.Current == null && njm == null)
		{
			if (qe.pox.pnx.IsPressed())
			{
				base.transform.rotation = Quaternion.Euler(0f, base.transform.rotation.eulerAngles.y + 90f * Time.deltaTime, 0f);
			}
			if (qe.pox.pny.IsPressed())
			{
				base.transform.rotation = Quaternion.Euler(0f, base.transform.rotation.eulerAngles.y - 90f * Time.deltaTime, 0f);
			}
		}
	}

	public void gzn(CharacterInfo a, CharacterIdlePose? b = null)
	{
		if (njl != null)
		{
			StopCoroutine(njl);
			njl = null;
		}
		if (njj.HasValue)
		{
			base.transform.rotation = Quaternion.Euler(0f, njj.Value, 0f);
		}
		njl = StartCoroutine(gzo(a, b));
	}

	public IEnumerator gzo(CharacterInfo a, CharacterIdlePose? b = null)
	{
		ResourceRequest resourceRequest = Resources.LoadAsync<GameObject>("Characters/" + a.modelId);
		yield return resourceRequest;
		if (nji != null)
		{
			Object.DestroyImmediate(nji);
		}
		GameObject gameObject = Object.Instantiate(resourceRequest.asset as GameObject, base.transform);
		gameObject.gwd(LayerMask.NameToLayer("Hidden"));
		gameObject.name = "Character";
		Animator component = gameObject.GetComponent<Animator>();
		component.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("IdleAnimator");
		if ((b ?? pose) == CharacterIdlePose.Racket)
		{
			component.SetBool("Racket", value: true);
			component.Play("Idle-Racket", 0, Random.Range(0, 1));
		}
		else if ((b ?? pose) == CharacterIdlePose.CrossedArms)
		{
			component.SetBool("CrossedArms", value: true);
			component.Play("Idle-CrossedArms", 0, Random.Range(0, 1));
		}
		component.SetBool("IsMirrored", a.leftHanded);
		gameObject.AddComponent<CharacterRandomBlink>();
		if (njh != null)
		{
			gameObject.AddComponent<CharacterLookAt>();
		}
		CharacterRacket characterRacket = gameObject.AddComponent<CharacterRacket>();
		characterRacket.Initialize(a.leftHanded);
		characterRacket.pms = (b ?? pose) == CharacterIdlePose.Racket;
		tt.gsq(gameObject, a);
		nji = gameObject;
		yield return new WaitForEndOfFrame();
		if (njh != null)
		{
			gzq();
		}
		gameObject.gwd(LayerMask.NameToLayer("Default"));
	}

	public void gzp(CharacterInfo a)
	{
		if (nji != null)
		{
			tt.gsq(nji, a);
		}
	}

	public void gzq()
	{
		nji.GetComponent<CharacterLookAt>().mqf.transform.position = nji.transform.position + Quaternion.Euler(0f, -5f, 0f) * (njh.transform.position - nji.transform.position);
	}

	public void gzr(float a)
	{
		if (njm != null)
		{
			StopCoroutine(njm);
			njm = null;
		}
		njm = StartCoroutine(gzs(a));
	}

	private IEnumerator gzs(float a)
	{
		Quaternion rotation = base.transform.rotation;
		Quaternion quaternion = Quaternion.Euler(0f, a, 0f);
		float time = Time.time;
		float num = 0.3f;
		while (Time.time < time + num)
		{
			base.transform.rotation = Quaternion.Lerp(rotation, quaternion, (Time.time - time) / num);
			yield return new WaitForEndOfFrame();
		}
		base.transform.rotation = quaternion;
		njm = null;
	}
}
