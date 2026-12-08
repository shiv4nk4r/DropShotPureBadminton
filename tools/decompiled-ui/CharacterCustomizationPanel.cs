using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.UI;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class CharacterCustomizationPanel : AnimatedPanel
{
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class up
	{
		public string njn;

		public CharacterCustomizationPanel njo;

		internal bool gzx(CharacterInfo a)
		{
			return a.gender == njn;
		}

		internal string gzy(CharacterInfo a, int b)
		{
			return njo.gvr("MainMenu_CharacterCreation", "PlayerX", b + 1);
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class uq
	{
		public pv.EquipmentType njp;

		internal bool gzz(CareerUnlockedEquipment a)
		{
			if (a.Type == njp)
			{
				return a.Unread;
			}
			return false;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class ur
	{
		public CharacterCustomizationPanel njq;

		public pv.pm njr;

		internal bool haa(CareerUnlockedEquipment a)
		{
			if (a.Type == njq.njz)
			{
				return a.Id == njr.Id;
			}
			return false;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class us
	{
		public string njs;

		public pv.EquipmentType njt;

		internal bool hab(Color a)
		{
			return a.ToString() == njs;
		}

		internal bool hac(pv.pm a)
		{
			return a.Id == njs;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class ut
	{
		public pv.pm nju;

		public us njv;

		internal bool had(CareerUnlockedEquipment a)
		{
			if (a.Type == njv.njt)
			{
				return a.Id == nju.Id;
			}
			return false;
		}
	}

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private AnimatedPanel appearanceCard;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private AnimatedPanel headCard;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private AnimatedPanel clothingCard;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private AnimatedPanel racketCard;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private AnimatedPanel equipmentSelectionCard;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	public StatsAssignmentPanel statsCard;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TextSelectManager firstnameSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TextSelectManager lastnameSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CountrySelectManager countrySelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager genderSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager playerSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager handednessSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager headSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager clothingSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager racketSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager statsSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager haircutSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager haircutColorSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager beardSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager beardColorSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LeftRightSelectManager eyesColorSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager topSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager bottomSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager socksSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager shoesSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager racketFrameSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager gripSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CustomSelectManager stringSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private GameObject validateSelect;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private ButtonIndication validateButtonIndication;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private GameObject beardContainer;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private GameObject beardColorContainer;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private Image clothingBadge;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private Image racketBadge;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private Image topBadge;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private Image bottomBadge;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private Image shoesBadge;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private Image racketFrameBadge;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private LocalizedTextMeshPro equipmentCardTitle;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private PaginatedGridLayout equipmentList;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CharactersPreviewScene charactersPreview;

	[NonSerialized]
	private CharacterInfo njx;

	private List<pv.pm> nka;

	private Vector3 nkb = new Vector3(1f, 3.2f, -33f);

	[field: NonSerialized]
	public CharacterInfo njw { get; set; }

	private List<CharacterInfo> njy { get; set; }

	public bool pty => EventSystem.current.currentSelectedGameObject == validateSelect;

	private pv.EquipmentType? njz { get; set; }

	private AnimatedPanel ptz
	{
		get
		{
			if (!njz.HasValue)
			{
				return null;
			}
			if (!new pv.EquipmentType[3]
			{
				pv.EquipmentType.Racket,
				pv.EquipmentType.Grip,
				pv.EquipmentType.String
			}.ToList().Contains(njz.Value))
			{
				return clothingCard;
			}
			return racketCard;
		}
	}

	public bool pua
	{
		get
		{
			if (!njz.HasValue)
			{
				return appearanceCard.ptr;
			}
			return false;
		}
	}

	private Vector3 pub => new Vector3(1.3f, (float)njw.height / 100f + 0.75f, -20f);

	public Func<string, Task<string>> puc
	{
		get
		{
			return lastnameSelect.AsyncValidator;
		}
		set
		{
			lastnameSelect.AsyncValidator = value;
		}
	}

	public string pud
	{
		get
		{
			return njw.firstName;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			njw.firstName = value;
		}
	}

	public string pue
	{
		get
		{
			return njw.lastName;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			njw.lastName = value;
			hbh();
		}
	}

	public Country puf
	{
		get
		{
			if (njw.country == null)
			{
				return null;
			}
			return Countries.fxw(njw.country);
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			if (!(value?.alpha3 == njw.country))
			{
				njw.country = value?.alpha3;
				if (value != null)
				{
					njw.ftm(value.Outfit, b: true);
				}
				hbh();
			}
		}
	}

	public int pug
	{
		get
		{
			if (!(njw.gender == "f"))
			{
				return 0;
			}
			return 1;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			string text = ((value == 1) ? "f" : "m");
			if (text != njw.gender)
			{
				njw.gender = text;
				hbe();
				hbc();
				hbd();
			}
		}
	}

	public int puh
	{
		get
		{
			return njy.FindIndex((CharacterInfo a) => a.id == njw.id);
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			CharacterInfo characterInfo = njy[value];
			if (characterInfo.id != njw.id)
			{
				njw.id = characterInfo.id;
				njw.modelId = characterInfo.modelId;
				njw.skinTintId = characterInfo.skinTintId;
				njw.height = characterInfo.height;
				njw.haircut = characterInfo.haircut;
				njw.hairColor = characterInfo.hairColor;
				njw.beardType = characterInfo.beardType;
				njw.beardColor = characterInfo.beardColor;
				njw.eyebrowsId = characterInfo.eyebrowsId;
				njw.eyesColor = characterInfo.eyesColor;
				hbf();
			}
		}
	}

	public int pui
	{
		get
		{
			if (!njw.leftHanded)
			{
				return 1;
			}
			return 0;
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			bool flag = value == 0;
			if (flag != njw.leftHanded)
			{
				njw.leftHanded = flag;
				hbg();
			}
		}
	}

	public List<HaircutType> puj => tt.gso(njw.gender);

	public int puk
	{
		get
		{
			return puj.IndexOf(njw.haircut);
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			if (value != puk && value >= 0 && value < puj.Count)
			{
				njw.haircut = puj[value];
				hbh();
			}
		}
	}

	public int pul
	{
		get
		{
			return os.mre.IndexOf(njw.hairColor);
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			if (value != pul && value >= 0 && value < os.mre.Count)
			{
				njw.hairColor = os.mre[value];
				hbh();
			}
		}
	}

	public int pum
	{
		get
		{
			if (!njw.beardType.HasValue)
			{
				return 0;
			}
			return (int)(njw.beardType.Value + 1);
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			if (value != pum)
			{
				njw.beardType = ((value > 0) ? new BeardType?((BeardType)(value - 1)) : ((BeardType?)null));
				hbh();
			}
		}
	}

	public int pun
	{
		get
		{
			return os.mre.IndexOf(njw.beardColor);
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			if (value != pun && value >= 0 && value < os.mre.Count)
			{
				njw.beardColor = os.mre[value];
				hbh();
			}
		}
	}

	public int puo
	{
		get
		{
			return (int)njw.eyesColor.GetValueOrDefault();
		}
		[NotObfuscatedCause("Because the method might be a gui method.")]
		set
		{
			if (value != puo)
			{
				njw.eyesColor = (EyeColor)value;
				hbh();
			}
		}
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public bool Validate(bool displayErrorModal)
	{
		if (firstnameSelect.gameObject.activeInHierarchy && (string.IsNullOrEmpty(njw.firstName) || njw.firstName.Trim().Length < 2))
		{
			if (displayErrorModal)
			{
				SimpleModal.hjb(this.gvr("MainMenu_CharacterCreation", "InvalidFirstName"));
			}
			return false;
		}
		if (string.IsNullOrEmpty(njw.lastName) || njw.lastName.Trim().Length < 2)
		{
			if (displayErrorModal)
			{
				SimpleModal.hjb(this.gvr("MainMenu_CharacterCreation", "InvalidLastName"));
			}
			return false;
		}
		return true;
	}

	private void hbc()
	{
		string njn = njw?.gender ?? "m";
		njy = oo.pmy.Where((CharacterInfo a) => a.gender == njn).ToList();
		playerSelect.Options = njy.Select((CharacterInfo a, int b) => this.gvr("MainMenu_CharacterCreation", "PlayerX", b + 1)).ToList();
	}

	private void hbd()
	{
		puh = UnityEngine.Random.Range(0, playerSelect.Options.Count);
		playerSelect.pvp = puh;
		hbf();
	}

	private void hbe()
	{
		bool active = tt.gsp(njw?.gender ?? "m");
		beardContainer.SetActive(active);
		beardColorContainer.SetActive(active);
		haircutSelect.Options = Enumerable.Range(0, puj.Count).Select((int a, int b) => this.gvr("MainMenu_CharacterCreation", "HaircutX", b + 1)).ToList();
	}

	private void hbf()
	{
		haircutSelect.pvp = puk;
		haircutColorSelect.pvp = pul;
		beardSelect.pvp = pum;
		beardColorSelect.pvp = pun;
		eyesColorSelect.pvp = puo;
		hbg();
	}

	private void hbg()
	{
		charactersPreview.hcf(CharactersPreviewScenePosition.Right, njw, CharacterIdlePose.Racket);
	}

	private void hbh()
	{
		charactersPreview.RightCharacter.gzp(njw);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnEnable()
	{
		base.OnEnable();
		qe.pox.pob.performed += hbi;
		qe.pox.poc.performed += hbk;
		equipmentList.nol += hbm;
		haircutColorSelect.Options = os.mre.Select((os a) => a.mrb).ToList();
		beardSelect.Options = new int[Enum.GetValues(typeof(BeardType)).Length + 1].Select((int a, int b) => this.gvr("MainMenu_CharacterCreation", "BeardX", b + 1)).ToList();
		beardColorSelect.Options = haircutColorSelect.Options;
		eyesColorSelect.Options = (from a in Enum.GetValues(typeof(EyeColor)).OfType<EyeColor>()
			select a.ToString()).ToList();
		hbe();
		hbc();
		if (njw.modelId != null)
		{
			playerSelect.pvp = puh;
			hbf();
		}
		else
		{
			hbd();
		}
		genderSelect.pvp = pug;
		firstnameSelect.pxj = njw.firstName;
		lastnameSelect.pxj = njw.lastName;
		if (njw.country != null)
		{
			countrySelect.put = Countries.fxw(njw.country);
		}
		handednessSelect.pvp = pui;
		statsCard.Stats = njw.stats;
		hbl();
		charactersPreview.hci(nkb);
		charactersPreview.RightCharacter.ptx = true;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnDisable()
	{
		base.OnDisable();
		charactersPreview.RightCharacter.ptx = false;
		qe.pox.pob.performed -= hbi;
		qe.pox.poc.performed -= hbk;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		GameObject gameObject = ((EventSystem.current != null) ? EventSystem.current.currentSelectedGameObject : null);
		bool flag = gameObject == null || gameObject.GetComponent<LeftRightSelectManager>() == null;
		if (validateButtonIndication.gameObject.activeSelf != flag)
		{
			validateButtonIndication.gameObject.SetActive(flag);
		}
	}

	protected override void cyi()
	{
		base.cyi();
		charactersPreview.hci();
		charactersPreview.hch();
	}

	private void hbi(InputAction.CallbackContext a)
	{
		if (!this.gvq())
		{
			return;
		}
		if (njz.HasValue)
		{
			if (hbj())
			{
				AudioManager.fjl();
				return;
			}
			njw = njx;
			AudioManager.fjr();
			equipmentSelectionCard.FadeOut();
			ptz.FadeIn();
			njz = null;
			hbh();
			return;
		}
		if (EventSystem.current.currentSelectedGameObject == headSelect.gameObject)
		{
			AudioManager.fjj();
			appearanceCard.FadeOut();
			headCard.FadeIn();
			charactersPreview.hci(pub);
			charactersPreview.RightCharacter.gzr(200f);
		}
		if (EventSystem.current.currentSelectedGameObject == clothingSelect.gameObject)
		{
			AudioManager.fjj();
			appearanceCard.FadeOut();
			clothingCard.FadeIn();
			charactersPreview.RightCharacter.gzr(200f);
		}
		if (EventSystem.current.currentSelectedGameObject == racketSelect.gameObject)
		{
			AudioManager.fjj();
			appearanceCard.FadeOut();
			racketCard.FadeIn();
			charactersPreview.hci(pub);
			charactersPreview.RightCharacter.gzr(njw.leftHanded ? (-10) : 20);
		}
		if (EventSystem.current.currentSelectedGameObject == statsSelect.gameObject)
		{
			AudioManager.fjj();
			appearanceCard.FadeOut();
			statsCard.FadeIn();
		}
		if (EventSystem.current.currentSelectedGameObject == topSelect.gameObject)
		{
			hbn(pv.EquipmentType.Top, njw.outfit.Top?.Id);
		}
		if (EventSystem.current.currentSelectedGameObject == bottomSelect.gameObject)
		{
			hbn(pv.EquipmentType.Bottom, njw.outfit.Bottom?.Id);
		}
		if (EventSystem.current.currentSelectedGameObject == socksSelect.gameObject)
		{
			hbn(pv.EquipmentType.Socks, njw.outfit.SocksColor?.ToString());
		}
		if (EventSystem.current.currentSelectedGameObject == shoesSelect.gameObject)
		{
			hbn(pv.EquipmentType.Shoes, njw.outfit.Shoes?.Id);
		}
		if (EventSystem.current.currentSelectedGameObject == racketFrameSelect.gameObject)
		{
			hbn(pv.EquipmentType.Racket, njw.outfit.Racket?.Id);
		}
		if (EventSystem.current.currentSelectedGameObject == gripSelect.gameObject)
		{
			hbn(pv.EquipmentType.Grip, njw.outfit.GripColor?.ToString());
		}
		if (EventSystem.current.currentSelectedGameObject == stringSelect.gameObject)
		{
			hbn(pv.EquipmentType.String, njw.outfit.StringColor?.ToString());
		}
	}

	private bool hbj()
	{
		if (pv.mtl.Contains(njz.Value))
		{
			return false;
		}
		int num = equipmentList.pwu;
		List<pv.pm> list = nka;
		pv.pm pm = ((list != null && list.Count > num) ? nka[num] : null);
		if (pm == null)
		{
			return false;
		}
		if (na.fil(njz.Value, pm.Id))
		{
			return !na.fim(njz.Value, pm.Id);
		}
		return false;
	}

	private void hbk(InputAction.CallbackContext a)
	{
		if (this.gvq())
		{
			if (njz.HasValue)
			{
				AudioManager.fjj();
				equipmentSelectionCard.FadeOut();
				ptz.FadeIn();
				njz = null;
				hbh();
			}
			else if (statsCard.ptr)
			{
				njw.stats = statsCard.Stats;
				AudioManager.fjj();
				statsCard.FadeOut();
				appearanceCard.FadeIn();
			}
			else if (racketCard.ptr)
			{
				AudioManager.fjj();
				racketCard.FadeOut();
				appearanceCard.FadeIn();
				charactersPreview.hci(nkb);
				charactersPreview.RightCharacter.gzr(200f);
			}
			else if (clothingCard.ptr)
			{
				AudioManager.fjj();
				clothingCard.FadeOut();
				appearanceCard.FadeIn();
			}
			else if (headCard.ptr)
			{
				AudioManager.fjj();
				headCard.FadeOut();
				appearanceCard.FadeIn();
				charactersPreview.hci(nkb);
				charactersPreview.RightCharacter.gzr(200f);
			}
		}
	}

	private void hbl()
	{
		Func<pv.EquipmentType, bool> func = delegate(pv.EquipmentType a)
		{
			uq uq = new uq();
			uq.njp = a;
			return Career.Current != null && Career.Current.UnlockedEquipments.Any(uq.gzz);
		};
		topBadge.gameObject.SetActive(func(pv.EquipmentType.Top));
		bottomBadge.gameObject.SetActive(func(pv.EquipmentType.Bottom));
		shoesBadge.gameObject.SetActive(func(pv.EquipmentType.Shoes));
		racketFrameBadge.gameObject.SetActive(func(pv.EquipmentType.Racket));
		racketBadge.gameObject.SetActive(racketFrameBadge.gameObject.activeSelf);
		clothingBadge.gameObject.SetActive(topBadge.gameObject.activeSelf || bottomBadge.gameObject.activeSelf || shoesBadge.gameObject.activeSelf);
	}

	private void hbm(int a)
	{
		List<pv.pm> list = nka;
		pv.pm njr = ((list != null && list.Count > a) ? nka[a] : null);
		Color? color = ((pv.mtk.Count > a) ? new Color?(pv.mtk[a]) : ((Color?)null));
		if (njr != null)
		{
			bool num = na.fil(njz.Value, njr.Id);
			CareerUnlockedEquipment careerUnlockedEquipment = Career.Current?.UnlockedEquipments.Find((CareerUnlockedEquipment careerUnlockedEquipment2) => careerUnlockedEquipment2.Type == njz && careerUnlockedEquipment2.Id == njr.Id);
			if (careerUnlockedEquipment != null && careerUnlockedEquipment.Unread)
			{
				careerUnlockedEquipment.Unread = false;
				equipmentList.transform.GetChild(equipmentList.pwu).GetComponent<EquipmentItem>().hdq();
				hbl();
			}
			if (num && !na.fim(njz.Value, njr.Id))
			{
				return;
			}
		}
		switch (njz)
		{
		case pv.EquipmentType.Top:
			njx.outfit.Top = njr as pv.pn;
			break;
		case pv.EquipmentType.Bottom:
			njx.outfit.Bottom = njr as pv.po;
			break;
		case pv.EquipmentType.Shoes:
			njx.outfit.Shoes = njr as pv.pp;
			break;
		case pv.EquipmentType.Racket:
			njx.outfit.Racket = njr as pv.pq;
			break;
		case pv.EquipmentType.Socks:
			njx.outfit.SocksColor = color.Value;
			break;
		case pv.EquipmentType.Grip:
			njx.outfit.GripColor = color.Value;
			break;
		case pv.EquipmentType.String:
			njx.outfit.StringColor = color.Value;
			break;
		}
		charactersPreview.RightCharacter.gzp(njx);
	}

	private void hbn(pv.EquipmentType a, string b)
	{
		njz = a;
		njx = njw.fth();
		equipmentCardTitle.poz = new LocalizedString("MainMenu_CharacterCreation", pv.fzo(a));
		AudioManager.fjj();
		if (racketCard.ptr)
		{
			racketCard.FadeOut();
		}
		if (clothingCard.ptr)
		{
			clothingCard.FadeOut();
		}
		if (appearanceCard.ptr)
		{
			appearanceCard.FadeOut();
		}
		equipmentSelectionCard.FadeIn();
		equipmentList.transform.gvh();
		int num = 0;
		if (pv.mtl.Contains(a))
		{
			foreach (Color item in pv.mtk)
			{
				UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/Career/ColorItem"), equipmentList.transform).transform.Find("Color").GetComponent<Image>().color = item;
			}
			num = pv.mtk.FindIndex((Color color) => color.ToString() == b);
		}
		else
		{
			nka = pv.fzn(a, njw.gender).ToList();
			if (puf != null && a == pv.EquipmentType.Top)
			{
				nka.Insert(0, puf.Outfit.Top);
			}
			if (puf != null && a == pv.EquipmentType.Bottom && puf.Outfit.Bottom.Id.StartsWith("Country_"))
			{
				nka.Insert(0, puf.Outfit.Bottom);
			}
			foreach (pv.pm nju in nka)
			{
				EquipmentItem equipmentItem = UnityEngine.Object.Instantiate(EquipmentItem.puy, equipmentList.transform);
				bool num2 = na.fil(a, nju.Id);
				equipmentItem.hdp(c: num2 && !na.fim(a, nju.Id), d: (num2 ? Career.Current?.UnlockedEquipments.Find((CareerUnlockedEquipment careerUnlockedEquipment) => careerUnlockedEquipment.Type == a && careerUnlockedEquipment.Id == nju.Id) : null)?.Unread ?? false, a: a, b: nju);
			}
			num = nka.FindIndex((pv.pm pm) => pm.Id == b);
		}
		if (num == -1)
		{
			num = 0;
		}
		equipmentList.pwu = num;
	}

	[CompilerGenerated]
	private bool hbo(CharacterInfo a)
	{
		return a.id == njw.id;
	}

	[CompilerGenerated]
	private string hbp(int a, int b)
	{
		return this.gvr("MainMenu_CharacterCreation", "HaircutX", b + 1);
	}

	[CompilerGenerated]
	private string hbq(int a, int b)
	{
		return this.gvr("MainMenu_CharacterCreation", "BeardX", b + 1);
	}
}
