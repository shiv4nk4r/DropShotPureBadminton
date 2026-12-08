using System.Runtime.CompilerServices;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(TextMeshProUGUI))]
[RequireComponent(typeof(TextMeshProWithButtonIndication))]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class ButtonIndication : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool AutoSize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public InputActionReference ActionReference;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string CustomIconName;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LocalizedString LocalizedString;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string Text;

	private TextMeshProUGUI nir;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		nir = GetComponent<TextMeshProUGUI>();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		LocalizedString.StringChanged += gyx;
		nir.OnPreRenderText += gyw;
		gyy();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		LocalizedString.StringChanged -= gyx;
		nir.OnPreRenderText -= gyw;
	}

	private void gyw(TMP_TextInfo a)
	{
		if (AutoSize)
		{
			this.gvx(delegate
			{
				Vector2 preferredValues = nir.GetPreferredValues();
				GetComponent<RectTransform>().gvj(preferredValues.x);
				LayoutRebuilder.MarkLayoutForRebuild(base.transform as RectTransform);
			});
		}
	}

	private void gyx(string a)
	{
		if (nir != null)
		{
			string text = "";
			if (!string.IsNullOrWhiteSpace(CustomIconName))
			{
				text = "<size=120%><sprite name=\"" + CustomIconName + "\"></size>  ";
			}
			else if (!string.IsNullOrWhiteSpace(ActionReference?.name))
			{
				text = "<size=120%><cmd=" + ActionReference.name + "></size>  ";
			}
			nir.text = text + a;
		}
	}

	private void gyy()
	{
		if (nir != null)
		{
			if (LocalizedString.IsEmpty)
			{
				gyx(Text);
			}
			else
			{
				LocalizedString.RefreshString();
			}
		}
	}

	[CompilerGenerated]
	private void gyz()
	{
		Vector2 preferredValues = nir.GetPreferredValues();
		GetComponent<RectTransform>().gvj(preferredValues.x);
		LayoutRebuilder.MarkLayoutForRebuild(base.transform as RectTransform);
	}
}
