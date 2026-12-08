using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class TextSelectManager : Selectable
{
	private Button nqg;

	private TextMeshProUGUI nqh;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LocalizedString ModalTitleLocalizedString;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public UnityEvent<string> OnValueChanged;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Func<string, Task<string>> AsyncValidator;

	private TextMeshProUGUI pxi
	{
		get
		{
			if (nqh == null)
			{
				nqh = base.transform.Find("Value").GetComponent<TextMeshProUGUI>();
			}
			return nqh;
		}
	}

	public string pxj
	{
		get
		{
			return pxi.text;
		}
		set
		{
			if (value != pxi.text)
			{
				pxi.text = value;
				OnValueChanged?.Invoke(value);
			}
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void Awake()
	{
		base.Awake();
		nqg = base.transform.Find("Icon").GetComponent<Button>();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		qe.pox.pob.performed += hob;
		hoc();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		qe.pox.pob.performed -= hob;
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
		hoc(true);
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnDeselect(BaseEventData eventData)
	{
		base.OnDeselect(eventData);
		hoc(false);
	}

	private void hob(InputAction.CallbackContext a)
	{
		if (!IsInteractable() || EventSystem.current.currentSelectedGameObject != base.gameObject)
		{
			return;
		}
		if (AsyncValidator == null)
		{
			TextModal.Open(delegate(string a2)
			{
				pxj = a2;
			}, pxj, ModalTitleLocalizedString);
			return;
		}
		TextModal.Open(async delegate(string text)
		{
			string obj = await AsyncValidator(text);
			if (obj == null)
			{
				pxj = text;
			}
			return obj;
		}, pxj, ModalTitleLocalizedString);
	}

	protected void hoc(bool? a = null)
	{
		nqg?.gameObject?.SetActive(a ?? (EventSystem.current?.currentSelectedGameObject == base.gameObject));
	}

	[CompilerGenerated]
	private void hod(string a)
	{
		pxj = a;
	}

	[CompilerGenerated]
	private async Task<string> hoe(string a)
	{
		string obj = await AsyncValidator(a);
		if (obj == null)
		{
			pxj = a;
		}
		return obj;
	}
}
