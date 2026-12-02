using System;

namespace PanelLoop.Core.Cloud;

internal static class BuildSeal
{
	public const string Release = "1.2.7";

	private const string Secret64 = "OpLtLEn2WYyPmSaQFJHkH9lN9IF/JO4nzhqCd94p+F8=";

	public static byte[] Secret => Convert.FromBase64String(_003CModule_003E.smethod_6<string>(76641998));
}
