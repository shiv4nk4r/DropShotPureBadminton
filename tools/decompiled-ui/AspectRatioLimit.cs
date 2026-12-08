using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class AspectRatioLimit : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float targetAspect = 1.7777778f;

	private RectTransform nio;

	private Canvas nip;

	private float niq = -1f;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		nio = GetComponent<RectTransform>();
		nip = GetComponentInParent<Canvas>();
		gyv();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnRectTransformDimensionsChange()
	{
		if (nip != null && nio != null)
		{
			gyv();
		}
	}

	private void gyv()
	{
		if ((float)Screen.width / (float)Screen.height > targetAspect)
		{
			float num = (float)Screen.height * targetAspect;
			float num2 = ((float)Screen.width - num) / 2f;
			float scaleFactor = nip.scaleFactor;
			float num3 = num2 / scaleFactor;
			if (Mathf.Abs(num3 - niq) > 0.5f)
			{
				niq = num3;
				nio.anchorMin = new Vector2(0f, 0f);
				nio.anchorMax = new Vector2(1f, 1f);
				nio.offsetMin = new Vector2(num3, 0f);
				nio.offsetMax = new Vector2(0f - num3, 0f);
			}
		}
		else if (niq != 0f)
		{
			niq = 0f;
			nio.anchorMin = new Vector2(0f, 0f);
			nio.anchorMax = new Vector2(1f, 1f);
			nio.offsetMin = Vector2.zero;
			nio.offsetMax = Vector2.zero;
		}
	}
}
