using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public abstract class LeftRightInputManager : Selectable
{
	protected Button nls;

	protected Button nlt;

	protected abstract bool pvn { get; }

	protected abstract bool pvo { get; }

	protected abstract void hfl();

	protected abstract void hfm();

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void Awake()
	{
		base.Awake();
		nls = base.transform.Find("Left Arrow").GetComponent<Button>();
		nlt = base.transform.Find("Right Arrow").GetComponent<Button>();
		nls.onClick.AddListener(delegate
		{
			AudioManager.PlayMenuChange();
			hfl();
		});
		nlt.onClick.AddListener(delegate
		{
			AudioManager.PlayMenuChange();
			hfm();
		});
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		hfn();
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnPointerEnter(PointerEventData eventData)
	{
		AudioManager.PlayMenuChange();
		EventSystem.current.SetSelectedGameObject(base.gameObject);
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		hfn(true);
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnDeselect(BaseEventData eventData)
	{
		base.OnDeselect(eventData);
		hfn(false);
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public override void OnMove(AxisEventData eventData)
	{
		AudioManager.PlayMenuChange();
		if (eventData.moveDir == MoveDirection.Left)
		{
			hfl();
		}
		if (eventData.moveDir == MoveDirection.Right)
		{
			hfm();
		}
		if (eventData.moveDir == MoveDirection.Up)
		{
			EventSystem.current.SetSelectedGameObject(FindSelectableOnUp()?.gameObject);
		}
		if (eventData.moveDir == MoveDirection.Down)
		{
			EventSystem.current.SetSelectedGameObject(FindSelectableOnDown()?.gameObject);
		}
	}

	protected void hfn(bool? a = null)
	{
		if (!(nls == null) && !(nlt == null))
		{
			bool num = a ?? (EventSystem.current?.currentSelectedGameObject == base.gameObject);
			bool flag = num && !pvn;
			bool flag2 = num && !pvo;
			if (nls.gameObject.activeInHierarchy && !flag)
			{
				nls.gameObject.SetActive(value: false);
			}
			if (!nls.gameObject.activeInHierarchy && flag)
			{
				nls.gameObject.SetActive(value: true);
			}
			if (nlt.gameObject.activeInHierarchy && !flag2)
			{
				nlt.gameObject.SetActive(value: false);
			}
			if (!nlt.gameObject.activeInHierarchy && flag2)
			{
				nlt.gameObject.SetActive(value: true);
			}
		}
	}

	[CompilerGenerated]
	private void hfo()
	{
		AudioManager.PlayMenuChange();
		hfl();
	}

	[CompilerGenerated]
	private void hfp()
	{
		AudioManager.PlayMenuChange();
		hfm();
	}
}
