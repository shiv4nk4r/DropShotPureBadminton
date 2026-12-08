using System;
using System.Collections;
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
public class CharacterMenuManager : AnimatedPanel
{
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	public class bdt
	{
		public MatchSettings.PositionOnCourt oke { get; set; }

		public string okf { get; set; }

		public bool okg { get; set; }

		public int? okh { get; set; }

		public int? oki { get; set; }

		public List<int> okj { get; set; }

		public CharacterPreview okk { get; set; }
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bdu
	{
		public bdt okl;

		public CharacterMenuManager okm;

		public int okn;

		internal bool jfd(CharacterInfo a)
		{
			return a.id == okl.okf;
		}

		internal bool jfe(bdt a)
		{
			if (a.okg)
			{
				return a.okf == okm.qby[okn].id;
			}
			return false;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bdv
	{
		public MatchSettings.PlayerSettings oko;

		internal bool jff(CharacterInfo a)
		{
			return a.id == oko.CharacterInfo?.id;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bdw
	{
		public bdt okp;

		internal bool jfg(bdt a)
		{
			return a.oke == MatchSettings.gdh(okp.oke);
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bdx
	{
		public CharacterInfo okq;

		internal bool jfh(bdt a)
		{
			return a.okf == okq.id;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bdy
	{
		public bdt okr;

		public CharacterInfo oks;

		internal bool jfi(CharacterInfo a)
		{
			return a.id == okr.okf;
		}

		internal bool jfj(CharacterInfo a)
		{
			return a.gender != oks.gender;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bdz
	{
		public string okt;

		internal bool jfk(bdt a)
		{
			if (a.okg)
			{
				return a.okf == okt;
			}
			return false;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bea
	{
		public int oku;

		public bdt okv;

		internal bool jfl(bdt a)
		{
			return a.oki == oku;
		}

		internal bool jfm(bdt a)
		{
			return a.oke == MatchSettings.gdh(okv.oke);
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class beb
	{
		public bdt okw;

		public bea okx;

		internal bool jfn(bdt a)
		{
			if (a.oke != okx.okv.oke)
			{
				if (okw != null)
				{
					return a.oke != okw.oke;
				}
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bec
	{
		public MatchSettings.PositionOnCourt oky;

		public string okz;

		internal bool jfo(bdt a)
		{
			return a.oke == oky;
		}

		internal bool jfp(CharacterInfo a)
		{
			return a.id == okz;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bed
	{
		public bdt ola;

		internal bool jfq(bdt a)
		{
			if (a.okg)
			{
				return a.okf == ola.okf;
			}
			return false;
		}

		internal bool jfr(CharacterInfo a)
		{
			return a.id == ola.okf;
		}

		internal bool jfs(CharacterInfo a)
		{
			return a.id == ola.okf;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bee
	{
		public MatchSettings.PositionOnCourt olb;

		public bdt olc;

		internal bool jft(bdt a)
		{
			return a.oke == olb;
		}

		internal bool jfu(CharacterInfo a)
		{
			return a.id == olc.okf;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CustomGridLayout CharactersGrid;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject TeamAPanel;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject TeamBPanel;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<bdt> Players;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CharactersPreviewScene CharactersPreview;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CharacterInfos TeamACharacterInfos;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CharacterInfos TeamACharacterAInfos;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CharacterInfos TeamACharacterBInfos;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CharacterInfos TeamBCharacterInfos;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CharacterInfos TeamBCharacterAInfos;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CharacterInfos TeamBCharacterBInfos;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly List<MatchSettings.PositionOnCourt> OrderedPositions = new List<MatchSettings.PositionOnCourt>
	{
		MatchSettings.PositionOnCourt.SideALeft,
		MatchSettings.PositionOnCourt.SideARight,
		MatchSettings.PositionOnCourt.SideBRight,
		MatchSettings.PositionOnCourt.SideBLeft
	};

	public bool qbw => Players.All((bdt a) => a.okg);

	public bool qbx => Players.All((bdt a) => !a.okg);

	public List<CharacterInfo> qby
	{
		get
		{
			List<CharacterInfo> list = oo.pmx.ToList();
			if (rg.pqp == rg.PlayModes.Tournament && rg.pqh != TournamentCategory.MixedDoubles)
			{
				return list.Where((CharacterInfo a) => a.gender.ToLower() == (new TournamentCategory[2]
				{
					TournamentCategory.MenSingles,
					TournamentCategory.MenDoubles
				}.Contains(rg.pqh) ? "m" : "f")).ToList();
			}
			return list;
		}
	}

	private bool qbz => rg.pqp == rg.PlayModes.Quick;

	private bool qca
	{
		get
		{
			if (rg.pqp == rg.PlayModes.Tournament)
			{
				return rg.pqh == TournamentCategory.MixedDoubles;
			}
			return false;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		Initialize();
		base.OnEnable();
		CharactersPreview.LeftLight.SetActive(value: true);
		CharactersPreview.RightLight.SetActive(value: true);
		qe.pox.poc.performed += jgj;
		qe.pox.pob.performed += jgk;
		qe.muw += jgi;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		CharactersPreview.LeftLight.SetActive(value: false);
		CharactersPreview.RightLight.SetActive(value: false);
		qe.pox.poc.performed -= jgj;
		qe.pox.pob.performed -= jgk;
		qe.muw -= jgi;
	}

	private void jgi(MoveDirection a, InputAction.CallbackContext b)
	{
		bdt okl = jgp(b.control.device.deviceId).FirstOrDefault((bdt bdt) => !bdt.okg);
		if (okl == null)
		{
			return;
		}
		AudioManager.PlayMenuChange();
		int num = qby.FindIndex((CharacterInfo characterInfo) => characterInfo.id == okl.okf);
		int okn = CharactersGrid.hdh(num, a);
		while (Players.Any((bdt bdt) => bdt.okg && bdt.okf == qby[okn].id))
		{
			okn = CharactersGrid.hdh(okn, a);
			if (okn == num)
			{
				return;
			}
		}
		okl.okf = qby[okn].id;
		jgo();
		bool locked = qby[okn].locked;
		jgm(okl.oke).gameObject.SetActive(!locked);
		jgq(okl.oke).gameObject.SetActive(!locked);
		if (!locked)
		{
			jgm(okl.oke).hbr(qby[okn]);
			jgq(okl.oke).gzn(qby[okn], CharacterIdlePose.Default);
		}
	}

	private void jgj(InputAction.CallbackContext a)
	{
		bdt bdt = jgp(a.control.device.deviceId).LastOrDefault((bdt bdt2) => bdt2.okg);
		if (bdt != null)
		{
			bdt.okg = false;
			jgq(bdt.oke).ptw = CharacterIdlePose.Default;
			jgo();
		}
	}

	private void jgk(InputAction.CallbackContext a)
	{
		bdt bdt = jgp(a.control.device.deviceId).FirstOrDefault((bdt bdt2) => !bdt2.okg);
		if (bdt != null)
		{
			if (jgs(bdt))
			{
				AudioManager.PlayMenuChange();
				bdt.okg = true;
				jgq(bdt.oke).ptw = CharacterIdlePose.CrossedArms;
				jgo();
			}
			else
			{
				AudioManager.fjl();
			}
		}
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Initialize()
	{
		if (!qbz)
		{
			CharactersPreview.hci(new Vector3(-1.2f, 3.1f, -28f));
		}
		TeamBPanel.gameObject.SetActive(qbz);
		CharactersGrid.GetComponent<RectTransform>().anchorMax = new Vector2(qbz ? 0.7f : 1f, 1f);
		Players = MatchSettings.Current.ppk.Select((MatchSettings.PlayerSettings playerSettings) => new bdt
		{
			oke = playerSettings.Position,
			okh = playerSettings.PlayerId,
			okf = qby.FirstOrDefault((CharacterInfo characterInfo) => characterInfo.id == playerSettings.CharacterInfo?.id)?.id,
			oki = playerSettings.DeviceId
		}).ToList();
		foreach (bdt okp in Players.Where((bdt bdt) => bdt.okf == null))
		{
			IEnumerable<CharacterInfo> enumerable = qby.Where((CharacterInfo characterInfo) => !characterInfo.locked && !Players.Any((bdt bdt) => bdt.okf == characterInfo.id));
			if (qca)
			{
				bdt okr = Players.Find((bdt bdt) => bdt.oke == MatchSettings.gdh(okp.oke));
				CharacterInfo oks = ((okr.okf != null) ? qby.Find((CharacterInfo characterInfo) => characterInfo.id == okr.okf) : null);
				if (oks != null)
				{
					enumerable = enumerable.Where((CharacterInfo characterInfo) => characterInfo.gender != oks.gender);
				}
			}
			okp.okf = enumerable.gui()?.id;
		}
		if (!qbz)
		{
			Players = Players.Where((bdt bdt) => bdt.oke == MatchSettings.PositionOnCourt.SideARight || bdt.oke == MatchSettings.PositionOnCourt.SideALeft).ToList();
		}
		CharactersGrid.transform.gvh();
		GameObject original = Resources.Load<GameObject>("UI/CharacterImage");
		foreach (CharacterInfo item in qby)
		{
			GameObject obj = UnityEngine.Object.Instantiate(original, Vector3.zero, Quaternion.identity, CharactersGrid.transform);
			obj.name = "Character " + item.id;
			obj.transform.Find("Image").GetComponent<Image>().sprite = Resources.Load<Sprite>("Images/Characters/" + item.id);
			obj.transform.Find("LockOverlay").gameObject.SetActive(item.locked);
		}
		StartCoroutine(jgn());
		TeamACharacterInfos.gameObject.SetActive(!MatchSettings.Current.IsDouble);
		TeamBCharacterInfos.gameObject.SetActive(!MatchSettings.Current.IsDouble);
		TeamACharacterAInfos.gameObject.SetActive(MatchSettings.Current.IsDouble);
		TeamACharacterBInfos.gameObject.SetActive(MatchSettings.Current.IsDouble);
		TeamBCharacterAInfos.gameObject.SetActive(MatchSettings.Current.IsDouble);
		TeamBCharacterBInfos.gameObject.SetActive(MatchSettings.Current.IsDouble);
		foreach (bdt player in Players)
		{
			Character3DPreview character3DPreview = jgq(player.oke);
			character3DPreview.gameObject.SetActive(value: true);
			character3DPreview.ptw = CharacterIdlePose.Default;
			CharacterInfo a = jgr(player.oke);
			character3DPreview.gzn(a);
			jgm(player.oke).hbr(a);
		}
		jgo();
	}

	protected override void cyi()
	{
		base.cyi();
		CharactersPreview.hch();
		CharactersPreview.hci();
	}

	private IEnumerator jgl()
	{
		yield return new WaitForEndOfFrame();
		foreach (bdt player in Players)
		{
			Character3DPreview character3DPreview = jgq(player.oke);
			character3DPreview.ptw = CharacterIdlePose.Default;
			character3DPreview.gzn(jgr(player.oke));
		}
	}

	private CharacterInfos jgm(MatchSettings.PositionOnCourt a)
	{
		if (!MatchSettings.Current.IsDouble)
		{
			if (a != MatchSettings.PositionOnCourt.SideARight)
			{
				return TeamBCharacterInfos;
			}
			return TeamACharacterInfos;
		}
		return a switch
		{
			MatchSettings.PositionOnCourt.SideARight => TeamACharacterAInfos, 
			MatchSettings.PositionOnCourt.SideALeft => TeamACharacterBInfos, 
			MatchSettings.PositionOnCourt.SideBRight => TeamBCharacterAInfos, 
			MatchSettings.PositionOnCourt.SideBLeft => TeamBCharacterBInfos, 
			_ => null, 
		};
	}

	private IEnumerator jgn()
	{
		yield return new WaitForEndOfFrame();
		jgo();
	}

	private void jgo()
	{
		Action<Transform, bdt, string> action = delegate(Transform a, bdt b, string c)
		{
			a.gameObject.SetActive(b?.okf == c);
			if (b?.okf == c)
			{
				Color color = jgt(b);
				a.Find("Background").GetComponent<Image>().color = color;
				TextMeshProUGUI component3 = a.Find("Text").GetComponent<TextMeshProUGUI>();
				component3.color = qd.gam(color);
				component3.text = (b.okh.HasValue ? $"P{b.okh}" : "PC");
			}
		};
		IEnumerable<bdt> source = (from a in Players
			where a.oki.HasValue
			select a.oki.Value into a
			select jgp(a).FirstOrDefault((bdt bdt2) => !bdt2.okg) into a
			where a != null
			select a).Distinct();
		bdt arg = source.FirstOrDefault((bdt a) => a.oke == MatchSettings.PositionOnCourt.SideARight);
		bdt arg2 = source.FirstOrDefault((bdt a) => a.oke == (MatchSettings.PositionOnCourt)(MatchSettings.Current.IsDouble ? 2 : 3));
		bdt arg3 = source.FirstOrDefault((bdt a) => a.oke == MatchSettings.PositionOnCourt.SideALeft);
		bdt arg4 = source.FirstOrDefault((bdt a) => a.oke == (MatchSettings.PositionOnCourt)(MatchSettings.Current.IsDouble ? 3 : 2));
		for (int num = 0; num < qby.Count; num++)
		{
			Transform child = CharactersGrid.transform.GetChild(num);
			string okt = qby[num].id;
			bdt bdt = Players.Find((bdt a) => a.okg && a.okf == okt);
			RectTransform component = child.Find("Image").GetComponent<RectTransform>();
			component.offsetMin = ((bdt != null) ? new Vector2(5f, 5f) : Vector2.zero);
			component.offsetMax = ((bdt != null) ? new Vector2(-5f, -5f) : Vector2.zero);
			Image component2 = child.GetComponent<Image>();
			component2.enabled = bdt != null;
			if (bdt != null)
			{
				component2.color = jgt(bdt);
			}
			action(child.Find("BottomLeftCorner"), arg, okt);
			action(child.Find("TopRightCorner"), arg2, okt);
			action(child.Find("TopLeftCorner"), arg3, okt);
			action(child.Find("BottomRightCorner"), arg4, okt);
		}
	}

	private List<bdt> jgp(int a)
	{
		List<bdt> list = new List<bdt>();
		bdt okv = Players.Find((bdt bdt) => bdt.oki == a);
		if (MatchSettings.Current.ppn && okv == null)
		{
			okv = Players.Find((bdt bdt) => bdt.oki.HasValue);
		}
		if (okv != null)
		{
			bdt okw = Players.Find((bdt bdt) => bdt.oke == MatchSettings.gdh(okv.oke));
			IOrderedEnumerable<bdt> orderedEnumerable = from bdt in Players
				where bdt.oke != okv.oke && (okw == null || bdt.oke != okw.oke)
				orderby OrderedPositions.IndexOf(bdt.oke)
				select bdt;
			list.Add(okv);
			if (okw != null && !okw.okh.HasValue)
			{
				list.Add(okw);
			}
			if (!orderedEnumerable.Any((bdt bdt) => bdt.okh.HasValue))
			{
				list.AddRange(orderedEnumerable);
			}
		}
		return list;
	}

	private Character3DPreview jgq(MatchSettings.PositionOnCourt a)
	{
		if (!MatchSettings.Current.IsDouble)
		{
			if (a != MatchSettings.PositionOnCourt.SideARight)
			{
				return CharactersPreview.RightCharacter;
			}
			return CharactersPreview.LeftCharacter;
		}
		return a switch
		{
			MatchSettings.PositionOnCourt.SideARight => CharactersPreview.LeftPairACharacter, 
			MatchSettings.PositionOnCourt.SideALeft => CharactersPreview.LeftPairBCharacter, 
			MatchSettings.PositionOnCourt.SideBRight => CharactersPreview.RightPairACharacter, 
			MatchSettings.PositionOnCourt.SideBLeft => CharactersPreview.RightPairBCharacter, 
			_ => null, 
		};
	}

	private CharacterInfo jgr(MatchSettings.PositionOnCourt a)
	{
		string okz = Players.First((bdt bdt) => bdt.oke == a).okf;
		return qby.Find((CharacterInfo characterInfo) => characterInfo.id == okz);
	}

	private bool jgs(bdt a)
	{
		if (Players.Any((bdt bdt) => bdt.okg && bdt.okf == a.okf))
		{
			return false;
		}
		if (qby.Find((CharacterInfo characterInfo3) => characterInfo3.id == a.okf).locked)
		{
			return false;
		}
		if (qca)
		{
			MatchSettings.PositionOnCourt olb = MatchSettings.gdh(a.oke);
			bdt olc = Players.Find((bdt bdt) => bdt.oke == olb);
			if (olc.okg)
			{
				CharacterInfo characterInfo = qby.Find((CharacterInfo characterInfo3) => characterInfo3.id == a.okf);
				CharacterInfo characterInfo2 = qby.Find((CharacterInfo characterInfo3) => characterInfo3.id == olc.okf);
				if (characterInfo.gender == characterInfo2.gender)
				{
					return false;
				}
			}
		}
		return true;
	}

	private Color jgt(bdt a)
	{
		if (!a.okh.HasValue)
		{
			return new Color32(220, 220, 220, byte.MaxValue);
		}
		return TeamsSelection.hnx(a.okh.Value);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void Save()
	{
		foreach (bdt player in Players)
		{
			MatchSettings.Current.gda(player.oke).CharacterInfo = oo.ftc(player.okf);
		}
		if (!MatchSettings.Current.IsDouble)
		{
			MatchSettings.Current.TeamA.PlayerB.CharacterInfo = null;
			MatchSettings.Current.TeamB.PlayerB.CharacterInfo = null;
		}
	}

	[CompilerGenerated]
	private bdt jgu(MatchSettings.PlayerSettings a)
	{
		return new bdt
		{
			oke = a.Position,
			okh = a.PlayerId,
			okf = qby.FirstOrDefault((CharacterInfo characterInfo) => characterInfo.id == a.CharacterInfo?.id)?.id,
			oki = a.DeviceId
		};
	}

	[CompilerGenerated]
	private bool jgv(CharacterInfo a)
	{
		if (!a.locked)
		{
			return !Players.Any((bdt bdt) => bdt.okf == a.id);
		}
		return false;
	}

	[CompilerGenerated]
	private void jgw(Transform a, bdt b, string c)
	{
		a.gameObject.SetActive(b?.okf == c);
		if (b?.okf == c)
		{
			Color color = jgt(b);
			a.Find("Background").GetComponent<Image>().color = color;
			TextMeshProUGUI component = a.Find("Text").GetComponent<TextMeshProUGUI>();
			component.color = qd.gam(color);
			component.text = (b.okh.HasValue ? $"P{b.okh}" : "PC");
		}
	}

	[CompilerGenerated]
	private bdt jgx(int a)
	{
		return jgp(a).FirstOrDefault((bdt bdt) => !bdt.okg);
	}
}
