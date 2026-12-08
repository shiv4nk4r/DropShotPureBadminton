using System;
using System.Collections;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class CustomGridLayout : LayoutGroup
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 CellSize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int MinSpacing;

	public int nkv { get; private set; }

	public int nkw { get; private set; }

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		StartCoroutine(hdg());
	}

	public IEnumerator hdg()
	{
		yield return new WaitForEndOfFrame();
		CalculateLayoutInputHorizontal();
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void CalculateLayoutInputHorizontal()
	{
		base.CalculateLayoutInputHorizontal();
		float width = base.rectTransform.rect.width;
		_ = base.rectTransform.rect.height;
		nkw = Mathf.FloorToInt((width - (float)MinSpacing) / (CellSize.x + (float)MinSpacing));
		nkv = Mathf.CeilToInt((float)base.transform.childCount / (float)nkw);
		int num = 0;
		int num2 = 0;
		float num3 = (width - CellSize.x * (float)nkw) / (float)(nkw + 1);
		for (int i = 0; i < base.rectChildren.Count; i++)
		{
			num2 = i / nkw;
			num = i % nkw;
			RectTransform rect = base.rectChildren[i];
			float pos = num3 + (CellSize.x + num3) * (float)num;
			float pos2 = num3 + (CellSize.y + num3) * (float)num2;
			SetChildAlongAxis(rect, 0, pos, CellSize.x);
			SetChildAlongAxis(rect, 1, pos2, CellSize.y);
		}
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void CalculateLayoutInputVertical()
	{
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void SetLayoutHorizontal()
	{
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void SetLayoutVertical()
	{
	}

	public int hdh(int a, MoveDirection b)
	{
		var (num, num2) = hdj(a);
		switch (b)
		{
		case MoveDirection.Left:
			if (num2 != 0)
			{
				return a - 1;
			}
			return Math.Min(a + nkw - 1, base.transform.childCount - 1);
		case MoveDirection.Right:
			if (num2 != nkw - 1 && a < base.transform.childCount - 1)
			{
				return a + 1;
			}
			return Math.Max(0, a - nkw + 1);
		case MoveDirection.Up:
			if (num != 0)
			{
				return a - nkw;
			}
			if (base.transform.childCount <= hdi(nkv - 1, num2))
			{
				return hdi(nkv - 2, num2);
			}
			return hdi(nkv - 1, num2);
		case MoveDirection.Down:
			if (a + nkw < base.transform.childCount)
			{
				return a + nkw;
			}
			return hdi(0, num2);
		default:
			return 0;
		}
	}

	public int hdi(int a, int b)
	{
		return a * nkw + b;
	}

	public (int, int) hdj(int a)
	{
		return (Mathf.FloorToInt(a / nkw), a % nkw);
	}
}
