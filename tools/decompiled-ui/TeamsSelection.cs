using System;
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

[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class TeamsSelection : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	public class vq
	{
		public int npr;

		public int nps;

		public GameObject npt;

		public MatchSettings.PositionOnCourt? npu;
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vr
	{
		public InputAction.CallbackContext npv;

		internal bool hne(vq a)
		{
			return a.nps == npv.control.device.deviceId;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vs
	{
		public MatchSettings.PlayerSettings npw;

		internal bool hnf(vq a)
		{
			return a.nps == npw.DeviceId;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vt
	{
		public InputDevice npx;

		internal bool hng(vq a)
		{
			return a.nps == npx.deviceId;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vu
	{
		public MatchSettings.PlayerSettings npy;

		public TeamsSelection npz;

		internal bool hnh(vq a)
		{
			return a.npu == (npz.pxh ? MatchSettings.gdg(npy.Position) : npy.Position);
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vv
	{
		public InputDevice nqa;

		internal bool hni(vq a)
		{
			return a.nps == nqa.deviceId;
		}

		internal bool hnj(KeyValuePair<int, InputDevice> a)
		{
			if (!string.IsNullOrEmpty(nqa.description.serial))
			{
				return a.Value.description.serial == nqa.description.serial;
			}
			return false;
		}

		internal bool hnk(KeyValuePair<int, InputDevice> a)
		{
			return a.Value.deviceId == nqa.deviceId;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vw
	{
		public vq nqb;

		internal bool hnl(InputDevice a)
		{
			return a.deviceId == nqb.nps;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vx
	{
		public Transform nqc;

		internal bool hnm(vq a)
		{
			return a.npt == nqc.gameObject;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vy
	{
		public MatchSettings.PositionOnCourt nqd;

		public Func<vq, bool> nqe;

		internal bool hnn(vq a)
		{
			return a.npu == nqd;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class vz
	{
		public MatchSettings.PositionOnCourt nqf;

		internal bool hno(vq a)
		{
			return a.npu == nqf;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static Dictionary<int, InputDevice> HistoricalDevices = new Dictionary<int, InputDevice>();

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly Color[] PlayersColor = new Color[11]
	{
		new Color32(112, 224, 0, byte.MaxValue),
		new Color32(0, 187, 249, byte.MaxValue),
		new Color32(251, 133, 0, byte.MaxValue),
		new Color32(137, 0, 242, byte.MaxValue),
		new Color32(33, 158, 188, byte.MaxValue),
		new Color32(239, 35, 60, byte.MaxValue),
		new Color32(byte.MaxValue, 214, 10, byte.MaxValue),
		new Color32(114, 239, 221, byte.MaxValue),
		new Color32(byte.MaxValue, 134, 112, byte.MaxValue),
		new Color32(241, 91, 181, byte.MaxValue),
		new Color32(29, 211, 176, byte.MaxValue)
	};

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<vq> Devices = new List<vq>();

	public bool pxf
	{
		get
		{
			if (!Devices.Any((vq a) => a.npu.HasValue))
			{
				return false;
			}
			if (Career.Current != null && !Devices.Any((vq a) => a.npu == MatchSettings.PositionOnCourt.SideARight))
			{
				return false;
			}
			if (Tournament.Current != null && Devices.Any((vq a) => a.npu == MatchSettings.PositionOnCourt.SideBRight || a.npu == MatchSettings.PositionOnCourt.SideBLeft))
			{
				return false;
			}
			return true;
		}
	}

	public bool pxg
	{
		get
		{
			if (rg.pqp != rg.PlayModes.Tournament)
			{
				return Tournament.Current == null;
			}
			return false;
		}
	}

	public bool pxh
	{
		get
		{
			if (Tournament.Current != null)
			{
				return MatchSettings.Current.TeamB.ppa.Any((MatchSettings.PlayerSettings a) => a.PlayerId.HasValue);
			}
			return false;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected void OnEnable()
	{
		InputSystem.onDeviceChange += hnt;
		qe.muw += hns;
		Initialize();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		InputSystem.onDeviceChange -= hnt;
		qe.muw -= hns;
	}

	private void hns(MoveDirection a, InputAction.CallbackContext b)
	{
		vq vq = Devices.Find((vq vq2) => vq2.nps == b.control.device.deviceId);
		MatchSettings.PositionOnCourt? npu = vq.npu;
		switch (a)
		{
		case MoveDirection.Left:
			if (vq.npu == MatchSettings.PositionOnCourt.SideBLeft || vq.npu == MatchSettings.PositionOnCourt.SideBRight)
			{
				vq.npu = null;
			}
			else if (!vq.npu.HasValue)
			{
				if (hnw(MatchSettings.PositionOnCourt.SideALeft))
				{
					vq.npu = MatchSettings.PositionOnCourt.SideALeft;
				}
				else if (hnw(MatchSettings.PositionOnCourt.SideARight))
				{
					vq.npu = MatchSettings.PositionOnCourt.SideARight;
				}
			}
			break;
		case MoveDirection.Right:
			if (vq.npu == MatchSettings.PositionOnCourt.SideALeft || vq.npu == MatchSettings.PositionOnCourt.SideARight)
			{
				vq.npu = null;
			}
			else if (!vq.npu.HasValue)
			{
				if (hnw(MatchSettings.PositionOnCourt.SideBRight))
				{
					vq.npu = MatchSettings.PositionOnCourt.SideBRight;
				}
				else if (hnw(MatchSettings.PositionOnCourt.SideBLeft))
				{
					vq.npu = MatchSettings.PositionOnCourt.SideBLeft;
				}
			}
			break;
		case MoveDirection.Up:
			if (vq.npu == MatchSettings.PositionOnCourt.SideARight && hnw(MatchSettings.PositionOnCourt.SideALeft))
			{
				vq.npu = MatchSettings.PositionOnCourt.SideALeft;
			}
			if (vq.npu == MatchSettings.PositionOnCourt.SideBLeft && hnw(MatchSettings.PositionOnCourt.SideBRight))
			{
				vq.npu = MatchSettings.PositionOnCourt.SideBRight;
			}
			break;
		case MoveDirection.Down:
			if (vq.npu == MatchSettings.PositionOnCourt.SideALeft && hnw(MatchSettings.PositionOnCourt.SideARight))
			{
				vq.npu = MatchSettings.PositionOnCourt.SideARight;
			}
			if (vq.npu == MatchSettings.PositionOnCourt.SideBRight && hnw(MatchSettings.PositionOnCourt.SideBLeft))
			{
				vq.npu = MatchSettings.PositionOnCourt.SideBLeft;
			}
			break;
		}
		if (npu != vq.npu)
		{
			AudioManager.PlayMenuChange();
		}
		hnv();
	}

	private void hnt(InputDevice a, InputDeviceChange b)
	{
		hnu();
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void Initialize()
	{
		MatchSettings current = MatchSettings.Current;
		GetComponent<Image>().sprite = Resources.Load<Sprite>((!pxg) ? (current.IsDouble ? "Images/Court_double_oneside" : "Images/Court_single_oneside") : (current.IsDouble ? "Images/Court_double" : "Images/Court_single"));
		hnu();
		foreach (MatchSettings.PlayerSettings npw in current.ppk)
		{
			vq vq = Devices.Find((vq a) => a.nps == npw.DeviceId);
			if (vq != null)
			{
				vq.npu = (pxh ? MatchSettings.gdg(npw.Position) : npw.Position);
			}
		}
		if (!current.IsDouble)
		{
			foreach (vq item in Devices.Where((vq a) => a.npu == MatchSettings.PositionOnCourt.SideALeft || a.npu == MatchSettings.PositionOnCourt.SideBLeft))
			{
				item.npu = null;
			}
		}
		if (!Devices.Any((vq a) => a.npu.HasValue) && Gamepad.all.Count <= 1)
		{
			InputDevice npx = Gamepad.all.FirstOrDefault() ?? InputSystem.devices.FirstOrDefault();
			if (npx != null)
			{
				vq vq2 = Devices.Find((vq a) => a.nps == npx.deviceId);
				if (vq2 != null)
				{
					vq2.npu = MatchSettings.PositionOnCourt.SideARight;
				}
			}
		}
		hnv();
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void Save()
	{
		MatchSettings current = MatchSettings.Current;
		if (Tournament.Current != null)
		{
			qc qc2 = Career.Current?.Settings ?? Tournament.Current?.Settings;
			qc2.mty = Devices.FirstOrDefault((vq a) => a.npu == MatchSettings.PositionOnCourt.SideARight)?.nps;
			if (current.IsDouble)
			{
				qc2.mtz = Devices.FirstOrDefault((vq a) => a.npu == MatchSettings.PositionOnCourt.SideALeft)?.nps;
			}
		}
		foreach (MatchSettings.PlayerSettings npy in current.ppk)
		{
			vq vq = Devices.FirstOrDefault((vq a) => a.npu == (pxh ? MatchSettings.gdg(npy.Position) : npy.Position));
			if (vq != null)
			{
				npy.PlayerId = vq.npr;
				npy.DeviceId = vq.nps;
			}
			else
			{
				npy.PlayerId = null;
				npy.DeviceId = null;
			}
		}
	}

	private void hnu()
	{
		foreach (InputDevice nqa in from a in InputSystem.devices
			where a is Keyboard || a is Gamepad
			orderby (!(a is Gamepad)) ? 1 : 0
			select a)
		{
			vq vq = Devices.Find((vq a) => a.nps == nqa.deviceId);
			if (vq?.npt == null)
			{
				string text = ((nqa is Gamepad) ? "Gamepad" : "Keyboard");
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/" + text + "Selection"), Vector3.zero, Quaternion.identity);
				gameObject.name = $"{text} {nqa.deviceId}";
				gameObject.transform.SetParent(base.transform, worldPositionStays: false);
				vq = new vq
				{
					nps = nqa.deviceId,
					npt = gameObject
				};
				Devices.Add(vq);
			}
			if (vq.npr == 0)
			{
				vq.npr = HistoricalDevices.FirstOrDefault((KeyValuePair<int, InputDevice> a) => !string.IsNullOrEmpty(nqa.description.serial) && a.Value.description.serial == nqa.description.serial).Key;
			}
			if (vq.npr == 0)
			{
				vq.npr = HistoricalDevices.FirstOrDefault((KeyValuePair<int, InputDevice> a) => a.Value.deviceId == nqa.deviceId).Key;
			}
			if (vq.npr == 0)
			{
				vq.npr = (HistoricalDevices.Keys.Any() ? HistoricalDevices.Keys.Max() : 0) + 1;
			}
			if (!HistoricalDevices.ContainsKey(vq.npr))
			{
				HistoricalDevices.Add(vq.npr, nqa);
			}
		}
		Devices = Devices.Where(delegate(vq a)
		{
			vw vw = new vw();
			vw.nqb = a;
			return InputSystem.devices.Any(vw.hnl);
		}).ToList();
		for (int num = 0; num < base.transform.childCount; num++)
		{
			Transform nqc = base.transform.GetChild(num);
			if (!Devices.Any((vq a) => a.npt == nqc.gameObject))
			{
				UnityEngine.Object.Destroy(nqc.gameObject);
			}
		}
		foreach (vq device in Devices)
		{
			Color color = hnx(device.npr);
			TMP_Text component = device.npt.transform.Find("PlayerNumber/Text").GetComponent<TMP_Text>();
			device.npt.transform.Find("PlayerNumber").GetComponent<Image>().color = color;
			component.text = this.gvr("Global", "PlayerX", device.npr);
			component.color = qd.gam(color);
		}
		hnv();
	}

	private void hnv()
	{
		foreach (MatchSettings.PositionOnCourt nqd in Enum.GetValues(typeof(MatchSettings.PositionOnCourt)))
		{
			foreach (vq item in Devices.Where((vq a) => a.npu == nqd).Skip(1))
			{
				item.npu = null;
			}
		}
		int num = 100;
		int num2 = (Devices.Count((vq a) => !a.npu.HasValue) - 1) * num / 2;
		foreach (vq item2 in Devices.OrderBy((vq a) => a.npr))
		{
			int num3 = 0;
			int num4 = 0;
			if (item2.npu == MatchSettings.PositionOnCourt.SideALeft || item2.npu == MatchSettings.PositionOnCourt.SideARight)
			{
				num3 = -350;
			}
			if (item2.npu == MatchSettings.PositionOnCourt.SideBLeft || item2.npu == MatchSettings.PositionOnCourt.SideBRight)
			{
				num3 = 350;
			}
			if (!MatchSettings.Current.IsDouble && item2.npu.HasValue)
			{
				num4 = 0;
			}
			else if (item2.npu == MatchSettings.PositionOnCourt.SideALeft || item2.npu == MatchSettings.PositionOnCourt.SideBRight)
			{
				num4 = 95;
			}
			else if (item2.npu == MatchSettings.PositionOnCourt.SideARight || item2.npu == MatchSettings.PositionOnCourt.SideBLeft)
			{
				num4 = -95;
			}
			if (!item2.npu.HasValue)
			{
				num4 = num2;
				num2 -= num;
			}
			item2.npt.transform.GetComponent<RectTransform>().anchoredPosition = new Vector2(num3, num4);
			item2.npt.transform.Find("Device/ArrowLeft").GetComponent<Image>().color = ((item2.npu != MatchSettings.PositionOnCourt.SideALeft && item2.npu != MatchSettings.PositionOnCourt.SideARight) ? hnx(item2.npr) : ((Color)new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 76)));
			item2.npt.transform.Find("Device/ArrowRight").GetComponent<Image>().color = ((item2.npu != MatchSettings.PositionOnCourt.SideBLeft && item2.npu != MatchSettings.PositionOnCourt.SideBRight) ? hnx(item2.npr) : ((Color)new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 76)));
		}
	}

	private bool hnw(MatchSettings.PositionOnCourt a)
	{
		if (!pxg && (a == MatchSettings.PositionOnCourt.SideBLeft || a == MatchSettings.PositionOnCourt.SideBRight))
		{
			return false;
		}
		if (!MatchSettings.Current.IsDouble && (a == MatchSettings.PositionOnCourt.SideALeft || a == MatchSettings.PositionOnCourt.SideBLeft))
		{
			return false;
		}
		return !Devices.Any((vq vq) => vq.npu == a);
	}

	public static Color hnx(int a)
	{
		return PlayersColor[(a - 1) % PlayersColor.Length];
	}
}
