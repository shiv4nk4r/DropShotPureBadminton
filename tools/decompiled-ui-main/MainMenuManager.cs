using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Assets.Scripts.UI;
using Assets.Scripts.Utils;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Obfuscate Serializeable Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
[NotObfuscatedCause("Namespace: MonoBehaviour obfuscation is deactivated - Obfuscator Free is used.")]
public class MainMenuManager : MonoBehaviour
{
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class beh
	{
		public qb.qa olj;

		internal void jhf()
		{
			olj.gac();
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bei
	{
		public Task olk;

		internal bool jhg()
		{
			return olk.IsCompleted;
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bej
	{
		public string oll;

		public MainMenuManager olm;

		internal async void jhh()
		{
			pw.fzv(oll);
			TournamentLoadMenuManager tournamentLoadMenuManager = olm.tournamentLoadMenuManager;
			tournamentLoadMenuManager.jkj(await Task.Run((Func<Dictionary<string, rx>>)pw.fzx));
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bek
	{
		public string oln;

		public MainMenuManager olo;

		internal async void jhi()
		{
			pw.fzv(oln);
			CareerLoadMenuManager careerLoadMenuManager = olo.careerLoadMenuManager;
			careerLoadMenuManager.jdt(await Task.Run((Func<Dictionary<string, nc>>)pw.fzz));
		}
	}

	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
	private sealed class bel
	{
		public List<int> olp;

		internal bool jhj(MatchSettings.PlayerSettings a)
		{
			if (a.DeviceId.HasValue)
			{
				return olp.Contains(a.DeviceId.Value);
			}
			return false;
		}
	}

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private AnimatedPanel homeMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private MatchTypeMenuManager matchTypeMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TeamMenuManager teamMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CharacterMenuManager characterMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CharacterCustomizationPanel careerCharacterCreationMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CharacterCustomizationPanel onlineCharacterCreationMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private StartMenuManager startMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TournamentLoadMenuManager tournamentLoadMenuManager;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CareerLoadMenuManager careerLoadMenuManager;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TournamentSelectionMenuManager tournamentSelectionMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private TournamentCategoryMenuManager tournamentCategoryMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private SettingsMenuManager settingsMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private CreditsMenuManager creditsMenu;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private AnimatedPanel characterImage;

	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field has a 'SerializeField' attribute and therefore is serializeable. The disabled setting 'Obfuscate SerializeAble Fields' deactivates obfuscation this field.")]
	private AnimatedPanel fadeCanvas;

	private bool ome;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CharactersPreviewScene CharactersPreview;

	private static bool omf;

	private Stack<string> omg = new Stack<string>();

	private bool omh;

	private string omi;

	private static CharacterInfo qch => new CharacterInfo
	{
		firstName = "",
		lastName = "",
		gender = "m",
		country = "CHN",
		birthDate = new DateTime(2026, 1, 1).AddYears(-19),
		leftHanded = false,
		stats = CharacterStats.pne,
		outfit = Countries.fxw("CHN").Outfit
	};

	private static CharacterInfo qci => new CharacterInfo
	{
		lastName = "",
		gender = "m",
		birthDate = new DateTime(2026, 1, 1).AddYears(-19),
		leftHanded = false,
		country = "CHN",
		stats = CharacterStats.pnd,
		outfit = CharacterOutfit.ftt("CHN")
	};

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (!omf)
		{
			StartCoroutine(jhz());
		}
		else
		{
			this.gvt(0.5f, delegate
			{
				jie(a: true);
			});
		}
		qq.mwv = null;
		RefreshRateManager.gjx();
		if (Tournament.Current != null || Career.Current != null)
		{
			MatchSettings.Current = MatchSettings.gcy();
			Tournament.Current = null;
			Career.Current = null;
		}
	}

	private IEnumerator jhz()
	{
		rp.gkf();
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		_ = ru.pri;
		nb.fiq();
		ph.fye();
		if (!string.IsNullOrEmpty(rg.pqz) && rg.pqz != LocalizationSettings.SelectedLocale.Identifier.Code)
		{
			Locale locale = LocalizationSettings.AvailableLocales.Locales.Find((Locale a) => a.Identifier.Code == rg.pqz);
			if (locale != null)
			{
				LocalizationSettings.SelectedLocale = locale;
			}
		}
		List<qb.qa> list = qb.gae();
		if (list.Count > 0)
		{
			Debug.Log($"Found {list.Count} files to migrate. Start migration...");
			int num = 0;
			LoadingModal loadingModal = LoadingModal.Open(this.gvr("Global", "MigratingSaveFiles", 1, list.Count));
			yield return new WaitForEndOfFrame();
			foreach (qb.qa olj in list)
			{
				loadingModal.MessageText.text = this.gvr("Global", "MigratingSaveFiles", num + 1, list.Count);
				Task olk = Task.Run(delegate
				{
					olj.gac();
				});
				yield return new WaitUntil(() => olk.IsCompleted, TimeSpan.FromSeconds(60.0), delegate
				{
				});
				num++;
			}
			loadingModal.Close();
			Debug.Log("Migration of save files done");
		}
		if (pl.pop != null)
		{
			wh.Initialize();
		}
		omf = true;
		if (!rg.mzg && (rg.mzh ?? "0.0.0").CompareTo("1.2.0") == -1)
		{
			omg.Push(this.gvr("Global", "StartNotif-v1.2.0-NewIntensityFeature"));
		}
		if (omg.Any())
		{
			jif();
			yield break;
		}
		yield return new WaitForSeconds(0.5f);
		jie(a: true);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		OnlineMaintenance.oas += jin;
		OnlineSessionReplaced.ofg += jio;
		qe.pox.pob.performed += jic;
		qe.pox.poc.performed += jib;
		qe.pox.poa.performed += jia;
		qe.pow.pno.performed += jid;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		OnlineMaintenance.oas -= jin;
		OnlineSessionReplaced.ofg -= jio;
		qe.pox.pob.performed -= jic;
		qe.pox.poc.performed -= jib;
		qe.pox.poa.performed -= jia;
		qe.pow.pno.performed -= jid;
	}

	private void jia(InputAction.CallbackContext a)
	{
		if (!this.gvq())
		{
			return;
		}
		if (tournamentLoadMenuManager.ptr && tournamentLoadMenuManager.qcu != null)
		{
			string oll = tournamentLoadMenuManager.qcu;
			SimpleModal.hja(this.gvr("MainMenu", "DeleteSaveModal"), async delegate
			{
				pw.fzv(oll);
				TournamentLoadMenuManager tournamentLoadMenuManager = this.tournamentLoadMenuManager;
				tournamentLoadMenuManager.jkj(await Task.Run((Func<Dictionary<string, rx>>)pw.fzx));
			});
		}
		else if (careerLoadMenuManager.ptr && careerLoadMenuManager.qbr != null)
		{
			string oln = careerLoadMenuManager.qbr;
			SimpleModal.hja(this.gvr("MainMenu", "DeleteSaveModal"), async delegate
			{
				pw.fzv(oln);
				CareerLoadMenuManager careerLoadMenuManager = this.careerLoadMenuManager;
				careerLoadMenuManager.jdt(await Task.Run((Func<Dictionary<string, nc>>)pw.fzz));
			});
		}
	}

	private void jib(InputAction.CallbackContext a)
	{
		if (!this.gvq())
		{
			return;
		}
		if (startMenu.ptr)
		{
			AudioManager.fjj();
			startMenu.SlideRightFadeOut();
			if (rg.pqp == rg.PlayModes.Career)
			{
				careerCharacterCreationMenu.SlideLeftFadeIn();
			}
			else
			{
				characterMenu.SlideLeftFadeIn();
			}
		}
		else if (characterMenu.ptr)
		{
			if (characterMenu.qbx)
			{
				AudioManager.fjj();
				characterMenu.SlideRightFadeOut();
				if (rg.pqp == rg.PlayModes.Tournament && !Tournament.gnv(rg.pqh))
				{
					tournamentCategoryMenu.SlideLeftFadeIn();
				}
				else
				{
					teamMenu.SlideLeftFadeIn();
				}
			}
		}
		else if (teamMenu.ptr)
		{
			AudioManager.fjj();
			teamMenu.SlideRightFadeOut();
			if (rg.pqp == rg.PlayModes.Tournament)
			{
				tournamentCategoryMenu.SlideLeftFadeIn();
			}
			else
			{
				matchTypeMenu.SlideLeftFadeIn();
			}
		}
		else if (matchTypeMenu.ptr)
		{
			AudioManager.fjj();
			matchTypeMenu.SlideRightFadeOut();
			jie(a: true);
		}
		else if (tournamentCategoryMenu.ptr)
		{
			AudioManager.fjj();
			tournamentCategoryMenu.FadeOut();
			tournamentSelectionMenu.SlideLeftFadeIn();
		}
		else if (tournamentSelectionMenu.ptr)
		{
			AudioManager.fjj();
			tournamentSelectionMenu.FadeOut();
			jie(a: true);
		}
		else if (tournamentLoadMenuManager.ptr)
		{
			AudioManager.fjj();
			tournamentLoadMenuManager.FadeOut();
			jie(a: true);
		}
		else if (careerCharacterCreationMenu.ptr && careerCharacterCreationMenu.pua)
		{
			AudioManager.fjj();
			careerCharacterCreationMenu.FadeOut();
			jie(a: true);
		}
		else if (careerLoadMenuManager.ptr)
		{
			AudioManager.fjj();
			careerLoadMenuManager.FadeOut();
			jie(a: true);
		}
		else if (onlineCharacterCreationMenu.ptr && onlineCharacterCreationMenu.pua)
		{
			AudioManager.fjj();
			onlineCharacterCreationMenu.FadeOut();
			jis();
		}
		else if (settingsMenu.ptr)
		{
			AudioManager.fjj();
			settingsMenu.jjj();
			settingsMenu.SlideRightFadeOut();
			jie(a: true);
		}
		else if (creditsMenu.ptr)
		{
			AudioManager.fjj();
			creditsMenu.SlideRightFadeOut();
			jie(a: true);
		}
	}

	private void jic(InputAction.CallbackContext a)
	{
		if (!this.gvq())
		{
			return;
		}
		if (startMenu.ptr)
		{
			qc settings = new qc
			{
				WinningSets = rg.pqi,
				SetPoints = rg.pqj,
				Difficulty = rg.pqk
			};
			if (rg.pqp == rg.PlayModes.Tournament)
			{
				TournamentParticipant playerParticipant = (Tournament.gnv(rg.pqh) ? new TournamentParticipant(new PairInfo
				{
					characterId1 = MatchSettings.Current.TeamA.PlayerA.CharacterInfo.id,
					characterId2 = MatchSettings.Current.TeamA.PlayerB.CharacterInfo.id
				}) : new TournamentParticipant(MatchSettings.Current.TeamA.PlayerA.CharacterInfo));
				Tournament.Current = new Tournament(tg.gri(rg.pqg), rg.pqh, playerParticipant, placePlayerInSecondPosition: true);
				Tournament.Current.Settings = settings;
				wh.hqm("StartTournamentOff", new Dictionary<string, object>
				{
					{
						"TournamentType",
						rg.pqg.ToString()
					},
					{
						"Category",
						rg.pqh.ToString()
					}
				});
				SceneManager.LoadScene("TournamentMenu");
				return;
			}
			if (rg.pqp == rg.PlayModes.Career)
			{
				CharacterInfo characterInfo = MatchSettings.Current.TeamA.PlayerA.CharacterInfo;
				Career.Current = new Career(characterInfo, settings);
				wh.hqm("StartCareer", new Dictionary<string, object>
				{
					{ "ModelId", characterInfo.modelId },
					{ "Country", characterInfo.country },
					{ "Gender", characterInfo.gender }
				});
				LoadingScreen.hgw("CareerMenu");
				return;
			}
			MatchSettings.Current.Stadium = rg.pqe;
			MatchSettings.Current.WinningSets = rg.pqi;
			MatchSettings.Current.SetPoints = rg.pqj;
			MatchSettings.Current.Difficulty = rg.pqk;
			MatchSettings.Current.GameSpeed = rg.pql;
			MatchSettings.Current.PlacementAssistance = rg.pqm;
			MatchSettings.Current.ShuttleTrajectory = rg.pqn;
			wh.hqn("StartMatch");
			if (rg.pqu)
			{
				AudioManager.fjj();
				startMenu.FadeOut();
				SimpleModal.hiz(this.gvr("MainMenu", "FirstMatchModal"), jig, StartMatch, d: true, delegate
				{
					startMenu.FadeIn();
				});
			}
			else
			{
				StartMatch();
			}
		}
		else if (characterMenu.ptr)
		{
			if (characterMenu.qbw)
			{
				AudioManager.fjj();
				characterMenu.Save();
				characterMenu.SlideLeftFadeOut();
				startMenu.SlideRightFadeIn();
			}
		}
		else if (teamMenu.ptr)
		{
			if (teamMenu.TeamsSelection.pxf)
			{
				AudioManager.fjj();
				teamMenu.TeamsSelection.Save();
				Action action = delegate
				{
					teamMenu.SlideLeftFadeOut();
					characterMenu.SlideRightFadeIn();
				};
				List<int> olp = (from inputDevice in InputSystem.devices
					where inputDevice is Keyboard
					select inputDevice.deviceId).ToList();
				if (MatchSettings.Current.ppk.Any((MatchSettings.PlayerSettings playerSettings) => playerSettings.DeviceId.HasValue && olp.Contains(playerSettings.DeviceId.Value)))
				{
					SimpleModal.hjb(this.gvr("MainMenu", "PreferGamepadModal"), action);
				}
				else
				{
					action();
				}
			}
		}
		else if (matchTypeMenu.ptr)
		{
			AudioManager.fjj();
			MatchSettings.Current.IsDouble = matchTypeMenu.qcj;
			matchTypeMenu.SlideLeftFadeOut();
			teamMenu.SlideRightFadeIn();
		}
		else if (tournamentCategoryMenu.ptr)
		{
			AudioManager.fjj();
			rg.pqh = tournamentCategoryMenu.qcr;
			tournamentCategoryMenu.SlideLeftFadeOut();
			if (Tournament.gnv(rg.pqh))
			{
				MatchSettings.Current.IsDouble = true;
				teamMenu.SlideRightFadeIn();
			}
			else
			{
				MatchSettings.Current.IsDouble = false;
				MatchSettings.Current.gdd();
				characterMenu.SlideRightFadeIn();
			}
		}
		else if (tournamentSelectionMenu.ptr)
		{
			AudioManager.fjj();
			tournamentSelectionMenu.SlideLeftFadeOut();
			tournamentCategoryMenu.SlideRightFadeIn();
		}
		else if (tournamentLoadMenuManager.ptr)
		{
			if (tournamentLoadMenuManager.qcu != null)
			{
				StartCoroutine(jii(tournamentLoadMenuManager.qcu));
				return;
			}
			AudioManager.fjj();
			tournamentLoadMenuManager.SlideLeftFadeOut();
			tournamentSelectionMenu.SlideRightFadeIn();
		}
		else if (careerCharacterCreationMenu.ptr)
		{
			if (careerCharacterCreationMenu.pty)
			{
				if (!careerCharacterCreationMenu.Validate(displayErrorModal: true))
				{
					AudioManager.fjl();
					return;
				}
				AudioManager.fjj();
				careerCharacterCreationMenu.njw.id = "1";
				MatchSettings.Current.TeamA.PlayerA.CharacterInfo = careerCharacterCreationMenu.njw;
				careerCharacterCreationMenu.SlideLeftFadeOut();
				startMenu.SlideRightFadeIn();
			}
		}
		else if (careerLoadMenuManager.ptr)
		{
			if (careerLoadMenuManager.qbr != null)
			{
				StartCoroutine(jik(careerLoadMenuManager.qbr));
				return;
			}
			AudioManager.fjj();
			MatchSettings.Current.gdd();
			AudioManager.fjj();
			careerLoadMenuManager.SlideLeftFadeOut();
			if (careerCharacterCreationMenu.njw == null)
			{
				careerCharacterCreationMenu.njw = qch;
			}
			careerCharacterCreationMenu.SlideRightFadeIn();
		}
		else if (onlineCharacterCreationMenu.ptr)
		{
			if (onlineCharacterCreationMenu.pty)
			{
				if (!onlineCharacterCreationMenu.Validate(displayErrorModal: true))
				{
					AudioManager.fjl();
					return;
				}
				AudioManager.fjj();
				jiq();
			}
		}
		else if (settingsMenu.ptr)
		{
			AudioManager.fjj();
			settingsMenu.jjk();
			settingsMenu.SlideRightFadeOut();
			homeMenu.SlideLeftFadeIn();
			characterImage.SlideRightFadeIn();
		}
	}

	private void jid(InputAction.CallbackContext a)
	{
	}

	private void jie(bool a)
	{
		if (a)
		{
			homeMenu.SlideLeftFadeIn();
			characterImage.SlideRightFadeIn();
		}
		else
		{
			homeMenu.SlideLeftFadeOut();
			characterImage.SlideRightFadeOut();
		}
	}

	private void jif()
	{
		if (omg.Any())
		{
			SimpleModal.hjb(omg.Pop(), jif, c: true, new SimpleModal.vk
			{
				nnp = 800f,
				nnq = 400f,
				nnr = TextAlignmentOptions.Left
			});
		}
		else
		{
			jie(a: true);
		}
	}

	public void jig()
	{
		rg.pqv = true;
		rg.pqw = rg.AfterTutorialAction.LaunchMatch;
		StartMatch("Gymnasium");
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void StartMatch()
	{
		StartMatch(null);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void StartMatch(string stadium = null)
	{
		if (!ome)
		{
			ome = true;
			if (string.IsNullOrEmpty(stadium))
			{
				stadium = rn.gkc(MatchSettings.Current.Stadium);
			}
			rg.pqu = false;
			AudioManager.fjk();
			LoadingScreen.hgw(stadium);
		}
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OpenStartMenu()
	{
		AudioManager.fjj();
		rg.pqp = rg.PlayModes.Quick;
		jie(a: false);
		matchTypeMenu.SlideRightFadeIn();
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void StartTutorial()
	{
		wh.hqk("StartTutorial");
		rg.pqv = true;
		rg.pqw = rg.AfterTutorialAction.BackToMenu;
		StartMatch("Gymnasium");
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void StartTournament()
	{
		jih();
	}

	private async void jih()
	{
		AudioManager.fjj();
		rg.pqp = rg.PlayModes.Tournament;
		jie(a: false);
		Dictionary<string, rx> dictionary = await Task.Run((Func<Dictionary<string, rx>>)pw.fzx);
		if (dictionary.Any())
		{
			tournamentLoadMenuManager.jkj(dictionary);
			tournamentLoadMenuManager.SlideRightFadeIn();
		}
		else
		{
			tournamentSelectionMenu.SlideRightFadeIn();
		}
	}

	private IEnumerator jii(string a)
	{
		AudioManager.fjk();
		yield return fadeCanvas.gyh();
		Tournament.Current = pw.fzt(a);
		SceneManager.LoadScene("TournamentMenu");
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void StartCareer()
	{
		jij();
	}

	private async void jij()
	{
		AudioManager.fjj();
		rg.pqp = rg.PlayModes.Career;
		jie(a: false);
		Dictionary<string, nc> dictionary = await Task.Run((Func<Dictionary<string, nc>>)pw.fzz);
		if (dictionary.Any())
		{
			careerLoadMenuManager.jdt(dictionary);
			careerLoadMenuManager.SlideRightFadeIn();
			return;
		}
		MatchSettings.Current.gdd();
		if (careerCharacterCreationMenu.njw == null)
		{
			careerCharacterCreationMenu.njw = qch;
		}
		careerCharacterCreationMenu.SlideRightFadeIn();
	}

	private IEnumerator jik(string a)
	{
		AudioManager.fjk();
		yield return LoadingScreen.pvy.gyh();
		Career.Current = pw.fzs(a);
		Tournament tournament = Career.Current.CurrentRegisteredTournaments.FirstOrDefault((Tournament tournament2) => !tournament2.prq);
		if (tournament != null)
		{
			Tournament.Current = tournament;
			LoadingScreen.hgw("TournamentMenu");
			yield break;
		}
		CareerTrainingScore currentTraining = Career.Current.CurrentTraining;
		if (currentTraining != null && !currentTraining.JustFinished)
		{
			MatchSettings.Current = Career.Current.fmk();
			LoadingScreen.hgw("Gymnasium");
		}
		else
		{
			LoadingScreen.hgw("CareerMenu");
		}
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void OpenOnlineMenu()
	{
		wh.hqk("OpenOnlineMenu");
		AudioManager.fjj();
		jie(a: false);
		jil(a: false);
	}

	private async void jil(bool a)
	{
		LoadingModal loadingModal = LoadingModal.Open(this.gvr("Online", "Connecting"));
		bbc bbc2 = await baz.ikx(a);
		loadingModal.Close();
		omi = null;
		if (bbc2.nyv == OnlineConnectOutcome.Success)
		{
			if (bcs.pzn)
			{
				jim();
			}
			else
			{
				LoadingScreen.hgw("OnlineMenu");
			}
		}
		else
		{
			jit(bbc2);
		}
	}

	private void jim()
	{
		if (onlineCharacterCreationMenu.njw == null)
		{
			onlineCharacterCreationMenu.njw = qci;
		}
		onlineCharacterCreationMenu.njw.lastName = bcs.oee ?? bcs.oes ?? "";
		onlineCharacterCreationMenu.puc = jir;
		onlineCharacterCreationMenu.statsCard.BuildBudget = bcs.oei;
		onlineCharacterCreationMenu.statsCard.BuildStatCap = bcs.oej;
		onlineCharacterCreationMenu.SlideRightFadeIn();
	}

	private void jin(DateTimeOffset? a)
	{
		omi = OnlineMaintenance.ine(a);
	}

	private void jio()
	{
		omi = OnlineSessionReplaced.itr();
	}

	private bool jip()
	{
		if (omi == null)
		{
			return false;
		}
		string a = omi;
		omi = null;
		onlineCharacterCreationMenu.FadeOut();
		OnlineSessionExit.itj();
		bcs.Clear();
		AudioManager.fjl();
		jiu(a);
		return true;
	}

	private async void jiq()
	{
		if (omh)
		{
			return;
		}
		omh = true;
		CharacterStats stats = onlineCharacterCreationMenu.statsCard.Stats ?? CharacterStats.pnd;
		onlineCharacterCreationMenu.njw.stats = stats;
		onlineCharacterCreationMenu.FadeOut();
		LoadingModal loadingModal = LoadingModal.Open(this.gvr("Online", "CharacterSaving"));
		if (bcs.oep)
		{
			string text = await jir(onlineCharacterCreationMenu.njw.lastName);
			if (text != null)
			{
				loadingModal.Close();
				omh = false;
				if (!(this == null) && !jip())
				{
					onlineCharacterCreationMenu.FadeIn();
					AudioManager.fjl();
					SimpleModal.hjb(text);
				}
				return;
			}
		}
		ym ym2 = await bba.ila(stats, onlineCharacterCreationMenu.njw);
		loadingModal.Close();
		omh = false;
		if (!(this == null) && (ym2.nvr == CharacterSetOutcome.Success || !jip()))
		{
			if (ym2.nvr != CharacterSetOutcome.Success)
			{
				onlineCharacterCreationMenu.FadeIn();
			}
			switch (ym2.nvr)
			{
			case CharacterSetOutcome.Success:
				LoadingScreen.hgw("OnlineMenu");
				break;
			case CharacterSetOutcome.NetworkError:
				AudioManager.fjl();
				SimpleModal.hjb(this.gvr("Online", "ErrorNetwork"));
				break;
			default:
				AudioManager.fjl();
				SimpleModal.hjb(this.gvr("Online", "CharacterInvalid"));
				break;
			}
		}
	}

	private async Task<string> jir(string a)
	{
		yn yn2 = await bbe.ilh(a);
		if (yn2.nvu != DisplayNameOutcome.Success && omi != null)
		{
			return omi;
		}
		switch (yn2.nvu)
		{
		case DisplayNameOutcome.Success:
			return null;
		case DisplayNameOutcome.TooShort:
			return this.gvr("Online", "DisplayNameTooShort", 3);
		case DisplayNameOutcome.TooLong:
			return this.gvr("Online", "DisplayNameTooLong", 20);
		case DisplayNameOutcome.InvalidCharacters:
			return this.gvr("Online", "DisplayNameInvalidCharacters");
		case DisplayNameOutcome.Filtered:
			return this.gvr("Online", "DisplayNameFiltered");
		case DisplayNameOutcome.Taken:
			return this.gvr("Online", "DisplayNameTaken");
		case DisplayNameOutcome.RenameTooSoon:
		{
			Locale selectedLocale = LocalizationSettings.SelectedLocale;
			CultureInfo cultureInfo = ((selectedLocale != null) ? selectedLocale.Identifier.CultureInfo : null);
			return this.gvr("Online", "DisplayNameRenameTooSoon", yn2.nvv?.ToLocalTime().ToString("d", cultureInfo));
		}
		default:
			return this.gvr("Online", "ErrorNetwork");
		}
	}

	private void jis()
	{
		OnlineSessionExit.itj();
		bcs.Clear();
		jie(a: true);
	}

	private void jit(bbc a)
	{
		AudioManager.fjl();
		switch (a.nyv)
		{
		case OnlineConnectOutcome.VersionBlocked:
		case OnlineConnectOutcome.CharacterUnreadable:
			jiu(this.gvr("Online", "ErrorVersionBlocked"));
			break;
		case OnlineConnectOutcome.Banned:
		{
			string a2 = (string.IsNullOrEmpty(a.nyw) ? this.gvr("Online", "ErrorBanned") : this.gvr("Online", "ErrorBannedWithReason", a.nyw));
			jiu(a2);
			break;
		}
		case OnlineConnectOutcome.Maintenance:
			jiu(OnlineMaintenance.ine(a.nyx));
			break;
		case OnlineConnectOutcome.AlreadyConnected:
			SimpleModal.hiz(this.gvr("Online", "AlreadyConnected"), delegate
			{
				jil(a: true);
			}, delegate
			{
				jie(a: true);
			});
			break;
		case OnlineConnectOutcome.AlreadyInMatch:
			jiu(this.gvr("Online", "ErrorAlreadyInMatch"));
			break;
		case OnlineConnectOutcome.PlatformUnavailable:
			jiv(this.gvr("Online", "ErrorPlatformUnavailable"));
			break;
		case OnlineConnectOutcome.AuthRejected:
			jiv(this.gvr("Online", "ErrorAuthRejected"));
			break;
		default:
			jiv(this.gvr("Online", "ErrorNetwork"));
			break;
		}
	}

	private void jiu(string a)
	{
		SimpleModal.hiy(a, tp.grz("Global", "Ok").ToUpper(), delegate
		{
			jie(a: true);
		});
	}

	private void jiv(string a)
	{
		SimpleModal.hix(a, this.gvr("Global", "Cancel"), delegate
		{
			jie(a: true);
		}, this.gvr("Global", "Retry"), OpenOnlineMenu);
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void OpenSettingsMenu()
	{
		wh.hqk("OpenSettingsMenu");
		AudioManager.fjj();
		jie(a: false);
		settingsMenu.SlideRightFadeIn();
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void OpenCreditsMenu()
	{
		wh.hqk("OpenCreditsMenu");
		AudioManager.fjj();
		jie(a: false);
		creditsMenu.SlideRightFadeIn();
	}

	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void Exit()
	{
		Debug.Log("Game closed");
		Application.Quit();
	}

	[CompilerGenerated]
	private void jiw()
	{
		jie(a: true);
	}

	[CompilerGenerated]
	private void jix()
	{
		startMenu.FadeIn();
	}

	[CompilerGenerated]
	private void jiy()
	{
		teamMenu.SlideLeftFadeOut();
		characterMenu.SlideRightFadeIn();
	}

	[CompilerGenerated]
	private void jiz()
	{
		jil(a: true);
	}

	[CompilerGenerated]
	private void jja()
	{
		jie(a: true);
	}

	[CompilerGenerated]
	private void jjb()
	{
		jie(a: true);
	}

	[CompilerGenerated]
	private void jjc()
	{
		jie(a: true);
	}
}
