using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class CountrySelectManager : Selectable
{
	private Button nkp;

	private TextMeshProUGUI nkq;

	private Country nkr;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public UnityEvent<Country> OnValueChanged;

	public Country put
	{
		get
		{
			return nkr;
		}
		set
		{
			if (value != nkr)
			{
				nkr = value;
				OnValueChanged?.Invoke(value);
				hcv();
			}
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void Awake()
	{
		base.Awake();
		nkp = base.transform.Find("Icon").GetComponent<Button>();
		nkq = base.transform.Find("Value").GetComponent<TextMeshProUGUI>();
		hcv();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		LocalizationSettings.SelectedLocaleChanged += hct;
		qe.pox.pob.performed += hcs;
		hcw();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		LocalizationSettings.SelectedLocaleChanged -= hct;
		qe.pox.pob.performed -= hcs;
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
		hcw(true);
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnDeselect(BaseEventData eventData)
	{
		base.OnDeselect(eventData);
		hcw(false);
	}

	private void hcs(InputAction.CallbackContext a)
	{
		if (IsInteractable() && !(EventSystem.current.currentSelectedGameObject != base.gameObject))
		{
			CountryModal.Open(delegate(Country a2)
			{
				put = a2;
			}, put);
		}
	}

	private void hct(Locale a)
	{
		hcv();
	}

	public void hcu()
	{
		hcv();
		hcw();
	}

	private void hcv()
	{
		if (nkq != null)
		{
			nkq.text = nkr?.name ?? "";
		}
	}

	protected void hcw(bool? a = null)
	{
		nkp?.gameObject?.SetActive(a ?? (EventSystem.current?.currentSelectedGameObject == base.gameObject));
	}

	[CompilerGenerated]
	private void hcx(Country a)
	{
		put = a;
	}
}
