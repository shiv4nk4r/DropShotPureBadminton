using System;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class SimpleModal : ModalManager
{
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	public class vk
	{
		public float? nnp;

		public float? nnq;

		public TextAlignmentOptions? nnr;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI MessageText;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button LeftButton;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI LeftButtonText;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button RightButton;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI RightButtonText;

	private Action nns;

	private Action nnt;

	private static bool nnv;

	public bool nnu { get; private set; }

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void Open(Action onClickLeft, Action onClickRight, Action onClose = null)
	{
		Open(onClose);
		nns = onClickLeft;
		nnt = onClickRight;
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void ClickLeft()
	{
		nnu = true;
		if (AutoClose)
		{
			Close();
		}
		if (nns != null)
		{
			nns();
		}
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void ClickRight()
	{
		nnu = true;
		if (AutoClose)
		{
			Close();
		}
		if (nnt != null)
		{
			nnt();
		}
	}

	public static void hiv()
	{
		nnv = true;
	}

	public static void hiw(string a, Action b)
	{
		bool num = nnv;
		nnv = false;
		hjb(a, b);
		nnv = num;
	}

	public static SimpleModal hix(string a, string b, Action c, string d, Action e, bool f = false, Action g = null, vk h = null, string i = "Modal")
	{
		if (nnv)
		{
			Debug.Log("[SimpleModal] refused while another message holds the screen: " + a);
			return null;
		}
		SimpleModal component = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/" + i)).GetComponent<SimpleModal>();
		component.AutoClose = true;
		component.CloseOnBack = f;
		component.DestroyOnClose = true;
		component.MessageText.text = a;
		component.LeftButtonText.text = b;
		Transform child = component.transform.GetChild(0);
		if (h != null && h.nnp.HasValue)
		{
			child.GetComponent<RectTransform>().gvj(h.nnp.Value);
		}
		if (h != null && h.nnq.HasValue)
		{
			child.GetComponent<RectTransform>().gvk(h.nnq.Value);
		}
		if (h != null && h.nnr.HasValue)
		{
			component.MessageText.GetComponent<TextMeshProUGUI>().alignment = h.nnr.Value;
		}
		if (d == null)
		{
			component.RightButton.gameObject.SetActive(value: false);
			component.defaultSelectedObject = component.LeftButton.gameObject;
		}
		else
		{
			component.RightButtonText.text = d;
		}
		component.Open(c, e, g);
		return component;
	}

	public static void hiy(string a, string b, Action c, bool d = false, Action e = null, vk f = null)
	{
		hix(a, b, c, null, null, d, e, f);
	}

	public static SimpleModal hiz(string a, Action b, Action c, bool d = false, Action e = null, vk f = null)
	{
		return hix(a, tp.grz("Global", "No"), c, tp.grz("Global", "Yes"), b, d, e, f);
	}

	public static void hja(string a, Action b, bool c = true, Action d = null, vk e = null)
	{
		hix(a, tp.grz("Global", "Cancel"), delegate
		{
			AudioManager.PlayMenuChange();
		}, tp.grz("Global", "Ok").ToUpper(), b, c, d, e);
	}

	public static void hjb(string a, Action b = null, bool c = true, vk d = null)
	{
		hiy(a, tp.grz("Global", "Ok").ToUpper(), null, c, b, d);
	}

	private static void hjc(Scene a, LoadSceneMode b)
	{
		nnv = false;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	private static void ResetStaticStateOnLoad()
	{
		nnv = false;
		SceneManager.sceneLoaded -= hjc;
		SceneManager.sceneLoaded += hjc;
	}
}
