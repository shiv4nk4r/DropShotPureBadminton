using System.Collections.Generic;
using System.Linq;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class StatsAssignmentPanel : AnimatedPanel
{
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager speedSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager powerSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager precisionSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager defenseSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager staminaSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TextMeshProUGUI remainingPointsLabel;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CharacterStats Stats;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int BuildBudget;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int BuildStatCap;

	private Dictionary<LeftRightSelectManager, CharacterStatsType> nop;

	private bool noq;

	public int pwv
	{
		get
		{
			if (Stats != null)
			{
				return Mathf.RoundToInt(Stats.defense + Stats.power + Stats.precision + Stats.speed + Stats.stamina - 250f);
			}
			return 0;
		}
	}

	public int pww => BuildBudget - pwv;

	private static int pwx => Mathf.RoundToInt(50f);

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void Awake()
	{
		base.Awake();
		nop = new Dictionary<LeftRightSelectManager, CharacterStatsType>
		{
			{
				speedSelect,
				CharacterStatsType.Speed
			},
			{
				powerSelect,
				CharacterStatsType.Power
			},
			{
				precisionSelect,
				CharacterStatsType.Precision
			},
			{
				defenseSelect,
				CharacterStatsType.Defense
			},
			{
				staminaSelect,
				CharacterStatsType.Stamina
			}
		};
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		if (Stats == null)
		{
			Stats = CharacterStats.pnd;
		}
		List<string> list = (from a in Enumerable.Range(pwx, Mathf.Max(BuildStatCap + 1, 1))
			select a.ToString()).ToList();
		foreach (KeyValuePair<LeftRightSelectManager, CharacterStatsType> item in nop)
		{
			item.Key.Options = list;
			int num = Mathf.Clamp(hky(Stats.fuf(item.Value)), 0, list.Count - 1);
			item.Key.pvp = num;
			hkx(item.Value, pwx + num);
		}
		hkz();
		speedSelect.nlw += hkw;
		powerSelect.nlw += hkw;
		precisionSelect.nlw += hkw;
		defenseSelect.nlw += hkw;
		staminaSelect.nlw += hkw;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		speedSelect.nlw -= hkw;
		powerSelect.nlw -= hkw;
		precisionSelect.nlw -= hkw;
		defenseSelect.nlw -= hkw;
		staminaSelect.nlw -= hkw;
	}

	public void hkv()
	{
		Stats = CharacterStats.pnd;
		foreach (KeyValuePair<LeftRightSelectManager, CharacterStatsType> item in nop)
		{
			item.Key.pvp = 0;
		}
		hkz();
	}

	private void hkw(LeftRightSelectManager a, int b)
	{
		if (!noq)
		{
			CharacterStatsType a2 = nop[a];
			float num = Stats.fuf(a2);
			int num2 = pwx + b;
			if ((float)num2 - num > (float)pww)
			{
				AudioManager.fjl();
				noq = true;
				a.pvp = hky(num);
				noq = false;
			}
			else
			{
				hkx(a2, num2);
				hkz();
			}
		}
	}

	private void hkx(CharacterStatsType a, float b)
	{
		Stats.fug(a, b - Stats.fuf(a));
	}

	private static int hky(float a)
	{
		return Mathf.RoundToInt(a) - pwx;
	}

	private void hkz()
	{
		if (remainingPointsLabel != null)
		{
			remainingPointsLabel.text = pww.ToString();
		}
	}
}
