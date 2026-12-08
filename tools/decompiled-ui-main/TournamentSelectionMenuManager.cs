using System.Collections.Generic;
using System.Linq;
using OPS.Obfuscator.Attribute;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class TournamentSelectionMenuManager : AnimatedPanel
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager seriesSelect;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager tournamentSelect;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image stadiumImage;

	public List<sv> omq { get; set; }

	public int qcv
	{
		get
		{
			return (int)rg.pqf;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			rg.pqf = (TournamentSeries)value;
			jkt();
			jku();
		}
	}

	public int qcw
	{
		get
		{
			return omq.FindIndex((sv a) => a.Id == rg.pqg);
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			rg.pqg = omq[value].Id;
			jku();
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected void Start()
	{
		seriesSelect.pvp = qcv;
		jkt();
		tournamentSelect.pvp = qcw;
		jku();
	}

	private void jkt()
	{
		omq = tg.psh.Where((sv a) => a.Series == rg.pqf).ToList();
		tournamentSelect.Options = omq.Select((sv a) => a.Id).ToList();
		qcw = 0;
		tournamentSelect.pvp = 0;
	}

	private void jku()
	{
		stadiumImage.sprite = tg.gri(rg.pqg).gqq();
	}
}
