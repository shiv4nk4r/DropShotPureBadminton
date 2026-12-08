using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class SettingsMenuManager : AnimatedPanel
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager localeSelection;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSliderManager volumeSelection;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager qualitySelection;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager resolutionSelection;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager fullscreenSelection;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LeftRightSelectManager fpsCapSelection;

	private float omj;

	private int omk;

	private Resolution oml;

	private bool omm;

	private int omn;

	private int[] omo = new int[9] { -2, 30, 60, 90, 120, 144, 165, 240, -1 };

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		localeSelection.Options = LocalizationSettings.AvailableLocales.Locales.Select((Locale a) => a.Identifier.Code).ToList();
		localeSelection.pvp = LocalizationSettings.AvailableLocales.Locales.IndexOf(LocalizationSettings.SelectedLocale);
		volumeSelection.pvq = (omj = rg.pqx);
		qualitySelection.pvp = (omk = QualitySettings.GetQualityLevel());
		oml = new Resolution
		{
			width = Screen.width,
			height = Screen.height
		};
		resolutionSelection.Options = Screen.resolutions.Select((Resolution a) => $"{a.width} x {a.height}").ToList();
		int num = Screen.resolutions.ToList().FindIndex((Resolution a) => a.width == oml.width && a.height == oml.height);
		if (num == -1)
		{
			num = Screen.resolutions.Length - 1;
		}
		resolutionSelection.pvp = num;
		resolutionSelection.hfv();
		fullscreenSelection.pvp = (Screen.fullScreen ? 1 : 0);
		fpsCapSelection.Options = omo.Select((int a) => jjl(a)).ToList();
		fpsCapSelection.pvp = Array.FindIndex(omo, (int a) => a == rg.pqy);
	}

	public void jjj()
	{
		AudioManager.fjg();
	}

	public void jjk()
	{
		rg.pqx = omj;
		if (omk != QualitySettings.GetQualityLevel())
		{
			QualitySettings.SetQualityLevel(omk);
		}
		if (Screen.width != oml.width || Screen.height != oml.height || Screen.fullScreen != omm)
		{
			Screen.SetResolution(oml.width, oml.height, omm);
		}
		nb.fir(oml.height);
		rg.pqy = omn;
		RefreshRateManager.gjx();
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void SetLocale(int localeIndex)
	{
		rg.pqz = (LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localeIndex]).Identifier.Code;
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void SetVolume(float volume)
	{
		omj = volume;
		AudioManager.SetVolume(volume);
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void SetQuality(int qualityIndex)
	{
		omk = qualityIndex;
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void SetResolution(int resolutionIndex)
	{
		oml = Screen.resolutions[resolutionIndex];
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void SetFullscreen(int fullScreenIndex)
	{
		omm = fullScreenIndex == 1;
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void SetFpsCap(int fpsCapIndex)
	{
		omn = omo[fpsCapIndex];
	}

	public string jjl(int a)
	{
		return a switch
		{
			-2 => string.Format("{0} ({1})", this.gvr("Global", "Auto"), Math.Round(Screen.currentResolution.refreshRateRatio.value)), 
			-1 => this.gvr("MainMenu_Settings", "Unlimited"), 
			_ => a.ToString(), 
		};
	}

	[CompilerGenerated]
	private bool jjm(Resolution a)
	{
		if (a.width == oml.width)
		{
			return a.height == oml.height;
		}
		return false;
	}

	[CompilerGenerated]
	private string jjn(int a)
	{
		return jjl(a);
	}
}
