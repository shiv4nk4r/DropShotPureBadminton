using System.Collections;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class PaginatedGridLayout : GridLayoutGroup
{
	[NotObfuscatedCause("Class: Because of the deactivation of the 'Obfuscate delegate classes' settings.")]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	[NotObfuscatedCause("Namespace: Because of the deactivation of the 'Obfuscate delegate classes' settings.")]
	public delegate void OnSelectedItemChanged(int selectedId);

	private int noj;

	private int nok;

	public int noh { get; private set; }

	public int noi { get; private set; }

	public int pwr => noh * noi;

	public int pws => Mathf.CeilToInt(base.transform.childCount / pwr);

	public int pwt
	{
		get
		{
			return noj;
		}
		set
		{
			if (value != noj)
			{
				noj = value;
				hkm();
			}
		}
	}

	public int pwu
	{
		get
		{
			return nok;
		}
		set
		{
			if (nok != value)
			{
				nok = value;
				if (pwr > 0)
				{
					pwt = Mathf.FloorToInt(nok / pwr);
				}
				EventSystem.current.SetSelectedGameObject(base.transform.GetChild(nok).gameObject);
				this.nol?.Invoke(nok);
			}
		}
	}

	public event OnSelectedItemChanged nol;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		qe.muw += hkl;
		StartCoroutine(hkk());
	}

	public IEnumerator hkk()
	{
		yield return new WaitForEndOfFrame();
		CalculateLayoutInputHorizontal();
		pwt = Mathf.FloorToInt(nok / pwr);
		hkm();
		if (base.transform.childCount > 0)
		{
			EventSystem.current.SetSelectedGameObject(base.transform.GetChild(nok).gameObject);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		qe.muw -= hkl;
	}

	private void hkl(MoveDirection a, InputAction.CallbackContext b)
	{
		if (EventSystem.current.currentSelectedGameObject.transform.parent != base.transform)
		{
			return;
		}
		AudioManager.PlayMenuChange();
		int num = (nok - pwr * pwt) % noi;
		int num2 = nok;
		switch (a)
		{
		case MoveDirection.Left:
			num2 = ((nok == 0) ? (base.transform.childCount - 1) : (nok - 1));
			break;
		case MoveDirection.Right:
			num2 = ((nok != base.transform.childCount - 1) ? (nok + 1) : 0);
			break;
		case MoveDirection.Up:
			if (nok < noi)
			{
				num2 = base.transform.childCount - base.transform.childCount % noi + num;
				if (num2 >= base.transform.childCount)
				{
					num2 -= noi;
				}
			}
			else
			{
				num2 = nok - noi;
			}
			break;
		case MoveDirection.Down:
			num2 += noi;
			if (num2 >= base.transform.childCount)
			{
				num2 = num;
			}
			break;
		}
		pwu = num2;
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void CalculateLayoutInputHorizontal()
	{
		base.CalculateLayoutInputHorizontal();
		float width = base.rectTransform.rect.width;
		float height = base.rectTransform.rect.height;
		noi = Mathf.FloorToInt((width - (float)base.padding.left - (float)base.padding.right + m_Spacing.y) / (base.cellSize.x + m_Spacing.x));
		noh = Mathf.FloorToInt((height - (float)base.padding.top - (float)base.padding.bottom + m_Spacing.y) / (base.cellSize.y + m_Spacing.y));
	}

	public void hkm()
	{
		int num = pwt * pwr;
		for (int i = 0; i < base.transform.childCount; i++)
		{
			base.transform.GetChild(i).gameObject.SetActive(i >= num && i < num + pwr);
		}
	}

	public int hkn(int a, int b)
	{
		return pwr * pwt + a * noi + b;
	}

	public (int, int) hko(int a)
	{
		return (Mathf.FloorToInt(a / noi), a % noi);
	}
}
