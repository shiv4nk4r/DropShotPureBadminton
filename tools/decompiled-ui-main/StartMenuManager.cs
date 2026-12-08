using System;
using System.Linq;
using OPS.Obfuscator.Attribute;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class StartMenuManager : AnimatedPanel
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LocalizedTextMeshPro titleText;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager stadiumSelect;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager winningSetsSelect;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager setPointsSelect;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager difficultySelect;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager gameSpeedSelect;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager placementAssistanceSelect;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager shuttleTrajectorySelect;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image stadiumImage;

	public int qck
	{
		get
		{
			int num = Array.IndexOf(rg.mzj, rg.pqe);
			if (num == -1)
			{
				rg.pqe = rg.mzj[0];
				return 0;
			}
			return num;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			rg.pqe = rg.mzj[value];
			jjx();
		}
	}

	public int qcl
	{
		get
		{
			return rg.pqi - 1;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			rg.pqi = value + 1;
		}
	}

	public int qcm
	{
		get
		{
			return Array.IndexOf(rg.mzi, rg.pqj);
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			rg.pqj = rg.mzi[value];
		}
	}

	public int qcn
	{
		get
		{
			return (int)rg.pqk;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			rg.pqk = (rg.DifficultyLevel)value;
		}
	}

	public int qco
	{
		get
		{
			return (int)rg.pql;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			rg.pql = (rg.GameSpeedLevel)value;
		}
	}

	public int qcp
	{
		get
		{
			return (int)rg.pqm;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			rg.pqm = (rg.PlacementAssistanceLevel)value;
		}
	}

	public int qcq
	{
		get
		{
			return (int)rg.pqn;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			rg.pqn = (rg.ShuttleTrajectoryOptions)value;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected void Start()
	{
		jjx();
		setPointsSelect.Options = rg.mzi.Select((int a) => a.ToString()).ToList();
		stadiumSelect.Options = rg.mzj.Select((string a) => a.ToString()).ToList();
		stadiumSelect.pvp = qck;
		winningSetsSelect.pvp = qcl;
		setPointsSelect.pvp = qcm;
		difficultySelect.pvp = qcn;
		gameSpeedSelect.pvp = qco;
		placementAssistanceSelect.pvp = qcp;
		shuttleTrajectorySelect.pvp = qcq;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		string text = "MatchSettings";
		if (rg.pqp == rg.PlayModes.Tournament)
		{
			text = "TournamentSettings";
		}
		if (rg.pqp == rg.PlayModes.Career)
		{
			text = "CareerSettings";
		}
		titleText.poz = new LocalizedString("MainMenu", text);
		stadiumSelect.transform.parent.gameObject.SetActive(rg.pqp == rg.PlayModes.Quick);
		stadiumImage.transform.parent.gameObject.SetActive(rg.pqp == rg.PlayModes.Quick);
		EventSystem.current.SetSelectedGameObject((rg.pqp == rg.PlayModes.Quick) ? stadiumSelect.gameObject : winningSetsSelect.gameObject);
	}

	private void jjx()
	{
		stadiumImage.sprite = rn.gke(rg.pqe);
	}
}
