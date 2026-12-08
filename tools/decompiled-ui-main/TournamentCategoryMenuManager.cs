using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class TournamentCategoryMenuManager : AnimatedPanel
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button MenSingleButton;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button WomenSingleButton;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button MenDoubleButton;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button WomenDoubleButton;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button MixedDoubleButton;

	public TournamentCategory qcr
	{
		get
		{
			GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
			if (currentSelectedGameObject == MenSingleButton.gameObject)
			{
				return TournamentCategory.MenSingles;
			}
			if (currentSelectedGameObject == WomenSingleButton.gameObject)
			{
				return TournamentCategory.WomenSingles;
			}
			if (currentSelectedGameObject == MenDoubleButton.gameObject)
			{
				return TournamentCategory.MenDoubles;
			}
			if (currentSelectedGameObject == WomenDoubleButton.gameObject)
			{
				return TournamentCategory.WomenDoubles;
			}
			return TournamentCategory.MixedDoubles;
		}
	}

	private Button qcs => rg.pqh switch
	{
		TournamentCategory.MenSingles => MenSingleButton, 
		TournamentCategory.WomenSingles => WomenSingleButton, 
		TournamentCategory.MenDoubles => MenDoubleButton, 
		TournamentCategory.WomenDoubles => WomenDoubleButton, 
		TournamentCategory.MixedDoubles => MixedDoubleButton, 
		_ => throw new NotImplementedException(), 
	};

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		EventSystem.current.SetSelectedGameObject(qcs.gameObject);
	}

	public void jka()
	{
		rg.pqh = TournamentCategory.MenSingles;
	}

	public void jkb()
	{
		rg.pqh = TournamentCategory.MenDoubles;
	}

	public void jkc()
	{
		rg.pqh = TournamentCategory.WomenSingles;
	}

	public void jkd()
	{
		rg.pqh = TournamentCategory.WomenDoubles;
	}

	public void jke()
	{
		rg.pqh = TournamentCategory.MixedDoubles;
	}
}
