using System.Collections;
using System.Runtime.CompilerServices;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class Gauge : MonoBehaviour
{
	private bool nlk;

	[SerializeField]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private float value;

	private float nll;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const float ANIMATION_TIME = 1.5f;

	private Coroutine nlm;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool Animate;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private bool dynamicColor;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private Color color;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private Color backgroundColor;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private float stripeDensity;

	public float pvb
	{
		get
		{
			return value;
		}
		set
		{
			if (this.value != value)
			{
				if (nlm == null && base.isActiveAndEnabled && Animate && value < this.value)
				{
					pvc = this.value;
					nlm = StartCoroutine(her());
				}
				this.value = value;
				hel();
			}
		}
	}

	private float pvc
	{
		get
		{
			return nll;
		}
		set
		{
			if (nll != value)
			{
				nll = value;
				hem();
			}
		}
	}

	public bool pvd
	{
		get
		{
			return dynamicColor;
		}
		set
		{
			dynamicColor = value;
			if (dynamicColor)
			{
				heq();
			}
		}
	}

	public Color pve
	{
		get
		{
			return color;
		}
		set
		{
			color = value;
			hen();
		}
	}

	public Color pvf
	{
		get
		{
			return backgroundColor;
		}
		set
		{
			backgroundColor = value;
			heo();
		}
	}

	public float pvg
	{
		get
		{
			return stripeDensity;
		}
		set
		{
			stripeDensity = value;
			hep();
		}
	}

	private Material pvh => base.transform.GetChild(0).GetComponent<RawImage>().material;

	private Material pvi => base.transform.GetChild(1).GetComponent<RawImage>().material;

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void Initialize()
	{
		if (!nlk)
		{
			base.transform.GetChild(0).GetComponent<RawImage>().material = Object.Instantiate(base.transform.GetChild(0).GetComponent<RawImage>().material);
			base.transform.GetChild(1).GetComponent<RawImage>().material = Object.Instantiate(base.transform.GetChild(1).GetComponent<RawImage>().material);
			nlk = true;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		Initialize();
		nll = (Animate ? value : 0f);
		hem();
		hel();
		hen();
		heo();
		hep();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnEnable()
	{
		nll = (Animate ? value : 0f);
		hem();
		hel();
		this.gvx(delegate
		{
			RectTransform component = GetComponent<RectTransform>();
			base.transform.GetChild(0).GetComponent<RawImage>().material.SetFloat("_PixelAspect", component.rect.width / component.rect.height);
			base.transform.GetChild(1).GetComponent<RawImage>().material.SetFloat("_PixelAspect", component.rect.width / component.rect.height);
		});
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnDisable()
	{
		hes();
	}

	private void hel()
	{
		if (!nlk)
		{
			Initialize();
		}
		pvi.SetFloat("_FillAmount", value);
		if (pvd)
		{
			heq();
		}
	}

	private void hem()
	{
		if (!nlk)
		{
			Initialize();
		}
		pvh.SetFloat("_FillAmount", nll);
	}

	private void hen()
	{
		if (!nlk)
		{
			Initialize();
		}
		base.transform.GetChild(1).GetComponent<RawImage>().material.SetColor("_BaseColor", color);
	}

	private void heo()
	{
		GetComponent<Image>().color = backgroundColor;
	}

	private void hep()
	{
		if (!nlk)
		{
			Initialize();
		}
		pvi.SetFloat("_StripeDensity", stripeDensity);
	}

	private void heq()
	{
		pve = ((value > 0.4f) ? Color.Lerp(Color.yellow, qd.mui, (value - 0.4f) / 0.2f) : Color.Lerp(Color.red, Color.yellow, (value - 0.1f) / 0.3f));
	}

	private IEnumerator her()
	{
		yield return new WaitForSeconds(1.5f);
		if (value < nll)
		{
			float time = Time.time;
			float a = nll;
			while (Time.time < time + 0.2f)
			{
				yield return new WaitForEndOfFrame();
				if (value > nll)
				{
					break;
				}
				pvc = Mathf.Lerp(a, value, (Time.time - time) / 0.2f);
			}
			pvc = value;
		}
		nlm = null;
	}

	private void hes()
	{
		if (nlm != null)
		{
			StopCoroutine(nlm);
			nlm = null;
		}
		pvc = value;
	}

	public void het(CharacterStats a)
	{
		pvg = (CharacterStats.fub(a.stamina) - 0.4f).gue(0.1f, 0.6f);
	}

	[CompilerGenerated]
	private void heu()
	{
		RectTransform component = GetComponent<RectTransform>();
		base.transform.GetChild(0).GetComponent<RawImage>().material.SetFloat("_PixelAspect", component.rect.width / component.rect.height);
		base.transform.GetChild(1).GetComponent<RawImage>().material.SetFloat("_PixelAspect", component.rect.width / component.rect.height);
	}
}
