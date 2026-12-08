using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.UI;

[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
public class wh
{
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class wd
	{
		public bool? nqs;

		internal int hqc(ra a)
		{
			return a.ggk(nqs.Value);
		}

		internal int hqd(ra a)
		{
			return a.ggl(nqs.Value);
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class we
	{
		public object nqt;

		internal object hqe(PropertyInfo a)
		{
			return a.GetValue(nqt, null);
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class wf
	{
		public MatchSettings.PlayerSettings nqu;

		internal bool hqf(InputDevice a)
		{
			return a.deviceId == nqu.DeviceId;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class wg
	{
		public bool? nqv;

		internal int hqg(ra a)
		{
			return a.ggk(nqv.Value);
		}

		internal int hqh(ra a)
		{
			return a.ggl(nqv.Value);
		}
	}

	public static bool nqw { get; private set; }

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public static void Initialize()
	{
		if (nqw)
		{
			return;
		}
		nqw = true;
		InitializationOptions initializationOptions = new InitializationOptions();
		initializationOptions.SetOption("com.unity.services.core.environment-name", pl.pop);
		UnityServices.InitializeAsync(initializationOptions);
		switch (PlayerPrefs.GetInt("AllowAnalytics", -1))
		{
		case -1:
			SimpleModal.hiz(tp.grz("Global", "TrackingAgreement"), delegate
			{
				Debug.Log("Tracking Accepted");
				PlayerPrefs.SetInt("AllowAnalytics", 1);
			}, delegate
			{
				Debug.Log("Tracking Refused");
				PlayerPrefs.SetInt("AllowAnalytics", 0);
			});
			break;
		case 1:
			AnalyticsService.Instance.StartDataCollection();
			break;
		}
	}

	public static void hqk(string a)
	{
		if (nqw)
		{
			AnalyticsService.Instance.RecordEvent(a);
		}
	}

	public static void hql(string a, object b)
	{
		Dictionary<string, object> b2 = b.GetType().GetProperties().ToDictionary((PropertyInfo propertyInfo) => propertyInfo.Name, (PropertyInfo propertyInfo) => propertyInfo.GetValue(b, null));
		hqm(a, b2);
	}

	public static void hqm(string a, Dictionary<string, object> b)
	{
		CustomEvent customEvent = new CustomEvent(a);
		foreach (var (key, obj2) in b)
		{
			if (obj2 != null)
			{
				customEvent[key] = obj2;
			}
		}
		if (nqw)
		{
			AnalyticsService.Instance.RecordEvent(customEvent);
		}
	}

	public static void hqn(string a, Dictionary<string, object> b = null)
	{
		try
		{
			Func<MatchSettings.PlayerSettings, string> func = delegate(MatchSettings.PlayerSettings nqu)
			{
				wf wf = new wf();
				wf.nqu = nqu;
				if (!wf.nqu.DeviceId.HasValue)
				{
					return (string)null;
				}
				InputDevice inputDevice = InputSystem.devices.FirstOrDefault(wf.hqf);
				if (inputDevice is Keyboard)
				{
					return "Keyboard";
				}
				return (inputDevice is Gamepad) ? "Gamepad" : inputDevice?.GetType()?.ToString();
			};
			MatchSettings current = MatchSettings.Current;
			if (b == null)
			{
				b = new Dictionary<string, object>();
			}
			hqm(a, b.Concat(new Dictionary<string, object>
			{
				{
					"StartedFrom",
					(Career.Current != null) ? "Career" : ((Tournament.Current != null) ? "Tournament" : "MainMenu")
				},
				{ "IsDouble", current.IsDouble },
				{
					"Stadium",
					current.Stadium.ToString()
				},
				{ "WinningSets", current.WinningSets },
				{ "SetPoints", current.SetPoints },
				{
					"Difficulty",
					current.Difficulty.ToString()
				},
				{
					"GameSpeed",
					current.GameSpeed.ToString()
				},
				{
					"PlacementAssistance",
					current.PlacementAssistance.ToString()
				},
				{
					"ShuttleTrajectory",
					current.ShuttleTrajectory.ToString()
				},
				{
					"PlayersCount",
					current.ppk.Count((MatchSettings.PlayerSettings playerSettings) => playerSettings.DeviceId.HasValue)
				},
				{
					"TeamAPlayerADevice",
					func(current.TeamA.PlayerA)
				},
				{
					"TeamAPlayerACharacter",
					current.TeamA.PlayerA.CharacterInfo?.id
				},
				{
					"TeamAPlayerBDevice",
					func(current.TeamA.PlayerB)
				},
				{
					"TeamAPlayerBCharacter",
					current.TeamA.PlayerB.CharacterInfo?.id
				},
				{
					"TeamBPlayerADevice",
					func(current.TeamB.PlayerA)
				},
				{
					"TeamBPlayerACharacter",
					current.TeamB.PlayerA.CharacterInfo?.id
				},
				{
					"TeamBPlayerBDevice",
					func(current.TeamB.PlayerB)
				},
				{
					"TeamBPlayerBCharacter",
					current.TeamB.PlayerB.CharacterInfo?.id
				}
			}).ToDictionary((KeyValuePair<string, object> keyValuePair) => keyValuePair.Key, (KeyValuePair<string, object> keyValuePair) => keyValuePair.Value));
		}
		catch
		{
			hqk(a);
		}
	}

	public static void hqo(MatchSettings a, qq b)
	{
		try
		{
			IEnumerable<MatchSettings.PlayerSettings> source = a.ppk.Where((MatchSettings.PlayerSettings playerSettings) => playerSettings.PlayerId.HasValue);
			bool? nqv = (source.All((MatchSettings.PlayerSettings playerSettings) => MatchSettings.gdf(playerSettings.Position)) ? new bool?(true) : (source.All((MatchSettings.PlayerSettings playerSettings) => !MatchSettings.gdf(playerSettings.Position)) ? new bool?(false) : ((bool?)null)));
			qv qv = (a.ppn ? qq.mwv.Recap.gfo(a.ppk.First()) : null);
			hqn("EndMatch", new Dictionary<string, object>
			{
				{
					"Scores",
					string.Join(" | ", qq.mwv.mwx.Select((ra ra) => $"{ra.ppx}-{ra.ppy}"))
				},
				{
					"Win",
					(!nqv.HasValue) ? ((bool?)null) : (nqv ^ qq.mwv.Recap.ppu)
				},
				{
					"ScoreBalance",
					a.ppn ? ((object)(qq.mwv.mwx.Sum((ra ra) => ra.ppx - ra.ppy) * (nqv.Value ? 1 : (-1)))) : null
				},
				{
					"AverageShotsPerRally",
					qq.mwv.Recap.AverageRallyLength
				},
				{
					"PercentShotsOut",
					a.ppn ? ((object)Mathf.RoundToInt(qq.mwv.mwx.Sum((ra ra) => ra.ggk(nqv.Value)) * 100 / qq.mwv.mwx.Sum((ra ra) => ra.mxh.Count))) : null
				},
				{
					"PercentShotsNet",
					a.ppn ? ((object)Mathf.RoundToInt(qq.mwv.mwx.Sum((ra ra) => ra.ggl(nqv.Value)) * 100 / qq.mwv.mwx.Sum((ra ra) => ra.mxh.Count))) : null
				},
				{
					"TotalDistance",
					qv?.TotalDistance
				},
				{
					"PercentTimeAggressive",
					qv?.PercentTimeAggressive
				},
				{
					"PercentClearShots",
					(qv != null) ? ((object)(qv.TotalClear * 100 / qv.ppw)) : null
				},
				{
					"PercentDropShots",
					(qv != null) ? ((object)(qv.TotalDrop * 100 / qv.ppw)) : null
				},
				{
					"PercentSmashShots",
					(qv != null) ? ((object)(qv.TotalSmash * 100 / qv.ppw)) : null
				},
				{
					"PercentMidcourtShots",
					(qv != null) ? ((object)(qv.TotalMidcourt * 100 / qv.ppw)) : null
				}
			});
		}
		catch (Exception)
		{
			hqk("EndMatch");
			Debug.LogError("Fail to send end match tracking");
		}
	}

	public static void hqp(MatchSettings a, qq b)
	{
		try
		{
			IEnumerable<MatchSettings.PlayerSettings> source = a.ppk.Where((MatchSettings.PlayerSettings playerSettings) => playerSettings.PlayerId.HasValue);
			bool? nqs = (source.All((MatchSettings.PlayerSettings playerSettings) => MatchSettings.gdf(playerSettings.Position)) ? new bool?(true) : (source.All((MatchSettings.PlayerSettings playerSettings) => !MatchSettings.gdf(playerSettings.Position)) ? new bool?(false) : ((bool?)null)));
			qq.mwv.gfh();
			qv qv = (a.ppn ? qq.mwv.Recap.gfo(a.ppk.First()) : null);
			int num = qq.mwv.mwx.Sum((ra ra) => ra.mxh.Count);
			hqn("ExitMatch", new Dictionary<string, object>
			{
				{
					"Scores",
					string.Join(" | ", qq.mwv.mwx.Select((ra ra) => $"{ra.ppx}-{ra.ppy}"))
				},
				{
					"ScoreBalance",
					a.ppn ? ((object)(qq.mwv.mwx.Sum((ra ra) => ra.ppx - ra.ppy) * (nqs.Value ? 1 : (-1)))) : null
				},
				{
					"AverageShotsPerRally",
					qq.mwv.Recap.AverageRallyLength
				},
				{
					"PercentShotsOut",
					(a.ppn && num > 0) ? ((object)Mathf.RoundToInt((float)qq.mwv.mwx.Sum((ra ra) => ra.ggk(nqs.Value)) * 100f / (float)num)) : null
				},
				{
					"PercentShotsNet",
					(a.ppn && num > 0) ? ((object)Mathf.RoundToInt((float)qq.mwv.mwx.Sum((ra ra) => ra.ggl(nqs.Value)) * 100f / (float)num)) : null
				},
				{
					"TotalDistance",
					qv?.TotalDistance
				},
				{
					"PercentTimeAggressive",
					qv?.PercentTimeAggressive
				},
				{
					"PercentClearShots",
					(qv != null && qv.ppw > 0) ? ((object)(qv.TotalClear * 100 / qv.ppw)) : null
				},
				{
					"PercentDropShots",
					(qv != null && qv.ppw > 0) ? ((object)(qv.TotalDrop * 100 / qv.ppw)) : null
				},
				{
					"PercentSmashShots",
					(qv != null && qv.ppw > 0) ? ((object)(qv.TotalSmash * 100 / qv.ppw)) : null
				},
				{
					"PercentMidcourtShots",
					(qv != null && qv.ppw > 0) ? ((object)(qv.TotalMidcourt * 100 / qv.ppw)) : null
				}
			});
		}
		catch (Exception)
		{
			hqk("ExitMatch");
			Debug.LogError("Fail to send exit match tracking");
		}
	}
}
