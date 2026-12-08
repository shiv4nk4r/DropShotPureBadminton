using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
public class vp
{
	public Dictionary<string, object> npi;

	public float? npj;

	public Color? npk;

	public Color? npl;

	public float? npm;

	public FontStyles? npn;

	public Action<GameObject, vp, int, bool, Table> npo;

	public vp()
	{
	}

	public vp(Dictionary<string, object> a)
	{
		npi = a;
	}

	public vp(Action<GameObject, vp, int, bool, Table> a)
	{
		npo = a;
	}
}
