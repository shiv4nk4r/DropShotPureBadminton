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
public class TournamentLoadMenuManager : AnimatedPanel
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GridLayoutGroup Grid;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public ButtonIndication DeleteButtonIndication;

	private Dictionary<string, GameObject> omp = new Dictionary<string, GameObject>();

	private Transform qct => Grid.transform.GetChild(0);

	public string qcu => omp.FirstOrDefault((KeyValuePair<string, GameObject> a) => a.Value == EventSystem.current.currentSelectedGameObject).Key;

	public void jkj(Dictionary<string, rx> a)
	{
		foreach (KeyValuePair<string, GameObject> item in omp)
		{
			Object.Destroy(item.Value);
		}
		qct.GetChild(0).GetComponent<TextMeshProUGUI>().text = "<size=200%><b>+</b></size>\r\n<size=80%><alpha=#cc>" + tp.grz("Global", "New") + "</size>";
		omp.Clear();
		foreach (KeyValuePair<string, rx> item2 in a.OrderByDescending((KeyValuePair<string, rx> keyValuePair) => keyValuePair.Value.moe))
		{
			GameObject gameObject = Object.Instantiate(Grid.transform.GetChild(0).gameObject, Grid.transform);
			gameObject.name = $"{item2.Value.nbk} - {item2.Value.moe}";
			gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = string.Format("<b>{0}</b>\r\n\r\n<size=80%><alpha=#cc>{1}</size>", this.gvr("List_TournamentType", item2.Value.nbk), item2.Value.moe);
			omp.Add(item2.Key, gameObject);
		}
		EventSystem.current.SetSelectedGameObject(qct.gameObject);
		DeleteButtonIndication.gameObject.SetActive(value: false);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		qe.muw += jkk;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		qe.muw -= jkk;
	}

	private void jkk(MoveDirection a, InputAction.CallbackContext b)
	{
		this.gvt(0.1f, delegate
		{
			DeleteButtonIndication.gameObject.SetActive(EventSystem.current.currentSelectedGameObject != qct.gameObject);
		});
	}

	[CompilerGenerated]
	private void jkl()
	{
		DeleteButtonIndication.gameObject.SetActive(EventSystem.current.currentSelectedGameObject != qct.gameObject);
	}
}
