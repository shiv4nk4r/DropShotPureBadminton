using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class LeftRightSelectManager : LeftRightInputManager
{
	[NotObfuscatedCause("Class: Because of the deactivation of the 'Obfuscate delegate classes' settings.")]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	[NotObfuscatedCause("Namespace: Because of the deactivation of the 'Obfuscate delegate classes' settings.")]
	public delegate void OnValueChangedDelegate(LeftRightSelectManager obj, int value);

	private TMP_Text nlu;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LocalizedStringTable StringTable;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<string> Options;

	protected int nlv;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public UnityEvent<int> OnValueChanged;

	protected override bool pvn => nlv <= 0;

	protected override bool pvo => nlv >= Options.Count - 1;

	public int pvp
	{
		get
		{
			return nlv;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			if (value >= Options.Count)
			{
				value = Options.Count - 1;
			}
			if (value != nlv)
			{
				nlv = value;
				OnValueChanged.Invoke(pvp);
				this.nlw?.Invoke(this, pvp);
			}
			hfw();
			hfn();
		}
	}

	public event OnValueChangedDelegate nlw;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void Awake()
	{
		base.Awake();
		nlu = base.transform.Find("Value").GetComponent<TMP_Text>();
		hfw();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		LocalizationSettings.SelectedLocaleChanged += hfu;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		LocalizationSettings.SelectedLocaleChanged -= hfu;
	}

	private void hfu(Locale a)
	{
		hfw();
	}

	public void hfv()
	{
		hfw();
		hfn();
	}

	private void hfw()
	{
		if (nlu != null)
		{
			nlu.text = hfx(nlv);
		}
	}

	private string hfx(int a)
	{
		if (a < 0 || a > Options.Count - 1)
		{
			return string.Empty;
		}
		return (StringTable.IsEmpty ? null : StringTable.GetTable()?.GetEntry(Options[a])?.Value) ?? Options[a] ?? string.Empty;
	}

	protected override void hfl()
	{
		pvp--;
	}

	protected override void hfm()
	{
		pvp++;
	}
}
