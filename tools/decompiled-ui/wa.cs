using OPS.Obfuscator.Attribute;
using UnityEngine;

[NotObfuscatedCause("Namespace: Obfuscator Free is used.")]
public static class wa
{
	private static Sprite pxn => Resources.Load<Sprite>("Images/Trophies/Placeholder");

	private static Sprite pxo => Resources.Load<Sprite>("Images/Trophies/Bronze");

	private static Sprite pxp => Resources.Load<Sprite>("Images/Trophies/Silver");

	private static Sprite pxq => Resources.Load<Sprite>("Images/Trophies/Gold");

	public static Sprite hop(MedalType? a)
	{
		return a switch
		{
			MedalType.Bronze => pxo, 
			MedalType.Silver => pxp, 
			MedalType.Gold => pxq, 
			_ => pxn, 
		};
	}
}
