using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.InputSystem;

[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class TabsManager : MonoBehaviour
{
	[NotObfuscatedCause("Class: Because of the deactivation of the 'Obfuscate delegate classes' settings.")]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	[NotObfuscatedCause("Namespace: Because of the deactivation of the 'Obfuscate delegate classes' settings.")]
	public delegate void OnTabChanged(int tabIndex);

	[Serializable]
	[NotObfuscatedCause("Class: Because of the deactivation of the 'Obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	[NotObfuscatedCause("Namespace: Because of the deactivation of the 'Obfuscate serializable classes' settings.")]
	public class Tab
	{
		[NotObfuscatedCause("Because of the deactivated 'Obfuscate serializable classes' setting.")]
		public GameObject Header;

		[NotObfuscatedCause("Because of the deactivated 'Obfuscate serializable classes' setting.")]
		public GameObject Content;

		[NotObfuscatedCause("Because of the deactivated 'Obfuscate serializable classes' setting.")]
		public bool Disabled;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int DefaultSelectedTabIndex;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<Tab> Tabs;

	private int npq = -1;

	public int pxe
	{
		get
		{
			return npq;
		}
		set
		{
			int num = value.guf(0, Tabs.Count - 1);
			if (num != npq)
			{
				npq = num;
				hmo();
				this.npp?.Invoke(npq);
			}
		}
	}

	public event OnTabChanged npp;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (npq == -1)
		{
			npq = DefaultSelectedTabIndex;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		qe.pox.pnx.performed += hmm;
		qe.pox.pny.performed += hmn;
		hmo(a: false);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		qe.pox.pnx.performed -= hmm;
		qe.pox.pny.performed -= hmn;
	}

	private void hmm(InputAction.CallbackContext a)
	{
		if (this.gvq() && Tabs.Count((Tab tab) => !tab.Disabled) >= 2)
		{
			AudioManager.fjj();
			Func<int, int> func = (int num2) => (num2 <= 0) ? (Tabs.Count - 1) : (num2 - 1);
			int num = npq;
			do
			{
				num = func(num);
			}
			while (Tabs[num].Disabled);
			pxe = num;
		}
	}

	private void hmn(InputAction.CallbackContext a)
	{
		if (this.gvq() && Tabs.Count((Tab tab) => !tab.Disabled) >= 2)
		{
			AudioManager.fjj();
			Func<int, int> func = (int num2) => (num2 < Tabs.Count - 1) ? (num2 + 1) : 0;
			int num = npq;
			do
			{
				num = func(num);
			}
			while (Tabs[num].Disabled);
			pxe = num;
		}
	}

	private void hmo(bool a = true)
	{
		for (int i = 0; i < Tabs.Count; i++)
		{
			Tabs[i].Header.SetActive(!Tabs[i].Disabled);
		}
		if (Tabs.Count((Tab tab) => !tab.Disabled) == 0)
		{
			return;
		}
		while (Tabs[pxe].Disabled)
		{
			if (pxe >= Tabs.Count - 1)
			{
				npq = 0;
			}
			else
			{
				npq++;
			}
		}
		List<GameObject> list = new List<GameObject>();
		List<GameObject> list2 = new List<GameObject>();
		for (int num = 0; num < Tabs.Count; num++)
		{
			bool num2 = num == pxe;
			GameObject content = Tabs[num].Content;
			AnimatedPanel component = content.GetComponent<AnimatedPanel>();
			if (num2 && ((object)component == null || !component.ptr))
			{
				list.Add(content);
			}
			if (!num2 && ((object)component == null || component.ptr))
			{
				list2.Add(content);
			}
		}
		foreach (GameObject item in list2)
		{
			AnimatedPanel component2 = item.GetComponent<AnimatedPanel>();
			if ((bool)component2)
			{
				if (a)
				{
					component2.FadeOut();
				}
				else
				{
					component2.gyq();
				}
			}
			else
			{
				item.SetActive(value: false);
			}
		}
		foreach (GameObject item2 in list)
		{
			AnimatedPanel component3 = item2.GetComponent<AnimatedPanel>();
			if ((bool)component3)
			{
				if (a)
				{
					component3.FadeIn();
				}
				else
				{
					component3.gyp();
				}
			}
			else
			{
				item2.SetActive(value: true);
			}
		}
	}

	[CompilerGenerated]
	private int hmp(int a)
	{
		if (a <= 0)
		{
			return Tabs.Count - 1;
		}
		return a - 1;
	}

	[CompilerGenerated]
	private int hmq(int a)
	{
		if (a >= Tabs.Count - 1)
		{
			return 0;
		}
		return a + 1;
	}
}
