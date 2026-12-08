using System.Collections;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class AnimatedPanel : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const float ANIMATION_DURATION = 0.25f;

	private CanvasGroup nij;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	protected bool defaultVisible;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	protected bool maintainSelectedObject = true;

	protected GameObject nik;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	protected GameObject defaultSelectedObject;

	private Coroutine nil;

	private Coroutine nim;

	private Vector2? nin;

	protected CanvasGroup ptq
	{
		get
		{
			if (nij == null)
			{
				Initialize();
			}
			return nij;
		}
	}

	public bool ptr
	{
		get
		{
			if (base.gameObject.activeInHierarchy)
			{
				return ptq.interactable;
			}
			return false;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void Awake()
	{
		Initialize();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void OnEnable()
	{
		GameObject gameObject = ((nik != null && nik.activeInHierarchy) ? nik : defaultSelectedObject);
		if (gameObject != null)
		{
			if (ModalManager.Current != null && ModalManager.Current != this)
			{
				ModalManager.Current.hir(gameObject);
			}
			else
			{
				EventSystem.current.SetSelectedGameObject(gameObject);
			}
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void OnDisable()
	{
		if (nil != null)
		{
			StopCoroutine(nil);
			gyu();
			nil = null;
			gyp();
		}
		if (nim != null)
		{
			StopCoroutine(nim);
			gyu();
			nim = null;
			ptq.interactable = false;
			ptq.alpha = 0f;
			base.gameObject.SetActive(value: false);
		}
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Initialize()
	{
		nij = GetComponent<CanvasGroup>();
		if (nij == null)
		{
			nij = base.gameObject.AddComponent<CanvasGroup>();
			nij.alpha = (defaultVisible ? 1 : 0);
			nij.interactable = defaultVisible;
		}
	}

	protected virtual void cyi()
	{
		if (maintainSelectedObject)
		{
			nik = EventSystem.current.currentSelectedGameObject;
		}
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void FadeIn()
	{
		gyg(gyh(), b: true);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void FadeOut()
	{
		gyg(gyi(), b: false);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SlideRightFadeIn()
	{
		gyg(gyj(), b: true);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SlideRightFadeOut()
	{
		gyg(gyk(), b: false);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SlideLeftFadeIn()
	{
		gyg(gyl(), b: true);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SlideLeftFadeOut()
	{
		gyg(gym(), b: false);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SlideUpFadeIn()
	{
		gyg(gyn(), b: true);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SlideDownFadeOut()
	{
		gyg(gyo(), b: false);
	}

	private void gyg(IEnumerator a, bool b)
	{
		if (nil != null || nim != null)
		{
			if ((nil != null && b) || (nim != null && !b))
			{
				return;
			}
			if (nil != null && !b)
			{
				StopCoroutine(nil);
				gyu();
				nil = null;
				gyq();
			}
			if (nim != null && b)
			{
				StopCoroutine(nim);
				gyu();
				nim = null;
				if (base.gameObject.activeInHierarchy)
				{
					base.gameObject.SetActive(value: false);
				}
				gyp();
			}
		}
		else
		{
			Coroutine coroutine = null;
			coroutine = ((!base.gameObject.activeInHierarchy) ? rp.gkg(a) : StartCoroutine(a));
			if (b)
			{
				nil = coroutine;
			}
			else
			{
				nim = coroutine;
			}
		}
	}

	public IEnumerator gyh()
	{
		yield return gyr("FadeIn");
	}

	public IEnumerator gyi()
	{
		yield return gys("FadeOut");
	}

	public IEnumerator gyj()
	{
		yield return gyr("SlideRightFadeIn");
	}

	public IEnumerator gyk()
	{
		yield return gys("SlideRightFadeOut");
	}

	public IEnumerator gyl()
	{
		yield return gyr("SlideLeftFadeIn");
	}

	public IEnumerator gym()
	{
		yield return gys("SlideLeftFadeOut");
	}

	public IEnumerator gyn()
	{
		yield return gyr("SlideUpFadeIn");
	}

	public IEnumerator gyo()
	{
		yield return gys("SlideDownFadeOut");
	}

	public void gyp()
	{
		base.gameObject.SetActive(value: true);
		ptq.alpha = 1f;
		ptq.interactable = true;
	}

	public void gyq()
	{
		cyi();
		ptq.interactable = false;
		ptq.alpha = 0f;
		base.gameObject.SetActive(value: false);
	}

	private IEnumerator gyr(string a)
	{
		yield return new WaitForEndOfFrame();
		base.gameObject.SetActive(value: true);
		yield return gyt(a);
		nil = null;
	}

	private IEnumerator gys(string a)
	{
		cyi();
		yield return new WaitForEndOfFrame();
		yield return gyt(a);
		nim = null;
		if (this != null && base.gameObject.scene.IsValid())
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private IEnumerator gyt(string a)
	{
		RectTransform component = GetComponent<RectTransform>();
		Vector2 anchoredPosition = component.anchoredPosition;
		nin = anchoredPosition;
		float unscaledTime = Time.unscaledTime;
		switch (a)
		{
		case "FadeIn":
			ptq.interactable = true;
			ptq.alpha = 0f;
			while (Time.unscaledTime <= unscaledTime + 0.25f)
			{
				ptq.alpha = Mathf.Lerp(0f, 1f, (Time.unscaledTime - unscaledTime) / 0.25f);
				yield return new WaitForEndOfFrame();
			}
			ptq.alpha = 1f;
			break;
		case "FadeOut":
			ptq.interactable = false;
			ptq.alpha = 1f;
			while (Time.unscaledTime <= unscaledTime + 0.25f)
			{
				ptq.alpha = Mathf.Lerp(1f, 0f, (Time.unscaledTime - unscaledTime) / 0.25f);
				yield return new WaitForEndOfFrame();
			}
			ptq.alpha = 0f;
			break;
		case "SlideRightFadeIn":
			ptq.interactable = true;
			ptq.alpha = 0f;
			component.anchoredPosition = anchoredPosition + new Vector2(50f, 0f);
			while (Time.unscaledTime <= unscaledTime + 0.25f)
			{
				ptq.alpha = Mathf.Lerp(0f, 1f, (Time.unscaledTime - unscaledTime) / 0.25f);
				component.anchoredPosition = anchoredPosition + new Vector2(Mathf.Lerp(50f, 0f, (Time.unscaledTime - unscaledTime) / 0.25f), 0f);
				yield return new WaitForEndOfFrame();
			}
			component.anchoredPosition = anchoredPosition;
			ptq.alpha = 1f;
			break;
		case "SlideRightFadeOut":
			ptq.interactable = false;
			ptq.alpha = 1f;
			while (Time.unscaledTime <= unscaledTime + 0.25f)
			{
				ptq.alpha = Mathf.Lerp(1f, 0f, (Time.unscaledTime - unscaledTime) / 0.25f);
				component.anchoredPosition = anchoredPosition + new Vector2(Mathf.Lerp(0f, 50f, (Time.unscaledTime - unscaledTime) / 0.25f), 0f);
				yield return new WaitForEndOfFrame();
			}
			component.anchoredPosition = anchoredPosition;
			ptq.alpha = 0f;
			break;
		case "SlideLeftFadeIn":
			ptq.interactable = true;
			ptq.alpha = 0f;
			component.anchoredPosition = anchoredPosition + new Vector2(-50f, 0f);
			while (Time.unscaledTime <= unscaledTime + 0.25f)
			{
				ptq.alpha = Mathf.Lerp(0f, 1f, (Time.unscaledTime - unscaledTime) / 0.25f);
				component.anchoredPosition = anchoredPosition + new Vector2(Mathf.Lerp(-50f, 0f, (Time.unscaledTime - unscaledTime) / 0.25f), 0f);
				yield return new WaitForEndOfFrame();
			}
			component.anchoredPosition = anchoredPosition;
			ptq.alpha = 1f;
			break;
		case "SlideLeftFadeOut":
			ptq.interactable = false;
			ptq.alpha = 1f;
			while (Time.unscaledTime <= unscaledTime + 0.25f)
			{
				ptq.alpha = Mathf.Lerp(1f, 0f, (Time.unscaledTime - unscaledTime) / 0.25f);
				component.anchoredPosition = anchoredPosition + new Vector2(Mathf.Lerp(0f, -50f, (Time.unscaledTime - unscaledTime) / 0.25f), 0f);
				yield return new WaitForEndOfFrame();
			}
			component.anchoredPosition = anchoredPosition;
			ptq.alpha = 0f;
			break;
		case "SlideUpFadeIn":
			ptq.interactable = true;
			ptq.alpha = 0f;
			component.anchoredPosition = anchoredPosition + new Vector2(0f, -50f);
			while (Time.unscaledTime <= unscaledTime + 0.25f)
			{
				ptq.alpha = Mathf.Lerp(0f, 1f, (Time.unscaledTime - unscaledTime) / 0.25f);
				component.anchoredPosition = anchoredPosition + new Vector2(0f, Mathf.Lerp(-50f, 0f, (Time.unscaledTime - unscaledTime) / 0.25f));
				yield return new WaitForEndOfFrame();
			}
			component.anchoredPosition = anchoredPosition;
			ptq.alpha = 1f;
			break;
		case "SlideDownFadeOut":
			ptq.interactable = false;
			ptq.alpha = 1f;
			while (Time.unscaledTime <= unscaledTime + 0.25f)
			{
				ptq.alpha = Mathf.Lerp(1f, 0f, (Time.unscaledTime - unscaledTime) / 0.25f);
				component.anchoredPosition = anchoredPosition + new Vector2(0f, Mathf.Lerp(0f, -50f, (Time.unscaledTime - unscaledTime) / 0.25f));
				yield return new WaitForEndOfFrame();
			}
			component.anchoredPosition = anchoredPosition;
			ptq.alpha = 0f;
			break;
		}
		nin = null;
		yield return new WaitForSecondsRealtime(0.1f);
	}

	private void gyu()
	{
		if (nin.HasValue)
		{
			GetComponent<RectTransform>().anchoredPosition = nin.Value;
			nin = null;
		}
	}
}
