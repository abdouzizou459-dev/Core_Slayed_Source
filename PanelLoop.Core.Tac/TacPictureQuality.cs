using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public static class TacPictureQuality
{
	internal static string? FileForTests;

	public static readonly int[] AnisoLevels = new int[4] { 1, 4, 8, 16 };

	public static readonly (int Value, string Name)[] SharpenLevels = new (int, string)[4]
	{
		(0, _003CModule_003E.smethod_4<string>(-424938219)),
		(30, _003CModule_003E.smethod_6<string>(-805482153)),
		(55, _003CModule_003E.smethod_4<string>(-811979535)),
		(80, _003CModule_003E.smethod_5<string>(1371640269))
	};

	public static readonly string[] UpscaleNames = new string[4]
	{
		_003CModule_003E.smethod_4<string>(-424938219),
		_003CModule_003E.smethod_5<string>(-1711477050),
		_003CModule_003E.smethod_4<string>(-31128989),
		_003CModule_003E.smethod_3<string>(2140730942)
	};

	public const int FreeUpscale = 1;

	public static readonly string[] OverlayPositions;

	public static string FilePath => FileForTests ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_5<string>(928004062), _003CModule_003E.smethod_4<string>(258847187));

	public static PictureQuality Load()
	{
		PictureQuality result = default;
		try
		{
			if (!File.Exists(FilePath))
			{
				goto IL_000f;
			}
			goto IL_0132;
			IL_000f:
			int num = -19830600;
			goto IL_0109;
			IL_0109:
			string text = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1469452183)) % 6)
				{
				case 2u:
					break;
				case 1u:
					result = PictureQuality.Tac;
					num = ((int)num2 * -932464749) ^ 0x35F9525;
					continue;
				case 0u:
					result = new PictureQuality(Field(text, _003CModule_003E.smethod_5<string>(1806462043), 1, 1, 16), Field(text, _003CModule_003E.smethod_5<string>(1526804356), 0, 0, 100), Field(text, _003CModule_003E.smethod_3<string>(-1644003100), 0, 0, 1) == 1, Field(text, _003CModule_003E.smethod_5<string>(-1742751421), -1, -1, 1), Field(text, _003CModule_003E.smethod_5<string>(-2022409108), 0, 0, UpscaleNames.Length - 1), Field(text, _003CModule_003E.smethod_3<string>(1386265996), 0, 0, 1) == 1, Field(text, _003CModule_003E.smethod_3<string>(101215155), 0, 0, OverlayPositions.Length - 1), Field(text, _003CModule_003E.smethod_3<string>(733564255), 100, 50, 200), Field(text, _003CModule_003E.smethod_5<string>(-2015526346), 0, 0, 99999));
					num = -807983035;
					continue;
				default:
					goto end_IL_0000;
				case 3u:
					goto IL_0132;
				case 4u:
					goto end_IL_0000;
				case 5u:
					goto end_IL_0000;
				}
				break;
			}
			goto IL_000f;
			IL_0132:
			text = File.ReadAllText(FilePath);
			num = -182771317;
			goto IL_0109;
			end_IL_0000:;
		}
		catch (IOException)
		{
			while (true)
			{
				IL_017b:
				int num3 = -760117334;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -1469452183)) % 3)
					{
					case 1u:
						goto IL_014b;
					default:
						goto end_IL_015e;
					case 2u:
						break;
					case 0u:
						goto end_IL_015e;
					}
					goto IL_017b;
					IL_014b:
					result = PictureQuality.Tac;
					num3 = (int)((num2 * 37659841) ^ 0x1676E514);
					continue;
					end_IL_015e:
					break;
				}
				break;
			}
		}
		catch (UnauthorizedAccessException)
		{
			while (true)
			{
				IL_01b7:
				int num4 = -1340164039;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ -1469452183)) % 3)
					{
					case 1u:
						goto IL_0187;
					default:
						goto end_IL_019a;
					case 2u:
						break;
					case 0u:
						goto end_IL_019a;
					}
					goto IL_01b7;
					IL_0187:
					result = PictureQuality.Tac;
					num4 = ((int)num2 * -2128303246) ^ -843158129;
					continue;
					end_IL_019a:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static PictureQuality Save(PictureQuality q, bool pro)
	{
		int aniso = Math.Clamp(q.Aniso, 1, 16);
		int sharpen = Math.Clamp(q.Sharpen, 0, 100);
		bool fxaa = q.Fxaa;
		int vSync = Math.Clamp(q.VSync, -1, 1);
		int upscale = q.Upscale;
		int max = ((!pro) ? 1 : (UpscaleNames.Length - 1));
		PictureQuality pictureQuality = new PictureQuality(aniso, sharpen, fxaa, vSync, Math.Clamp(upscale, 0, max)) with
		{
			Overlay = q.Overlay,
			OverlayPos = Math.Clamp(q.OverlayPos, 0, OverlayPositions.Length - 1),
			OverlaySize = Math.Clamp(q.OverlaySize, 50, 200),
			Bench = Math.Clamp(q.Bench, 0, 99999)
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = default;
		string contents = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (true)
		{
			int num = 375035554;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3A0D5C61)) % 29)
				{
				case 28u:
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_5<string>(1999783263));
					num = 542221214;
					continue;
				case 27u:
				{
					string text = FilePath + _003CModule_003E.smethod_2<string>(83471339);
					File.WriteAllText(text, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					File.Move(text, FilePath, overwrite: true);
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(87, 6);
					num = 1290510396;
					continue;
				}
				case 26u:
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_3<string>(1234436951));
					num = 1267566273;
					continue;
				case 25u:
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(-1761771884));
					num = 755190498;
					continue;
				case 24u:
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_5<string>(-1262889752));
					defaultInterpolatedStringHandler3.AppendFormatted(pictureQuality.Overlay ? 1 : 0);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(367588253));
					num = 277909234;
					continue;
				case 23u:
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_3<string>(-880177596));
					defaultInterpolatedStringHandler3.AppendFormatted(pictureQuality.VSync);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_5<string>(-524018682));
					num = 1364981369;
					continue;
				case 22u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(66571063));
					defaultInterpolatedStringHandler2.AppendFormatted(UpscaleNames[pictureQuality.Upscale]);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(1027861787));
					num = 1088093242;
					continue;
				case 20u:
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_6<string>(-946265705));
					num = 181669377;
					continue;
				case 19u:
					defaultInterpolatedStringHandler3.AppendFormatted(pictureQuality.Bench);
					num = ((int)num2 * -884999269) ^ 0x6C3A5215;
					continue;
				case 18u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(1606705580));
					num = 1686465037;
					continue;
				case 17u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-2002407309));
					defaultInterpolatedStringHandler2.AppendFormatted(smethod_0(pictureQuality.VSync));
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(1769816805));
					num = 1293275948;
					continue;
				case 16u:
					TacLog.Write(defaultInterpolatedStringHandler2.ToStringAndClear());
					num = ((int)num2 * -2060759194) ^ -377500466;
					continue;
				case 15u:
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(-1340937552));
					num = 1942432656;
					continue;
				case 14u:
					defaultInterpolatedStringHandler2.AppendFormatted(pictureQuality.Sharpen);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(967074875));
					num = 1523296507;
					continue;
				case 13u:
					defaultInterpolatedStringHandler3.AppendFormatted(pictureQuality.Upscale);
					num = ((int)num2 * -905187767) ^ 0x3FD520BB;
					continue;
				case 12u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(405024796));
					num = 946086054;
					continue;
				case 11u:
					defaultInterpolatedStringHandler2.AppendFormatted(pictureQuality.Aniso);
					num = ((int)num2 * -1798787826) ^ -1175884993;
					continue;
				case 10u:
					defaultInterpolatedStringHandler3.AppendFormatted(pictureQuality.Fxaa ? 1 : 0);
					num = (int)(num2 * 224480079) ^ -1798996211;
					continue;
				case 9u:
					Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
					num = (int)(num2 * 1698036435) ^ -885269239;
					continue;
				case 8u:
					defaultInterpolatedStringHandler3.AppendFormatted(pictureQuality.Sharpen);
					num = ((int)num2 * -1049880532) ^ -513110025;
					continue;
				case 7u:
					defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(79, 9);
					num = ((int)num2 * -425666868) ^ -1399554207;
					continue;
				case 6u:
					contents = defaultInterpolatedStringHandler3.ToStringAndClear();
					num = (int)(num2 * 1947812539) ^ -389037011;
					continue;
				case 5u:
					defaultInterpolatedStringHandler3.AppendFormatted(pictureQuality.OverlayPos);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_3<string>(-1881922988));
					defaultInterpolatedStringHandler3.AppendFormatted(pictureQuality.OverlaySize);
					num = 551487344;
					continue;
				case 4u:
					defaultInterpolatedStringHandler2.AppendFormatted(pictureQuality.Fxaa ? _003CModule_003E.smethod_5<string>(2069818651) : _003CModule_003E.smethod_4<string>(-1336029540));
					num = 430900428;
					continue;
				case 3u:
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(596128930));
					num = 736367923;
					continue;
				case 2u:
					defaultInterpolatedStringHandler3.AppendFormatted(pictureQuality.Aniso);
					num = (int)((num2 * 742238085) ^ 0x7B6D8793);
					continue;
				case 1u:
				{
					string value;
					if (!pictureQuality.Overlay)
					{
						value = _003CModule_003E.smethod_5<string>(298653300);
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
						defaultInterpolatedStringHandler.AppendFormatted(OverlayPositions[pictureQuality.OverlayPos]);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1403119222));
						defaultInterpolatedStringHandler.AppendFormatted(pictureQuality.OverlaySize);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1864663578));
						value = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					defaultInterpolatedStringHandler2.AppendFormatted(value);
					num = 456517162;
					continue;
				}
				case 0u:
					break;
				default:
					return pictureQuality;
				}
				break;
			}
		}
	}

	public static string smethod_0(int v)
	{
		if (v != 0)
		{
			goto IL_001a;
		}
		goto IL_0092;
		IL_001a:
		int num = 702745219;
		goto IL_0065;
		IL_0065:
		string result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0xF0A4760)) % 7)
			{
			case 6u:
				result = _003CModule_003E.smethod_2<string>(-344290571);
				num = 1347319259;
				continue;
			case 5u:
				break;
			case 4u:
				result = _003CModule_003E.smethod_4<string>(654493042);
				num = 1347319259;
				continue;
			case 3u:
			{
				int num3;
				int num4;
				if (v == 1)
				{
					num3 = -1939957213;
					num4 = -1939957213;
				}
				else
				{
					num3 = -2022142411;
					num4 = -2022142411;
				}
				num = num3 ^ (int)(num2 * 1584066562);
				continue;
			}
			case 0u:
				num = ((int)num2 * -557567080) ^ 0xEFBE2C6;
				continue;
			case 1u:
				goto IL_0092;
			default:
				return result;
			}
			break;
		}
		goto IL_001a;
		IL_0092:
		result = _003CModule_003E.smethod_6<string>(1422983719);
		num = 1347319259;
		goto IL_0065;
	}

	private static int Field(string text, string key, int fallback, int lo, int hi)
	{
		string[] array = text.Split('\n');
		int num = 0;
		string text2 = default;
		int result = default;
		while (true)
		{
			int num2;
			int num3;
			if (num < array.Length)
			{
				num2 = 1661966587;
				num3 = 1661966587;
			}
			else
			{
				num2 = 1571440733;
				num3 = 1571440733;
			}
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num2 ^ 0x480721CE)) % 9)
				{
				case 7u:
					num++;
					num2 = 1488774037;
					continue;
				case 6u:
					num2 = 1661966587;
					continue;
				case 4u:
				{
					int num6;
					int num7;
					if (int.TryParse(text2.Substring(key.Length + 1), out result))
					{
						num6 = -1242119235;
						num7 = -1242119235;
					}
					else
					{
						num6 = -823175296;
						num7 = -823175296;
					}
					num2 = num6 ^ (int)(num4 * 1124355905);
					continue;
				}
				case 3u:
				{
					int num5;
					if (text2.StartsWith(key + _003CModule_003E.smethod_5<string>(1837736414), StringComparison.OrdinalIgnoreCase))
					{
						num2 = 988119683;
						num5 = 988119683;
					}
					else
					{
						num2 = 1293269040;
						num5 = 1293269040;
					}
					continue;
				}
				case 1u:
					text2 = array[num].Trim();
					num2 = 780175026;
					continue;
				case 5u:
					break;
				case 0u:
					return fallback;
				case 2u:
					return Math.Clamp(result, lo, hi);
				default:
					return fallback;
				}
				break;
			}
		}
	}

	static TacPictureQuality()
	{
		while (true)
		{
			int num = 83206669;
			while (true)
			{
				switch ((uint)(num ^ 0x3298D64E) % 3u)
				{
				case 1u:
					goto IL_00c1;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_00c1:
				OverlayPositions = new string[5]
				{
					_003CModule_003E.smethod_2<string>(-705716472),
					_003CModule_003E.smethod_2<string>(-918926707),
					_003CModule_003E.smethod_5<string>(2124276863),
					_003CModule_003E.smethod_5<string>(-1052059685),
					_003CModule_003E.smethod_2<string>(817517769)
				};
				num = 879985495;
			}
		}
	}
}
