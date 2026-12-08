using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class LoadingScreen : AnimatedPanel
{
	[NotObfuscatedCause("Class: Because of the deactivation of the 'Obfuscate delegate classes' settings.")]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	[NotObfuscatedCause("Namespace: Because of the deactivation of the 'Obfuscate delegate classes' settings.")]
	public delegate void OnCloseLoadingScreen();

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const float MIN_WAITING_TIME = 1f;

	private static LoadingScreen nmk;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TextMeshProUGUI TitleText;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TextMeshProUGUI ContentText;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private Image ShuttleImage;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TextMeshProUGUI TipIndication;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private ButtonIndication CloseIndication;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool AutoClose;

	private float nmm;

	private List<CanvasGroup> nmn = new List<CanvasGroup>();

	private List<qi.HintType> nmo;

	private int nmp;

	private int nmr;

	private int nms;

	private Coroutine nmt;

	private static LoadingScreen pvx => Resources.Load<LoadingScreen>("UI/LoadingScreen");

	public static LoadingScreen pvy
	{
		get
		{
			if (nmk == null)
			{
				nmk = Object.Instantiate(pvx);
				Object.DontDestroyOnLoad(nmk);
			}
			return nmk;
		}
	}

	public static bool pvz => pvy.ptr;

	public bool nml { get; private set; }

	public static event OnCloseLoadingScreen nmq;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		qe.pox.pob.performed += hgu;
		qe.muw += hgt;
		TipIndication.gameObject.SetActive(value: false);
		CloseIndication.gameObject.SetActive(value: false);
		ShuttleImage.gameObject.SetActive(value: true);
		nmo = qi.gbo();
		hgv(0);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		qe.pox.pob.performed -= hgu;
		qe.muw -= hgt;
	}

	private void hgt(MoveDirection a, InputAction.CallbackContext b)
	{
		if (nmo != null && nmo.Count >= 2)
		{
			if (a == MoveDirection.Left)
			{
				hgv((nmp == 0) ? (nmo.Count - 1) : (nmp - 1));
			}
			if (a == MoveDirection.Right)
			{
				hgv((nmp != nmo.Count - 1) ? (nmp + 1) : 0);
			}
		}
	}

	private void hgu(InputAction.CallbackContext a)
	{
		Close();
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void Close()
	{
		if (base.ptr && !nml)
		{
			FadeOut();
			this.gvx(delegate
			{
				this.gwl(nmn);
				LoadingScreen.nmq?.Invoke();
			});
		}
	}

	private void hgv(int a)
	{
		nmp = a;
		string[] array = this.gvr("Hints", nmo[nmp].ToString()).Split("|");
		TitleText.text = array[0];
		ContentText.text = ((array.Length > 1) ? array[1] : "");
		TitleText.gameObject.SetActive(value: true);
		ContentText.gameObject.SetActive(value: true);
		TipIndication.gameObject.SetActive(value: true);
		qi.gbp(nmo[nmp]);
	}

	public static void hgw(string a, IEnumerator b = null)
	{
		pvy.hgx(a, b);
	}

	private void hgx(string a, IEnumerator b = null)
	{
		if (!nml)
		{
			nml = true;
			if (base.gameObject.activeInHierarchy)
			{
				StartCoroutine(hgy(a));
			}
			else
			{
				rp.gkg(hgy(a, b));
			}
		}
	}

	private IEnumerator hgy(string a, IEnumerator b = null)
	{
		if (!base.ptr)
		{
			yield return gyh();
		}
		nmm = Time.unscaledTime;
		if (b != null)
		{
			yield return b;
		}
		SceneManager.LoadSceneAsync(a).completed += hgz;
	}

	private void hgz(AsyncOperation a)
	{
		nmt = StartCoroutine(hhd());
	}

	public void hha(MonoBehaviour a, IEnumerator b)
	{
		nmr++;
		a.StartCoroutine(hhb(b, nms));
	}

	private IEnumerator hhb(IEnumerator a, int b)
	{
		yield return a;
		if (b == nms)
		{
			nmr--;
		}
	}

	public void hhc()
	{
		if (nmt != null)
		{
			StopCoroutine(nmt);
			nmt = null;
			nms++;
			nmr = 0;
			AutoClose = false;
			nml = false;
		}
	}

	private IEnumerator hhd()
	{
		yield return new WaitUntil(() => nmr == 0);
		Time.timeScale = 1f;
		nmn = this.gwk();
		if (Time.unscaledTime < nmm + 1f)
		{
			yield return new WaitForSecondsRealtime(1f - (Time.unscaledTime - nmm));
		}
		hhe();
	}

	private void hhe()
	{
		nmt = null;
		nml = false;
		ShuttleImage.gameObject.SetActive(value: false);
		CloseIndication.gameObject.SetActive(value: true);
		if (AutoClose)
		{
			AutoClose = false;
			Close();
		}
	}

	[CompilerGenerated]
	private void hhf()
	{
		this.gwl(nmn);
		LoadingScreen.nmq?.Invoke();
	}

	[CompilerGenerated]
	private bool hhg()
	{
		return nmr == 0;
	}
}
