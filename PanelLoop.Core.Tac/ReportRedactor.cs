using System;
using System.Text.RegularExpressions;

namespace PanelLoop.Core.Tac;

public static class ReportRedactor
{
	private static readonly Regex Email = new Regex(_003CModule_003E.smethod_4<string>(2035553128), RegexOptions.Compiled);

	private static readonly Regex Secret;

	private static readonly Regex LongHex;

	public static string Redact(string text, string? userName = null, string? profile = null)
	{
		if (userName == null)
		{
			goto IL_0132;
		}
		goto IL_0180;
		IL_0132:
		int num = 759466439;
		goto IL_0137;
		IL_0137:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x24940642)) % 10)
			{
			case 9u:
				break;
			case 8u:
				text = Regex.Replace(text, Regex.Escape(userName), _003CModule_003E.smethod_3<string>(731075546), RegexOptions.IgnoreCase);
				num = 448012525;
				continue;
			case 5u:
				profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
				num = (int)(num2 * 1618512867) ^ -154474604;
				continue;
			case 4u:
				text = Email.Replace(text, _003CModule_003E.smethod_4<string>(-130054031));
				text = Secret.Replace(text, (Match m) => m.Groups[1].Value + m.Groups[3].Value + m.Groups[4].Value + _003CModule_003E.smethod_3<string>(1692115656));
				num = 921130023;
				continue;
			case 3u:
				userName = Environment.UserName;
				num = (int)(num2 * 128531413) ^ -2145455531;
				continue;
			case 2u:
				text = text.Replace(profile, _003CModule_003E.smethod_3<string>(-2015888101), StringComparison.OrdinalIgnoreCase);
				num = 1699585170;
				continue;
			case 1u:
				goto IL_00f9;
			case 0u:
				goto end_IL_0137;
			case 6u:
				goto IL_0180;
			default:
				return text;
			}
			int num3;
			if (profile.Length > 3)
			{
				num = 87012614;
				num3 = 87012614;
			}
			else
			{
				num = 1699585170;
				num3 = 1699585170;
			}
			continue;
			IL_00f9:
			text = LongHex.Replace(text, _003CModule_003E.smethod_3<string>(1014380995));
			int num4;
			if (userName.Length < 3)
			{
				num = 448012525;
				num4 = 448012525;
			}
			else
			{
				num = 1136055092;
				num4 = 1136055092;
			}
			continue;
			end_IL_0137:
			break;
		}
		goto IL_0132;
		IL_0180:
		int num5;
		if (profile == null)
		{
			num = 464253225;
			num5 = 464253225;
		}
		else
		{
			num = 503159669;
			num5 = 503159669;
		}
		goto IL_0137;
	}

	static ReportRedactor()
	{
		while (true)
		{
			int num = 1468944065;
			while (true)
			{
				switch ((uint)(num ^ 0x2AD95AA7) % 3u)
				{
				case 1u:
					goto IL_0017;
				case 0u:
					break;
				default:
					LongHex = new Regex(_003CModule_003E.smethod_3<string>(230202850), RegexOptions.Compiled);
					return;
				}
				break;
				IL_0017:
				Secret = new Regex(_003CModule_003E.smethod_3<string>(-1818673495), RegexOptions.Compiled);
				num = 1751481372;
			}
		}
	}
}
