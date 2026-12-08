using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class CompetitionParticipantName : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject CharacterAContainer;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image CharacterAImage;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI CharacterAText;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject CharacterBContainer;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image CharacterBImage;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI CharacterBText;

	public static GameObject pus => Resources.Load<GameObject>("UI/CompetitionParticipantName");

	public void hck(TournamentParticipant a)
	{
		hcm(a.pru.country, a.pru.pna, a.prv?.country, a.prv?.pna);
	}

	public void hcl(string a, string b)
	{
		hcm(a, b, null, null);
	}

	public void hcm(string a, string b, string c, string d)
	{
		bool flag = c != null && d != null;
		CharacterAContainer.GetComponent<RectTransform>().anchorMin = new Vector2(0f, flag ? 0.5f : 0f);
		CharacterBContainer.SetActive(flag);
		CharacterAText.text = b;
		CharacterAImage.sprite = Countries.fxx(a);
		CharacterAImage.enabled = CharacterAImage.sprite != null;
		if (flag)
		{
			CharacterBText.text = d;
			CharacterBImage.sprite = Countries.fxx(c);
		}
	}

	public void hcn(float a)
	{
		CharacterAImage.GetComponent<RectTransform>().sizeDelta = new Vector2(a * 1.5f, a);
		CharacterAImage.GetComponent<LayoutElement>().minWidth = a * 1.5f;
		CharacterAText.fontSize = a;
		CharacterBImage.GetComponent<RectTransform>().sizeDelta = new Vector2(a * 1.5f, a);
		CharacterBImage.GetComponent<LayoutElement>().minWidth = a * 1.5f;
		CharacterBText.fontSize = a;
	}

	public void hco(Color a)
	{
		CharacterAText.color = a;
		CharacterBText.color = a;
	}

	public static void hcp(GameObject a, vp b, int c, bool d, Table e)
	{
		GameObject obj = Object.Instantiate(pus, a.transform);
		CompetitionParticipantName component = obj.GetComponent<CompetitionParticipantName>();
		e.hmd(component.CharacterAText, b, d);
		e.hmd(component.CharacterBText, b, d);
		component.hcn(e.BodyFontSize);
		component.hcm((string)b.npi["Country1"], (string)b.npi["Name1"], (string)b.npi["Country2"], (string)b.npi["Name2"]);
		obj.GetComponent<RectTransform>().gvi(0f, 10f);
	}
}
