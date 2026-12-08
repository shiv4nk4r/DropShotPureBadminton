using System.Runtime.CompilerServices;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class FlyingText : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TMP_Text text;

	private Vector3 nla;

	private Vector2 nlb;

	private Camera nlc;

	private RectTransform nld;

	private Coroutine nle;

	public void hdr(string a, Color b, Camera c, Vector3 d, Vector2 e)
	{
		nlc = c;
		nla = d;
		nlb = e;
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		text.text = a;
		text.color = b;
		if (nld == null)
		{
			nld = GetComponent<RectTransform>();
		}
		Update();
		text.GetComponent<Animator>().Play("FlyingTextDisappear");
		if (nle != null)
		{
			StopCoroutine(nle);
		}
		nle = StartCoroutine(this.gvu(1f, delegate
		{
			base.gameObject.SetActive(value: false);
		}));
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Start()
	{
		nld = GetComponent<RectTransform>();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		_ = nla;
		Vector3 vector = nlc.WorldToScreenPoint(nla);
		nld.position = new Vector3(vector.x + nlb.x, vector.y + nlb.y, 0f);
	}

	[CompilerGenerated]
	private void hds()
	{
		base.gameObject.SetActive(value: false);
	}
}
