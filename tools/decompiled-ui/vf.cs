using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
public static class vf
{
	private static Sprite pwa => Resources.Load<Sprite>("Images/Medals/Placeholder");

	private static Sprite pwb => Resources.Load<Sprite>("Images/Medals/Bronze");

	private static Sprite pwc => Resources.Load<Sprite>("Images/Medals/Silver");

	private static Sprite pwd => Resources.Load<Sprite>("Images/Medals/Gold");

	private static Sprite pwe => Resources.Load<Sprite>("Images/MedalsSmall/Placeholder");

	private static Sprite pwf => Resources.Load<Sprite>("Images/MedalsSmall/Bronze");

	private static Sprite pwg => Resources.Load<Sprite>("Images/MedalsSmall/Silver");

	private static Sprite pwh => Resources.Load<Sprite>("Images/MedalsSmall/Gold");

	public static Sprite hhl(MedalType? a)
	{
		return a switch
		{
			MedalType.Bronze => pwb, 
			MedalType.Silver => pwc, 
			MedalType.Gold => pwd, 
			_ => pwa, 
		};
	}

	public static Sprite hhq(MedalType? a)
	{
		return a switch
		{
			MedalType.Bronze => pwf, 
			MedalType.Silver => pwg, 
			MedalType.Gold => pwh, 
			_ => throw new NotImplementedException(), 
		};
	}
}
