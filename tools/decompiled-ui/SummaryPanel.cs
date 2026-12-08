using System;
using System.Collections;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class SummaryPanel : AnimatedPanel
{
	private qq now;

	private Coroutine nox;

	private int? noy;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private ButtonIndication TabLeftButtonIndication;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private ButtonIndication TabRightButtonIndication;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private ButtonIndication ContinueButtonIndication;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private ButtonIndication ReportButtonIndication;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TextMeshProUGUI NextSetTimerText;

	private int noz = -1;

	public int? pxa
	{
		get
		{
			return noy;
		}
		set
		{
			noy = value;
			if (noy.HasValue)
			{
				ContinueButtonIndication.gameObject.SetActive(value: false);
				NextSetTimerText.gameObject.SetActive(value: true);
				NextSetTimerText.text = this.gvr("Match", "NextSetIn", noy);
				if (base.gameObject.activeInHierarchy)
				{
					hlq();
				}
			}
			else
			{
				ContinueButtonIndication.gameObject.SetActive(value: true);
				NextSetTimerText.gameObject.SetActive(value: false);
				if (nox != null)
				{
					StopCoroutine(nox);
					nox = null;
				}
			}
		}
	}

	public bool pxb
	{
		get
		{
			if (ReportButtonIndication != null)
			{
				return ReportButtonIndication.gameObject.activeSelf;
			}
			return false;
		}
		set
		{
			if (ReportButtonIndication != null)
			{
				ReportButtonIndication.gameObject.SetActive(value);
			}
		}
	}

	private int pxc
	{
		get
		{
			return noz;
		}
		set
		{
			if (value >= 0 && value < now?.mwx.Count)
			{
				noz = value;
				hlp();
			}
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		qe.pox.pnx.performed += hll;
		qe.pox.pny.performed += hlm;
		if (noy.HasValue)
		{
			hlq();
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		qe.pox.pnx.performed -= hll;
		qe.pox.pny.performed -= hlm;
	}

	private void hll(InputAction.CallbackContext a)
	{
		if (pxc == 0)
		{
			pxc = now.mwx.Count - 1;
		}
		else
		{
			pxc--;
		}
	}

	private void hlm(InputAction.CallbackContext a)
	{
		if (pxc == now.mwx.Count - 1)
		{
			pxc = 0;
		}
		else
		{
			pxc++;
		}
	}

	public void hln(qq a)
	{
		now = a;
		pxc = now.mwx.Count - 1;
		TabLeftButtonIndication.gameObject.SetActive(now.mwx.Count > 1);
		TabRightButtonIndication.gameObject.SetActive(now.mwx.Count > 1);
		hlo();
	}

	public void hlo()
	{
		Transform transform = base.transform.Find("Sets").transform;
		transform.GetChild(0).gameObject.SetActive(now.mwx.Count > 0);
		transform.GetChild(1).gameObject.SetActive(now.mwx.Count > 1);
		transform.GetChild(2).gameObject.SetActive(now.mwx.Count > 2);
		for (int i = 0; i < now.mwx.Count; i++)
		{
			transform.GetChild(i).GetChild(1).GetComponent<TextMeshProUGUI>()
				.text = hls(now.mwx[i]);
		}
	}

	public void hlp()
	{
		Transform transform = base.transform.Find("Sets").transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).GetComponent<Image>().enabled = i == pxc;
		}
		ra ra2 = ((now.mwx.Count > noz) ? now.mwx[noz] : null);
		Transform transform2 = base.transform.Find("GlobalStats").transform;
		transform2.GetChild(0).GetComponent<TextMeshProUGUI>().text = ra2.pqb.ToString();
		transform2.GetChild(1).GetComponent<TextMeshProUGUI>().text = this.gvr("SummaryPanel", "XMinutes", Mathf.Round(ra2.mxj / 60f));
		transform2.GetChild(2).GetComponent<TextMeshProUGUI>().text = ra2.pqc.ToString();
		Func<MatchSettings.TeamSettings, string> func = (MatchSettings.TeamSettings a) => (a.PlayerB?.CharacterInfo == null) ? a.PlayerA.CharacterInfo.lastName : (a.PlayerA.CharacterInfo.lastName + "\n" + a.PlayerB.CharacterInfo.lastName);
		Transform obj = base.transform.Find("Players").transform;
		obj.GetChild(0).GetComponent<TextMeshProUGUI>().text = func(now.mww.TeamA);
		obj.GetChild(1).GetComponent<TextMeshProUGUI>().text = hls(ra2);
		obj.GetChild(2).GetComponent<TextMeshProUGUI>().text = func(now.mww.TeamB);
		Transform obj2 = base.transform.Find("BadServe").transform;
		obj2.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"{ra2.ggj(a: true)}";
		obj2.GetChild(2).GetComponent<TextMeshProUGUI>().text = $"{ra2.ggj(a: false)}";
		Transform obj3 = base.transform.Find("ShuttleOut").transform;
		obj3.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"{ra2.ggk(a: true)}";
		obj3.GetChild(2).GetComponent<TextMeshProUGUI>().text = $"{ra2.ggk(a: false)}";
		Transform obj4 = base.transform.Find("ShuttleInNet").transform;
		obj4.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"{ra2.ggl(a: true)}";
		obj4.GetChild(2).GetComponent<TextMeshProUGUI>().text = $"{ra2.ggl(a: false)}";
		Transform transform3 = base.transform.Find("Distance").transform;
		transform3.GetChild(0).GetComponent<TextMeshProUGUI>().text = this.gvr("SummaryPanel", "XMeters", ra2.ggm(a: true));
		transform3.GetChild(2).GetComponent<TextMeshProUGUI>().text = this.gvr("SummaryPanel", "XMeters", ra2.ggm(a: false));
	}

	private void hlq()
	{
		if (noy.HasValue)
		{
			if (nox != null)
			{
				StopCoroutine(nox);
			}
			nox = StartCoroutine(hlr(noy.Value));
		}
	}

	private IEnumerator hlr(int a)
	{
		for (int num = a; num > 0; num--)
		{
			NextSetTimerText.text = this.gvr("Match", "NextSetIn", num);
			yield return this.gvs(1f);
		}
		NextSetTimerText.text = this.gvr("Match", "NextSetIn", 0);
	}

	private string hls(ra a)
	{
		if (!a.ppz)
		{
			return $"{a.ppx} - <color=#8bc34a>{a.ppy}</color>";
		}
		return $"<color=#8bc34a>{a.ppx}</color> - {a.ppy}";
	}
}
