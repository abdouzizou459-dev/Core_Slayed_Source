using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace PanelLoop.Core.Tac;

public static class TacBenchmark
{
	public const int Seconds = 60;

	internal static string? FileForTests;

	public static string ResultPath => FileForTests ?? Path.Combine(Path.GetDirectoryName(TacPictureQuality.FilePath), _003CModule_003E.smethod_2<string>(1824171689));

	public static int NewId(int current)
	{
		DateTime utcNow = DateTime.UtcNow;
		int num3 = default;
		while (true)
		{
			int num = 1893876585;
			while (true)
			{
				uint num2;
				int num4;
				switch ((num2 = (uint)(num ^ 0x3B18D634)) % 4)
				{
				case 1u:
				{
					num3 = (int)(utcNow.Ticks / 10000000L % 99998L) + 1;
					int num5;
					if (num3 == current)
					{
						num4 = 657081745;
						num5 = 657081745;
					}
					else
					{
						num4 = 184696288;
						num5 = 184696288;
					}
					goto IL_0041;
				}
				case 0u:
					break;
				default:
					return num3 % 99998 + 1;
				case 3u:
					return num3;
				}
				break;
				IL_0041:
				num = num4 ^ ((int)num2 * -271237425);
			}
		}
	}

	public static int Start(bool pro)
	{
		PictureQuality pictureQuality = TacPictureQuality.Load();
		int num = NewId(pictureQuality.Bench);
		TacPictureQuality.Save(pictureQuality with
		{
			Bench = num
		}, pro);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
		while (true)
		{
			int num2 = 1289120308;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x572FF3A9)) % 6)
				{
				case 4u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-2108850793));
					defaultInterpolatedStringHandler.AppendFormatted(60);
					num2 = 776551144;
					continue;
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1683946002));
					num2 = 1995088201;
					continue;
				case 2u:
					TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
					num2 = ((int)num3 * -151266186) ^ -1862008716;
					continue;
				case 1u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-758636474));
					defaultInterpolatedStringHandler.AppendFormatted(num);
					num2 = 1269090575;
					continue;
				case 0u:
					break;
				default:
					return num;
				}
				break;
			}
		}
	}

	public static BenchResult? Last()
	{
		BenchResult result = default;
		try
		{
			if (!File.Exists(ResultPath))
			{
				goto IL_0031;
			}
			goto IL_02c5;
			IL_0031:
			int num = -321188366;
			goto IL_0276;
			IL_0276:
			string[] array = default;
			int num3 = default;
			Dictionary<string, string> v = default;
			string text = default;
			int num4 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1437341505)) % 15)
				{
				case 13u:
					array = File.ReadAllLines(ResultPath);
					num3 = 0;
					num = ((int)num2 * -1990890013) ^ 0x192B3187;
					continue;
				case 12u:
					break;
				case 10u:
					goto IL_003b;
				case 9u:
					v[text.Substring(0, num4).Trim()] = text.Substring(num4 + 1).Trim();
					num = ((int)num2 * -1365704145) ^ 0x48718FD7;
					continue;
				case 8u:
					num3++;
					num = -1537391974;
					continue;
				case 7u:
					goto IL_00a8;
				case 5u:
					result = new BenchResult(smethod_1(_003CModule_003E.smethod_3<string>(-779831620)), v.GetValueOrDefault(_003CModule_003E.smethod_6<string>(-1378177451), ""), smethod_0(_003CModule_003E.smethod_4<string>(1880749016)), smethod_1(_003CModule_003E.smethod_4<string>(-1692349227)), smethod_0(_003CModule_003E.smethod_6<string>(-840678041)), smethod_0(_003CModule_003E.smethod_5<string>(-1311069086)), smethod_0(_003CModule_003E.smethod_2<string>(-63957830)), smethod_0(_003CModule_003E.smethod_4<string>(-1199020851)), smethod_0(_003CModule_003E.smethod_5<string>(-472096025)), smethod_0(_003CModule_003E.smethod_5<string>(-658534483)), smethod_1(_003CModule_003E.smethod_3<string>(1823032015), -1), smethod_1(_003CModule_003E.smethod_6<string>(435440139), -1), v.GetValueOrDefault(_003CModule_003E.smethod_5<string>(-2256557), ""), v.GetValueOrDefault(_003CModule_003E.smethod_5<string>(460096265), ""));
					num = -2049013756;
					continue;
				case 4u:
					goto IL_01fa;
				case 3u:
				{
					int num5;
					int num6;
					if (num4 <= 0)
					{
						num5 = 1869642022;
						num6 = 1869642022;
					}
					else
					{
						num5 = 1142478816;
						num6 = 1142478816;
					}
					num = num5 ^ ((int)num2 * -850806752);
					continue;
				}
				case 2u:
					result = null;
					num = ((int)num2 * -1504907448) ^ 0x42491FE6;
					continue;
				case 0u:
					text = array[num3];
					num4 = text.IndexOf('=');
					num = -1128069180;
					continue;
				default:
					goto end_IL_0000;
				case 11u:
					goto IL_02c5;
				case 1u:
					goto end_IL_0000;
				case 6u:
					goto end_IL_0000;
				case 14u:
					result = null;
					goto end_IL_0000;
				}
				break;
				IL_01fa:
				int num7;
				if (smethod_1(_003CModule_003E.smethod_3<string>(-779831620)) > 0)
				{
					num = -440815042;
					num7 = -440815042;
				}
				else
				{
					num = -412331324;
					num7 = -412331324;
				}
				continue;
				IL_00a8:
				int num8;
				if (smethod_0(_003CModule_003E.smethod_6<string>(-840678041)) <= 0.0)
				{
					num = -412331324;
					num8 = -412331324;
				}
				else
				{
					num = -291723597;
					num8 = -291723597;
				}
				continue;
				IL_003b:
				int num9;
				if (num3 >= array.Length)
				{
					num = -534835390;
					num9 = -534835390;
				}
				else
				{
					num = -1478258019;
					num9 = -1478258019;
				}
			}
			goto IL_0031;
			IL_02c5:
			v = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			num = -413564352;
			goto IL_0276;
			end_IL_0000:;
		}
		catch (IOException)
		{
			while (true)
			{
				IL_0316:
				int num10 = -413246877;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num10 ^ -1437341505)) % 3)
					{
					case 2u:
						goto IL_02e8;
					default:
						goto end_IL_02f8;
					case 0u:
						break;
					case 1u:
						goto end_IL_02f8;
					}
					goto IL_0316;
					IL_02e8:
					result = null;
					num10 = ((int)num2 * -230495720) ^ 0x4C116FE5;
					continue;
					end_IL_02f8:
					break;
				}
				break;
			}
		}
		catch (UnauthorizedAccessException)
		{
			result = null;
		}
		return result;
	}
}
