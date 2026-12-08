using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class KeyBindingSelectManager : Selectable
{
	[Serializable]
	[CompilerGenerated]
	[NotObfuscatedCause("Class: Because of the deactivation of the 'Obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	[NotObfuscatedCause("Namespace: Because of the deactivation of the 'Obfuscate serializable classes' settings.")]
	private sealed class _003C_003Ec
	{
		[NotObfuscatedCause("Because of the deactivated 'Obfuscate serializable classes' setting.")]
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		[NotObfuscatedCause("Because of the deactivated 'Obfuscate serializable classes' setting.")]
		public static Action _003C_003E9__25_3;

		internal void hev()
		{
			qe.muu.Enable();
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vb
	{
		public KeyBindingSelectManager nln;

		public string nlo;

		internal void hew()
		{
			nln.hfi();
			nln.nlr.Dispose();
			nln.nlr = null;
			nln.gvt(0.1f, _003C_003Ec._003C_003E9.hev);
		}

		internal void hex(InputActionRebindingExtensions.RebindingOperation a)
		{
			rg.pra = a.action.actionMap.asset.SaveBindingOverridesAsJson();
			nln.OnBindingChanged?.Invoke(nln, nlo);
			hew();
		}

		internal void hey(InputActionRebindingExtensions.RebindingOperation a)
		{
			hew();
		}
	}

	private TextMeshProUGUI nlp;

	private Button nlq;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public InputActionReference ActionReference;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool IsGamepad;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string CompositePartName;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public UnityEvent<KeyBindingSelectManager, string> OnBindingChanged;

	public InputActionRebindingExtensions.RebindingOperation nlr { get; private set; }

	private string pvj
	{
		get
		{
			if (!IsGamepad)
			{
				return "Keyboard";
			}
			return "Gamepad";
		}
	}

	private string pvk
	{
		get
		{
			if (!IsGamepad)
			{
				return "<Keyboard>";
			}
			return "<Gamepad>";
		}
	}

	public int pvl
	{
		get
		{
			InputAction action = ActionReference.action;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				InputBinding inputBinding = action.bindings[i];
				if ((string.IsNullOrEmpty(CompositePartName) || (inputBinding.isPartOfComposite && !(inputBinding.name != CompositePartName))) && inputBinding.groups.Contains(pvj))
				{
					return i;
				}
			}
			return -1;
		}
	}

	public InputBinding pvm => ActionReference.action.bindings[pvl];

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void Awake()
	{
		base.Awake();
		nlp = base.transform.Find("Value").GetComponent<TextMeshProUGUI>();
		nlq = base.transform.Find("Icon").GetComponent<Button>();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		qe.pox.pob.performed += hff;
		hfi();
		hfh();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		qe.pox.pob.performed -= hff;
		if (nlr != null)
		{
			nlr.Cancel();
		}
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnPointerEnter(PointerEventData eventData)
	{
		AudioManager.PlayMenuChange();
		EventSystem.current.SetSelectedGameObject(base.gameObject);
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		hfh(true);
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnDeselect(BaseEventData eventData)
	{
		base.OnDeselect(eventData);
		hfh(false);
		if (nlr != null)
		{
			nlr.Cancel();
		}
	}

	private void hff(InputAction.CallbackContext a)
	{
		if (IsInteractable() && !(EventSystem.current.currentSelectedGameObject != base.gameObject))
		{
			hfg();
		}
	}

	private void hfg()
	{
		vb CS_0024_003C_003E8__locals7 = new vb();
		CS_0024_003C_003E8__locals7.nln = this;
		int num = pvl;
		if (num == -1)
		{
			throw new InvalidOperationException("Binding not found");
		}
		InputAction action = ActionReference.action;
		qe.muu.Disable();
		nlp.text = this.gvr("Commands", "PressKey");
		CS_0024_003C_003E8__locals7.nlo = action.bindings[num].effectivePath;
		nlr = action.PerformInteractiveRebinding(num).WithCancelingThrough("<Keyboard>/escape").OnMatchWaitForAnother(0.1f)
			.OnComplete(delegate(InputActionRebindingExtensions.RebindingOperation a)
			{
				rg.pra = a.action.actionMap.asset.SaveBindingOverridesAsJson();
				CS_0024_003C_003E8__locals7.nln.OnBindingChanged?.Invoke(CS_0024_003C_003E8__locals7.nln, CS_0024_003C_003E8__locals7.nlo);
				CS_0024_003C_003E8__locals7.hew();
			})
			.OnCancel(delegate
			{
				CS_0024_003C_003E8__locals7.hew();
			});
		nlr.Start();
	}

	protected void hfh(bool? a = null)
	{
		nlq?.gameObject?.SetActive(a ?? (EventSystem.current?.currentSelectedGameObject == base.gameObject));
	}

	public void hfi()
	{
		nlp.text = ActionReference.action.GetBindingDisplayString(pvl);
	}
}
