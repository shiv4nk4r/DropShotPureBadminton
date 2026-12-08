using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class TextModal : ModalManager
{
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vl
	{
		public Func<char, char> nnw;

		internal char hjg(string a, int b, char c)
		{
			return nnw(c);
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vm
	{
		public Action<string> nnx;

		internal Task<string> hjh(string a)
		{
			nnx(a);
			return Task.FromResult<string>(null);
		}
	}

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LocalizedTextMeshPro titleText;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TMP_InputField textInput;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private GameObject errorContainer;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TextMeshProUGUI errorText;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private GameObject loadingIcon;

	private Func<string, Task<string>> nny;

	private bool nnz;

	private bool noa;

	private VirtualKeyboard noc;

	private Func<char, char> nod;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		qe.pox.pob.performed += hjj;
		textInput.onValueChanged.AddListener(hjk);
		this.gvt(0.1f, delegate
		{
			if (InputSystem.devices.Any((InputDevice a) => a is Keyboard))
			{
				textInput.Select();
				textInput.ActivateInputField();
			}
			else
			{
				noc = VirtualKeyboard.hpa(textInput.text);
				noc.nqn += delegate(VirtualKeyboard a, string b)
				{
					textInput.text = b;
				};
				noc.nqo += delegate
				{
					hjm();
				};
				this.gvx(delegate
				{
					noc.Open();
				});
			}
		});
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		qe.pox.pob.performed -= hjj;
		textInput.onValueChanged.RemoveListener(hjk);
	}

	protected override void cyi()
	{
		base.cyi();
		if (noc != null)
		{
			noc.Close();
		}
	}

	private void hji(string a, LocalizedString b, Func<char, char> c, int d)
	{
		nod = c;
		textInput.onValidateInput = ((c != null) ? ((TMP_InputField.OnValidateInput)((string text, int num, char arg) => c(arg))) : null);
		if (d > 0)
		{
			textInput.characterLimit = d;
		}
		textInput.text = ((a != null && c != null) ? hjl(a, c) : a);
		titleText.poz = b;
		hjp();
		hjn(a: false);
	}

	private void hjj(InputAction.CallbackContext a)
	{
		if (noc == null)
		{
			hjm();
		}
	}

	private void hjk(string a)
	{
		hjp();
		if (nod != null && a != null)
		{
			string text = hjl(a, nod);
			if (!(text == a))
			{
				textInput.SetTextWithoutNotify(text);
				textInput.caretPosition = text.Length;
			}
		}
	}

	private static string hjl(string a, Func<char, char> b)
	{
		return new string((from c in a.Select(b)
			where c != '\0'
			select c).ToArray());
	}

	private async void hjm()
	{
		if (noa)
		{
			return;
		}
		noa = true;
		hjp();
		hjn(a: true);
		string text;
		try
		{
			text = await nny(textInput.text);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			text = tp.grz("Online", "ErrorNetwork");
		}
		if (!(this == null))
		{
			noa = false;
			hjn(a: false);
			if (string.IsNullOrEmpty(text))
			{
				Close();
			}
			else
			{
				hjo(text);
			}
		}
	}

	private void hjn(bool a)
	{
		loadingIcon.SetActive(a);
		textInput.interactable = !a;
		CloseOnBack = !a && nnz;
	}

	private void hjo(string a)
	{
		errorContainer.SetActive(value: true);
		errorText.text = a;
	}

	private void hjp()
	{
		errorContainer.SetActive(value: false);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public static void Open(Action<string> onValidate, string currentText = null, LocalizedString titleLocalizedString = null)
	{
		Open(delegate(string a)
		{
			onValidate(a);
			return Task.FromResult<string>(null);
		}, currentText, titleLocalizedString);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public static void Open(Func<string, Task<string>> onValidate, string currentText = null, LocalizedString titleLocalizedString = null, bool closeOnBack = true, Func<char, char> normalizeChar = null, int characterLimit = 0)
	{
		TextModal component = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/TextModal")).GetComponent<TextModal>();
		component.AutoClose = true;
		component.nnz = closeOnBack;
		component.DestroyOnClose = true;
		component.Open((Action)delegate
		{
		});
		component.nny = onValidate;
		component.hji(currentText, titleLocalizedString, normalizeChar, characterLimit);
	}

	[CompilerGenerated]
	private void hjq()
	{
		if (InputSystem.devices.Any((InputDevice a) => a is Keyboard))
		{
			textInput.Select();
			textInput.ActivateInputField();
			return;
		}
		noc = VirtualKeyboard.hpa(textInput.text);
		noc.nqn += delegate(VirtualKeyboard a, string b)
		{
			textInput.text = b;
		};
		noc.nqo += delegate
		{
			hjm();
		};
		this.gvx(delegate
		{
			noc.Open();
		});
	}

	[CompilerGenerated]
	private void hjr(VirtualKeyboard a, string b)
	{
		textInput.text = b;
	}

	[CompilerGenerated]
	private void hjs(VirtualKeyboard a)
	{
		hjm();
	}

	[CompilerGenerated]
	private void hjt()
	{
		noc.Open();
	}
}
