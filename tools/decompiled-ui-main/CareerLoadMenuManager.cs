using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class CareerLoadMenuManager : AnimatedPanel
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GridLayoutGroup Grid;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public ButtonIndication DeleteButtonIndication;

	private Dictionary<string, GameObject> okd = new Dictionary<string, GameObject>();

	private Transform qbq => Grid.transform.GetChild(0);

	public string qbr => okd.FirstOrDefault((KeyValuePair<string, GameObject> a) => a.Value == EventSystem.current.currentSelectedGameObject).Key;

	public void jdt(Dictionary<string, nc> a)
	{
		foreach (KeyValuePair<string, GameObject> item in okd)
		{
			Object.Destroy(item.Value);
		}
		okd.Clear();
		qbq.GetChild(0).GetComponent<TextMeshProUGUI>().text = "<size=200%><b>+</b></size>\r\n<size=80%><alpha=#cc>" + tp.grz("Global", "New") + "</size>";
		foreach (KeyValuePair<string, nc> item2 in a.OrderByDescending((KeyValuePair<string, nc> keyValuePair) => keyValuePair.Value.moe))
		{
			GameObject gameObject = Object.Instantiate(Grid.transform.GetChild(0).gameObject, Grid.transform);
			gameObject.name = $"{item2.Value.mod} - {item2.Value.moe}";
			gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"<b>{item2.Value.mod}</b>\r\n\r\n<size=80%><alpha=#cc>{item2.Value.moe}</size>";
			okd.Add(item2.Key, gameObject);
		}
		EventSystem.current.SetSelectedGameObject(qbq.gameObject);
		DeleteButtonIndication.gameObject.SetActive(value: false);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		qe.muw += jdu;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		qe.muw -= jdu;
	}

	private void jdu(MoveDirection a, InputAction.CallbackContext b)
	{
		this.gvt(0.1f, delegate
		{
			DeleteButtonIndication.gameObject.SetActive(EventSystem.current.currentSelectedGameObject != qbq.gameObject);
		});
	}

	[CompilerGenerated]
	private void jdv()
	{
		DeleteButtonIndication.gameObject.SetActive(EventSystem.current.currentSelectedGameObject != qbq.gameObject);
	}
}
