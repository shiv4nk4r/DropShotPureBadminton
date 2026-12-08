using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class ModalManager : AnimatedPanel
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static ModalManager Current;

	private static readonly List<ModalManager> nni = new List<ModalManager>();

	private GameObject nnj;

	private List<CanvasGroup> nnk = new List<CanvasGroup>();

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool CloseOnBack;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool AutoClose = true;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool DestroyOnClose;

	protected Action nnl;

	private Coroutine nnm;

	protected float nnn;

	private bool nno;

	public static bool hin<a>() where a : ModalManager
	{
		nni.RemoveAll((ModalManager a) => a == null);
		return nni.Exists((ModalManager a) => a is a);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		if (nnj == null)
		{
			nnj = EventSystem.current.currentSelectedGameObject;
		}
		base.OnEnable();
		qe.pox.poc.performed += hio;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		qe.pox.poc.performed -= hio;
	}

	private void hio(InputAction.CallbackContext a)
	{
		if (CloseOnBack)
		{
			Close();
		}
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	protected void Open(Action onClose = null)
	{
		nnk = this.gwk();
		Current = this;
		if (!nni.Contains(this))
		{
			nni.Add(this);
		}
		rp.gkg(hip());
		nnl = onClose;
	}

	private IEnumerator hip()
	{
		if (nnn > 0f)
		{
			base.ptq.alpha = 0f;
			yield return new WaitForSecondsRealtime(nnn);
			if (this == null || nnm != null)
			{
				yield break;
			}
		}
		nno = true;
		yield return gyh();
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void Close()
	{
		if (nnm == null)
		{
			nnm = rp.gkg(hiq());
		}
	}

	protected IEnumerator hiq()
	{
		Current = null;
		if (nnl != null)
		{
			nnl();
		}
		this.gwl(nnk);
		nnk.Clear();
		yield return new WaitForEndOfFrame();
		try
		{
			if (Current != null)
			{
				Current.nnj = nnj;
			}
			else if (nnj?.scene.IsValid() ?? false)
			{
				EventSystem.current.SetSelectedGameObject(nnj);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Error when closing modal: " + ex.Message);
		}
		if (nno)
		{
			yield return gyi();
		}
		else if (this != null)
		{
			base.gameObject.SetActive(value: false);
		}
		nni.Remove(this);
		if (this != null && DestroyOnClose)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		nnm = null;
	}

	public void hir(GameObject a)
	{
		nnj = a;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	private static void ResetStaticStateOnLoad()
	{
		nni.Clear();
	}
}
