using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace PanelLoop.Core.Tac;

public sealed class TacDisplayPlan
{
	public const int MinWidth = 640;

	public const int MaxWidth = 7680;

	public const int MinHeight = 480;

	public const int MaxHeight = 4320;

	public const int MinDpi = 120;

	public const int MaxDpi = 640;

	public const int DefaultDpi = 480;

	public static readonly int[] DpiChoices = new int[11]
	{
		160, 240, 280, 310, 320, 360, 400, 420, 480, 560,
		640
	};

	public const double PhoneInches = 6.1;

	private static readonly JsonSerializerOptions Json;

	public int? Width { get; set; }

	public int? Height { get; set; }

	public int? Dpi { get; set; }

	public TacScalePreset? Picture { get; set; }

	public TacEngine? Engine { get; set; }

	public bool RefreshEngine { get; set; }

	public int? BattleFps { get; set; }

	public int? BattleQuality { get; set; }

	public int? LobbyFps { get; set; }

	public int? LobbyQuality { get; set; }

	public bool IsEmpty
	{
		get
		{
			int? num = Width;
			if (!num.HasValue)
			{
				TacScalePreset? picture = default;
				TacEngine? engine = default;
				while (true)
				{
					int num2 = 2022421641;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num2 ^ 0x5BFA88D3)) % 14)
						{
						case 13u:
						{
							num = LobbyFps;
							int num6;
							int num7;
							if (!num.HasValue)
							{
								num6 = 1330972432;
								num7 = 1330972432;
							}
							else
							{
								num6 = 572390326;
								num7 = 572390326;
							}
							num2 = num6 ^ (int)(num3 * 412200277);
							continue;
						}
						case 12u:
						{
							int num12;
							int num13;
							if (picture.HasValue)
							{
								num12 = -1821287797;
								num13 = -1821287797;
							}
							else
							{
								num12 = -1978362368;
								num13 = -1978362368;
							}
							num2 = num12 ^ (int)(num3 * 1895576911);
							continue;
						}
						case 11u:
							picture = Picture;
							num2 = ((int)num3 * -694864918) ^ 0x7F561D2F;
							continue;
						case 10u:
						{
							num = Height;
							int num14;
							int num15;
							if (num.HasValue)
							{
								num14 = -938750805;
								num15 = -938750805;
							}
							else
							{
								num14 = -1503368420;
								num15 = -1503368420;
							}
							num2 = num14 ^ ((int)num3 * -558127515);
							continue;
						}
						case 7u:
						{
							num = BattleQuality;
							int num8;
							int num9;
							if (!num.HasValue)
							{
								num8 = 556917985;
								num9 = 556917985;
							}
							else
							{
								num8 = 699615544;
								num9 = 699615544;
							}
							num2 = num8 ^ (int)(num3 * 2059106691);
							continue;
						}
						case 6u:
						{
							int num16;
							int num17;
							if (RefreshEngine)
							{
								num16 = -324597195;
								num17 = -324597195;
							}
							else
							{
								num16 = -1608316145;
								num17 = -1608316145;
							}
							num2 = num16 ^ ((int)num3 * -17669317);
							continue;
						}
						case 5u:
						{
							num = Dpi;
							int num18;
							int num19;
							if (num.HasValue)
							{
								num18 = 18572465;
								num19 = 18572465;
							}
							else
							{
								num18 = 1244135350;
								num19 = 1244135350;
							}
							num2 = num18 ^ ((int)num3 * -1691492872);
							continue;
						}
						case 4u:
							num = LobbyQuality;
							num2 = (int)(num3 * 847540439) ^ -1017590718;
							continue;
						case 3u:
							engine = Engine;
							num2 = (int)(num3 * 2046901464) ^ -1225147567;
							continue;
						case 2u:
						{
							num = BattleFps;
							int num10;
							int num11;
							if (num.HasValue)
							{
								num10 = -1944835607;
								num11 = -1944835607;
							}
							else
							{
								num10 = -2000539704;
								num11 = -2000539704;
							}
							num2 = num10 ^ ((int)num3 * -1597643647);
							continue;
						}
						case 0u:
						{
							int num4;
							int num5;
							if (!engine.HasValue)
							{
								num4 = 1449636769;
								num5 = 1449636769;
							}
							else
							{
								num4 = 1396793807;
								num5 = 1396793807;
							}
							num2 = num4 ^ ((int)num3 * -1534529697);
							continue;
						}
						case 9u:
							break;
						case 1u:
							return !num.HasValue;
						default:
							goto end_IL_0229;
						}
						break;
					}
					continue;
					end_IL_0229:
					break;
				}
			}
			return false;
		}
	}

	public static bool smethod_0(int width, int height)
	{
		if (width > 0)
		{
			while (true)
			{
				int num = 939805762;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5CF2EC83)) % 4)
					{
					case 1u:
					{
						int num3;
						int num4;
						if (height <= 0)
						{
							num3 = 385033561;
							num4 = 385033561;
						}
						else
						{
							num3 = 2056873743;
							num4 = 2056873743;
						}
						num = num3 ^ (int)(num2 * 604453926);
						continue;
					}
					case 3u:
						break;
					case 2u:
						return Math.Abs((double)width * 9.0 - (double)height * 16.0) <= (double)width * 9.0 * 0.01;
					default:
						goto end_IL_004d;
					}
					break;
				}
				continue;
				end_IL_004d:
				break;
			}
		}
		return false;
	}

	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int index);

	public static (int Width, int Height) DefaultWindow()
	{
		int systemMetrics = GetSystemMetrics(0);
		int systemMetrics2 = default;
		int num11 = default;
		int num6 = default;
		int num4 = default;
		int num3 = default;
		while (true)
		{
			int num = 1702717317;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x10A72035)) % 11)
				{
				case 10u:
				{
					systemMetrics2 = GetSystemMetrics(1);
					int num9;
					int num10;
					if (systemMetrics >= 1280)
					{
						num9 = 1459415000;
						num10 = 1459415000;
					}
					else
					{
						num9 = 1302215999;
						num10 = 1302215999;
					}
					num = num9 ^ ((int)num2 * -701660484);
					continue;
				}
				case 9u:
					num11 = systemMetrics;
					num = (int)(num2 * 581281584) ^ -728781637;
					continue;
				case 8u:
					num = ((int)num2 * -1485231874) ^ -1736726268;
					continue;
				case 7u:
				{
					int num12;
					if (systemMetrics * 9 < systemMetrics2 * 16)
					{
						num = 1676617292;
						num12 = 1676617292;
					}
					else
					{
						num = 1078131387;
						num12 = 1078131387;
					}
					continue;
				}
				case 5u:
					num6 = (int)Math.Round((double)(systemMetrics * 9) / 16.0);
					num = (int)((num2 * 1366758418) ^ 0x375B4678);
					continue;
				case 4u:
					num4 = num6;
					num3 = num11;
					num = ((int)num2 * -2071311974) ^ 0x7DA2B388;
					continue;
				case 3u:
				{
					int num7;
					int num8;
					if (systemMetrics2 >= 720)
					{
						num7 = -453457105;
						num8 = -453457105;
					}
					else
					{
						num7 = -1282312199;
						num8 = -1282312199;
					}
					num = num7 ^ (int)(num2 * 1586996318);
					continue;
				}
				case 1u:
				{
					int num5 = (int)Math.Round((double)(systemMetrics2 * 16) / 9.0);
					num6 = systemMetrics2;
					num4 = num6;
					num3 = num5;
					num = 38909174;
					continue;
				}
				case 0u:
					break;
				case 2u:
					return (Width: 1280, Height: 720);
				default:
					return (Width: num3 & -2, Height: num4 & -2);
				}
				break;
			}
		}
	}

	public static int RecommendedDpi(int width, int height)
	{
		double ideal = Math.Sqrt((double)width * (double)width + (double)height * (double)height) / 6.1;
		return DpiChoices.OrderBy((int d) => Math.Abs((double)d - ideal)).First();
	}

	public static string PictureName(TacScalePreset p)
	{
		int num;
		string result = default;
		switch (p)
		{
		default:
			num = 1556714988;
			goto IL_00cf;
		case TacScalePreset.P1080:
			goto IL_004d;
		case TacScalePreset.Off:
			goto IL_006e;
		case TacScalePreset.P4K:
			goto IL_0080;
		case TacScalePreset.P2K:
			goto IL_00a1;
		case TacScalePreset.Custom:
			goto IL_0115;
			IL_00cf:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7FA97256)) % 13)
				{
				case 12u:
					num = (int)((num2 * 555295457) ^ 0x36AEA063);
					continue;
				case 11u:
					result = _003CModule_003E.smethod_5<string>(-293264232);
					num = 102353791;
					continue;
				case 10u:
					break;
				case 9u:
					goto IL_004d;
				case 8u:
					num = ((int)num2 * -426633558) ^ 0x60A0E5FF;
					continue;
				case 7u:
					goto IL_006e;
				case 6u:
					goto IL_0080;
				case 4u:
					num = (int)((num2 * 352201623) ^ 0x38069D12);
					continue;
				case 3u:
					goto IL_00a1;
				case 1u:
					num = ((int)num2 * -1782135810) ^ 0x7E927B27;
					continue;
				case 0u:
					num = ((int)num2 * -1607149703) ^ 0x6E48ECCA;
					continue;
				case 5u:
					goto IL_0115;
				default:
					return result;
				}
				break;
			}
			goto default;
			IL_0115:
			result = _003CModule_003E.smethod_5<string>(1850174151);
			num = 102353791;
			goto IL_00cf;
			IL_00a1:
			result = _003CModule_003E.smethod_3<string>(1839907310);
			num = 792467658;
			goto IL_00cf;
			IL_0080:
			result = _003CModule_003E.smethod_6<string>(-1228575126);
			num = 1624229910;
			goto IL_00cf;
			IL_006e:
			result = _003CModule_003E.smethod_3<string>(-1473667235);
			num = 627813581;
			goto IL_00cf;
			IL_004d:
			result = _003CModule_003E.smethod_5<string>(1011201090);
			num = 881755467;
			goto IL_00cf;
		}
	}

	public static string EngineName(TacEngine e)
	{
		string result = default;
		int num;
		switch (e)
		{
		case TacEngine.Vulkan:
			result = _003CModule_003E.smethod_5<string>(-1232943168);
			num = -1564693311;
			goto IL_00a3;
		case TacEngine.OpenGl:
			goto IL_003b;
		default:
			goto IL_007d;
		case TacEngine.DirectX:
			goto IL_0093;
		case TacEngine.const_4:
			goto IL_00e1;
			IL_00a3:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1922632619)) % 11)
				{
				case 10u:
					num = ((int)num2 * -707773783) ^ -1296171600;
					continue;
				case 8u:
					break;
				case 7u:
					goto IL_003b;
				case 6u:
					num = ((int)num2 * -2027289874) ^ 0x1F58F06D;
					continue;
				case 5u:
					result = _003CModule_003E.smethod_5<string>(-1505718093);
					num = -1564693311;
					continue;
				case 4u:
					num = (int)((num2 * 536801114) ^ 0x236B795E);
					continue;
				case 3u:
					goto IL_007d;
				case 1u:
					num = ((int)num2 * -1694343048) ^ -1628477279;
					continue;
				case 0u:
					goto IL_0093;
				case 9u:
					goto IL_00e1;
				default:
					return result;
				}
				break;
			}
			goto case TacEngine.Vulkan;
			IL_00e1:
			result = _003CModule_003E.smethod_3<string>(1470511018);
			num = -101887524;
			goto IL_00a3;
			IL_0093:
			result = _003CModule_003E.smethod_3<string>(2123212759);
			num = -621553951;
			goto IL_00a3;
			IL_007d:
			num = -271383353;
			goto IL_00a3;
			IL_003b:
			result = _003CModule_003E.smethod_5<string>(-1512600855);
			num = -1810186865;
			goto IL_00a3;
		}
	}

	public static string? ValidateWindow(int width, int height, int dpi)
	{
		if (width >= 640)
		{
			goto IL_0204;
		}
		goto IL_0273;
		IL_0204:
		int num = 1937389544;
		goto IL_0209;
		IL_0209:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		bool flag = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x35D8C4E2)) % 22)
			{
			case 21u:
				break;
			case 20u:
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(20, 2);
				num = (int)((num2 * 1426465786) ^ 0x3BBB408B);
				continue;
			case 19u:
				goto IL_0050;
			case 18u:
				num = ((int)num2 * -182800334) ^ 0x27508817;
				continue;
			case 14u:
				flag = false;
				num = 1462911517;
				continue;
			case 13u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
				num = (int)(num2 * 147772124) ^ -629607516;
				continue;
			case 12u:
			{
				int num5;
				int num6;
				if (height <= 4320)
				{
					num5 = -1111323225;
					num6 = -1111323225;
				}
				else
				{
					num5 = -746428706;
					num6 = -746428706;
				}
				num = num5 ^ (int)(num2 * 864218243);
				continue;
			}
			case 11u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-1039621948));
				num = 1479129273;
				continue;
			case 10u:
				goto IL_00f0;
			case 9u:
				defaultInterpolatedStringHandler2.AppendFormatted(480);
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(1688078265));
				defaultInterpolatedStringHandler2.AppendFormatted(4320);
				num = 1326931561;
				continue;
			case 8u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(921422514));
				num = 301407697;
				continue;
			case 7u:
				defaultInterpolatedStringHandler.AppendFormatted(640);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(624998416));
				defaultInterpolatedStringHandler.AppendFormatted(7680);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(179830020));
				num = 1102674820;
				continue;
			case 6u:
			{
				int num3;
				int num4;
				if (width <= 7680)
				{
					num3 = -1687601344;
					num4 = -1687601344;
				}
				else
				{
					num3 = -1783547313;
					num4 = -1783547313;
				}
				num = num3 ^ (int)(num2 * 455849975);
				continue;
			}
			case 4u:
				flag = true;
				num = 1665661100;
				continue;
			case 3u:
				goto IL_01df;
			case 1u:
				flag = false;
				num = 220983083;
				continue;
			case 0u:
				goto end_IL_0209;
			case 17u:
				goto IL_0273;
			case 2u:
				return _003CModule_003E.smethod_2<string>(-886221155);
			case 5u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(660214785));
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			default:
				return null;
			case 16u:
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			int num7;
			if (height < 480)
			{
				num = 946405418;
				num7 = 946405418;
			}
			else
			{
				num = 397145630;
				num7 = 397145630;
			}
			continue;
			IL_01df:
			int num8;
			if (flag)
			{
				num = 544674208;
				num8 = 544674208;
			}
			else
			{
				num = 1783931556;
				num8 = 1783931556;
			}
			continue;
			IL_0050:
			int num9;
			if (flag)
			{
				num = 669903785;
				num9 = 669903785;
			}
			else
			{
				num = 1114186771;
				num9 = 1114186771;
			}
			continue;
			IL_00f0:
			int num10;
			if (DpiChoices.Contains(dpi))
			{
				num = 1669953549;
				num10 = 1669953549;
			}
			else
			{
				num = 159940716;
				num10 = 159940716;
			}
			continue;
			end_IL_0209:
			break;
		}
		goto IL_0204;
		IL_0273:
		flag = true;
		num = 1462911517;
		goto IL_0209;
	}

	public void Clear()
	{
		int? num = (Dpi = null);
		int? width = (Height = num);
		Width = width;
		while (true)
		{
			int num4 = -117163559;
			while (true)
			{
				uint num5;
				switch ((num5 = (uint)(num4 ^ -1213434960)) % 6)
				{
				case 5u:
					Picture = null;
					num4 = ((int)num5 * -1580252692) ^ -42644540;
					continue;
				case 3u:
				{
					int? num6 = (LobbyQuality = null);
					num = (LobbyFps = num6);
					width = (BattleQuality = num);
					BattleFps = width;
					num4 = (int)(num5 * 1308200266) ^ -451213053;
					continue;
				}
				case 2u:
					RefreshEngine = false;
					num4 = ((int)num5 * -747186147) ^ 0x73FCFCCB;
					continue;
				case 0u:
					Engine = null;
					num4 = ((int)num5 * -1460365198) ^ 0x599AA7A8;
					continue;
				default:
					return;
				case 4u:
					break;
				case 1u:
					return;
				}
				break;
			}
		}
	}

	public void Use(TacDisplayPreset p)
	{
		BattleFps = p.BattleFps;
		while (true)
		{
			int num = 908298689;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2D9314C)) % 4)
				{
				case 1u:
					BattleQuality = p.BattleQuality;
					num = (int)((num2 * 239496290) ^ 0x6B0C633E);
					continue;
				case 0u:
					LobbyFps = p.LobbyFps;
					num = (int)(num2 * 168046929) ^ -680803353;
					continue;
				case 2u:
					break;
				default:
					LobbyQuality = p.LobbyQuality;
					return;
				}
				break;
			}
		}
	}

	public void Normalize(TacDisplaySnapshot a)
	{
		int? num = Width;
		int num2;
		if (num.HasValue)
		{
			num2 = num.GetValueOrDefault();
			goto IL_0336;
		}
		goto IL_04f1;
		IL_0466:
		int num4;
		int num12 = default;
		TacEngine? tacEngine = default;
		TacEngine engine = default;
		while (true)
		{
			uint num3;
			switch ((num3 = (uint)(num4 ^ 0x3D9CAECD)) % 30)
			{
			case 29u:
			{
				int num13;
				int num14;
				if (num == num12)
				{
					num13 = 1189436651;
					num14 = 1189436651;
				}
				else
				{
					num13 = 213472703;
					num14 = 213472703;
				}
				num4 = num13 ^ ((int)num3 * -311795160);
				continue;
			}
			case 28u:
				num = (BattleQuality = null);
				num4 = (int)(num3 * 1992365270) ^ -889482813;
				continue;
			case 27u:
				tacEngine = Engine;
				num4 = ((int)num3 * -1206083986) ^ 0x7B4C234E;
				continue;
			case 26u:
				Picture = null;
				num4 = 252226074;
				continue;
			case 25u:
				num12 = a.BattleQuality;
				num4 = ((int)num3 * -2097881372) ^ -1333007892;
				continue;
			case 24u:
			{
				int num8;
				int num9;
				if (RefreshEngine)
				{
					num8 = 296837014;
					num9 = 296837014;
				}
				else
				{
					num8 = 1128373274;
					num9 = 1128373274;
				}
				num4 = num8 ^ (int)(num3 * 661742315);
				continue;
			}
			case 23u:
				break;
			case 22u:
				goto IL_0122;
			case 21u:
			{
				int num10;
				int num11;
				if (tacEngine == engine)
				{
					num10 = -417639157;
					num11 = -417639157;
				}
				else
				{
					num10 = -848145920;
					num11 = -848145920;
				}
				num4 = num10 ^ (int)(num3 * 1442461078);
				continue;
			}
			case 20u:
				goto IL_0186;
			case 19u:
			{
				num12 = a.BattleFps;
				int num23;
				int num24;
				if (num == num12)
				{
					num23 = -1734277789;
					num24 = -1734277789;
				}
				else
				{
					num23 = -170916552;
					num24 = -170916552;
				}
				num4 = num23 ^ ((int)num3 * -1482233494);
				continue;
			}
			case 18u:
				num = (BattleFps = null);
				num4 = (int)(num3 * 1394669884) ^ -823358822;
				continue;
			case 17u:
				num = (LobbyFps = null);
				num4 = (int)((num3 * 255797006) ^ 0x30E61D14);
				continue;
			case 16u:
				goto IL_0253;
			case 14u:
				RefreshEngine = false;
				num4 = 663752649;
				continue;
			case 13u:
				engine = a.Engine;
				num4 = ((int)num3 * -1498676752) ^ 0x38B3D4A8;
				continue;
			case 11u:
				num = BattleQuality;
				num4 = 778592030;
				continue;
			case 10u:
				goto IL_029b;
			case 9u:
				num = LobbyQuality;
				num12 = a.LobbyQuality;
				num4 = 1477215352;
				continue;
			case 8u:
				num = BattleFps;
				num4 = 591736600;
				continue;
			case 7u:
				tacEngine = (Engine = null);
				num4 = ((int)num3 * -1430403303) ^ -1686900935;
				continue;
			case 6u:
				num = Dpi;
				num4 = (int)((num3 * 70741953) ^ 0x2934C245);
				continue;
			case 5u:
				goto end_IL_0466;
			case 4u:
			{
				int? num17 = (Dpi = null);
				num = (Width = (Height = num17));
				num4 = ((int)num3 * -872445699) ^ -2131628825;
				continue;
			}
			case 3u:
			{
				int num15;
				int num16;
				if (num == num12)
				{
					num15 = 359875365;
					num16 = 359875365;
				}
				else
				{
					num15 = 1632519563;
					num16 = 1632519563;
				}
				num4 = num15 ^ (int)(num3 * 161725477);
				continue;
			}
			case 2u:
			{
				tacEngine = Engine;
				engine = a.Engine;
				int num6;
				int num7;
				if (tacEngine != engine)
				{
					num6 = 441316421;
					num7 = 441316421;
				}
				else
				{
					num6 = 647555909;
					num7 = 647555909;
				}
				num4 = num6 ^ ((int)num3 * -151978589);
				continue;
			}
			case 1u:
				num = (LobbyQuality = null);
				num4 = ((int)num3 * -1606193953) ^ -235593027;
				continue;
			case 0u:
				goto IL_042b;
			default:
				return;
			case 12u:
				goto IL_04f1;
			case 15u:
				return;
			}
			tacEngine = Engine;
			int num26;
			if (!tacEngine.HasValue)
			{
				num4 = 457511113;
				num26 = 457511113;
			}
			else
			{
				num4 = 407278793;
				num26 = 407278793;
			}
			continue;
			IL_042b:
			num = LobbyFps;
			num12 = a.LobbyFps;
			int num27;
			if (num != num12)
			{
				num4 = 1316700438;
				num27 = 1316700438;
			}
			else
			{
				num4 = 668830458;
				num27 = 668830458;
			}
			continue;
			IL_01a9:
			int num28;
			int num29;
			if (num28 == a.Dpi)
			{
				num4 = 1684695587;
				num29 = 1684695587;
			}
			else
			{
				num4 = 1684071377;
				num29 = 1684071377;
			}
			continue;
			IL_0128:
			int num30;
			int num31;
			if (num30 == a.Height)
			{
				num4 = 331894955;
				num31 = 331894955;
			}
			else
			{
				num4 = 1684071377;
				num31 = 1684071377;
			}
			continue;
			IL_029b:
			num = Height;
			if (!num.HasValue)
			{
				num4 = ((int)num3 * -1083861279) ^ -404875919;
				continue;
			}
			num30 = num.GetValueOrDefault();
			goto IL_0128;
			IL_0186:
			if (!num.HasValue)
			{
				num4 = (int)((num3 * 56265529) ^ 0x53B1CD1D);
				continue;
			}
			num28 = num.GetValueOrDefault();
			goto IL_01a9;
			IL_0122:
			num30 = a.Height;
			goto IL_0128;
			IL_0253:
			num28 = a.Dpi;
			goto IL_01a9;
			continue;
			end_IL_0466:
			break;
		}
		num2 = a.Width;
		goto IL_0336;
		IL_0336:
		int num32;
		if (num2 != a.Width)
		{
			num4 = 1684071377;
			num32 = 1684071377;
		}
		else
		{
			num4 = 568197351;
			num32 = 568197351;
		}
		goto IL_0466;
		IL_04f1:
		num4 = 1064434300;
		goto IL_0466;
	}

	public List<PlanChange> Diff(TacDisplaySnapshot a)
	{
		List<PlanChange> list = new List<PlanChange>();
		int valueOrDefault5 = default;
		int? num5 = default;
		int num8 = default;
		int num9 = default;
		int num10 = default;
		int valueOrDefault2 = default;
		TacEngine valueOrDefault = default;
		TacEngine? engine = default;
		int valueOrDefault4 = default;
		int valueOrDefault3 = default;
		while (true)
		{
			int num = -1049722442;
			while (true)
			{
				uint num2;
				int num26;
				int num25;
				int num33;
				switch ((num2 = (uint)(num ^ -737767707)) % 38)
				{
				case 37u:
				{
					valueOrDefault5 = num5.GetValueOrDefault();
					int num31;
					int num32;
					if (valueOrDefault5 != a.BattleQuality)
					{
						num31 = -1860932715;
						num32 = -1860932715;
					}
					else
					{
						num31 = -1414075518;
						num32 = -1414075518;
					}
					num = num31 ^ ((int)num2 * -2145532151);
					continue;
				}
				case 36u:
				{
					num5 = Dpi;
					int num23;
					int num24;
					if (num5.HasValue)
					{
						num23 = 521975694;
						num24 = 521975694;
					}
					else
					{
						num23 = 104390843;
						num24 = 104390843;
					}
					num = num23 ^ ((int)num2 * -1527635464);
					continue;
				}
				case 35u:
					list.Add(new PlanChange(_003CModule_003E.smethod_4<string>(382327807), Window(a.Width, a.Height, a.Dpi), Window(num8, num9, num10), PlanNeeds.TacClosed));
					num = -49191589;
					continue;
				case 34u:
					num5 = LobbyQuality;
					num = -1690122930;
					continue;
				case 33u:
					list.Add(new PlanChange(_003CModule_003E.smethod_6<string>(1172574275), TacGraphicsLevels.QualityName(a.LobbyQuality), TacGraphicsLevels.QualityName(valueOrDefault2), PlanNeeds.TacRunning));
					num = -1060432549;
					continue;
				case 32u:
				{
					num5 = Height;
					int num29;
					int num30;
					if (!num5.HasValue)
					{
						num29 = 1754721321;
						num30 = 1754721321;
					}
					else
					{
						num29 = 2047189222;
						num30 = 2047189222;
					}
					num = num29 ^ ((int)num2 * -1028437700);
					continue;
				}
				case 31u:
					valueOrDefault = engine.GetValueOrDefault();
					num = (int)(num2 * 734269418) ^ -897209961;
					continue;
				case 30u:
				{
					int num36;
					int num37;
					if (!engine.HasValue)
					{
						num36 = 1168241128;
						num37 = 1168241128;
					}
					else
					{
						num36 = 468769194;
						num37 = 468769194;
					}
					num = num36 ^ (int)(num2 * 1978272809);
					continue;
				}
				case 29u:
				{
					int num21;
					int num22;
					if (!num5.HasValue)
					{
						num21 = -1629413499;
						num22 = -1629413499;
					}
					else
					{
						num21 = -1038872694;
						num22 = -1038872694;
					}
					num = num21 ^ ((int)num2 * -1094217062);
					continue;
				}
				case 28u:
					engine = Engine;
					num = -697994917;
					continue;
				case 27u:
				{
					valueOrDefault2 = num5.GetValueOrDefault();
					int num6;
					int num7;
					if (valueOrDefault2 != a.LobbyQuality)
					{
						num6 = 666174365;
						num7 = 666174365;
					}
					else
					{
						num6 = 131335148;
						num7 = 131335148;
					}
					num = num6 ^ ((int)num2 * -1450300697);
					continue;
				}
				case 26u:
					list.Add(new PlanChange(_003CModule_003E.smethod_2<string>(-1097303453), EngineName(a.Engine), _003CModule_003E.smethod_5<string>(-380204583), PlanNeeds.TacClosed));
					num = -301126522;
					continue;
				case 25u:
					num26 = a.Dpi;
					goto IL_022f;
				case 24u:
					list.Add(new PlanChange(_003CModule_003E.smethod_2<string>(1065561493), TacGraphicsLevels.FpsName(a.BattleFps), TacGraphicsLevels.FpsName(valueOrDefault4), PlanNeeds.TacRunning));
					num = -989209962;
					continue;
				case 23u:
				{
					num5 = BattleFps;
					int num38;
					if (!num5.HasValue)
					{
						num = -989209962;
						num38 = -989209962;
					}
					else
					{
						num = -1537399748;
						num38 = -1537399748;
					}
					continue;
				}
				case 22u:
					num25 = a.Height;
					goto IL_029f;
				case 21u:
					num5 = Dpi;
					num = ((int)num2 * -186809914) ^ -1494886211;
					continue;
				case 20u:
					if (!num5.HasValue)
					{
						num = (int)((num2 * 1612737232) ^ 0x65C36BFC);
						continue;
					}
					num26 = num5.GetValueOrDefault();
					goto IL_022f;
				case 19u:
					list.Add(new PlanChange(_003CModule_003E.smethod_6<string>(1705045701), TacGraphicsLevels.QualityName(a.BattleQuality), TacGraphicsLevels.QualityName(valueOrDefault5), PlanNeeds.TacRunning));
					num = -636709885;
					continue;
				case 17u:
				{
					int num19;
					if (!RefreshEngine)
					{
						num = -301126522;
						num19 = -301126522;
					}
					else
					{
						num = -1778295863;
						num19 = -1778295863;
					}
					continue;
				}
				case 16u:
				{
					int num15;
					int num16;
					if (num5.HasValue)
					{
						num15 = 1590248898;
						num16 = 1590248898;
					}
					else
					{
						num15 = 1614513565;
						num16 = 1614513565;
					}
					num = num15 ^ ((int)num2 * -1736276225);
					continue;
				}
				case 15u:
				{
					valueOrDefault3 = num5.GetValueOrDefault();
					int num11;
					int num12;
					if (valueOrDefault3 == a.LobbyFps)
					{
						num11 = -577936036;
						num12 = -577936036;
					}
					else
					{
						num11 = -164359657;
						num12 = -164359657;
					}
					num = num11 ^ (int)(num2 * 1248264435);
					continue;
				}
				case 13u:
					num33 = a.Width;
					goto IL_03af;
				case 12u:
					num = (int)(num2 * 2035396436) ^ -286649866;
					continue;
				case 11u:
				{
					num5 = Width;
					int num39;
					int num40;
					if (!num5.HasValue)
					{
						num39 = -578604196;
						num40 = -578604196;
					}
					else
					{
						num39 = -574022295;
						num40 = -574022295;
					}
					num = num39 ^ (int)(num2 * 1814531837);
					continue;
				}
				case 10u:
				{
					int num34;
					int num35;
					if (num10 != a.Dpi)
					{
						num34 = 46678172;
						num35 = 46678172;
					}
					else
					{
						num34 = 1438050983;
						num35 = 1438050983;
					}
					num = num34 ^ ((int)num2 * -1640377069);
					continue;
				}
				case 9u:
					num5 = Width;
					if (!num5.HasValue)
					{
						num = -391889460;
						continue;
					}
					num33 = num5.GetValueOrDefault();
					goto IL_03af;
				case 8u:
				{
					int num27;
					int num28;
					if (num8 != a.Width)
					{
						num27 = 1308994432;
						num28 = 1308994432;
					}
					else
					{
						num27 = 959338083;
						num28 = 959338083;
					}
					num = num27 ^ ((int)num2 * -2121044388);
					continue;
				}
				case 7u:
					list.Add(new PlanChange(_003CModule_003E.smethod_4<string>(911903205), TacGraphicsLevels.FpsName(a.LobbyFps), TacGraphicsLevels.FpsName(valueOrDefault3), PlanNeeds.TacRunning));
					num = -2104351961;
					continue;
				case 6u:
					list.Add(new PlanChange(_003CModule_003E.smethod_3<string>(1318681973), EngineName(a.Engine), EngineName(valueOrDefault), PlanNeeds.TacClosed));
					num = -2112502519;
					continue;
				case 5u:
					num5 = Height;
					if (!num5.HasValue)
					{
						num = (int)((num2 * 962420817) ^ 0x353F6944);
						continue;
					}
					num25 = num5.GetValueOrDefault();
					goto IL_029f;
				case 4u:
				{
					num5 = LobbyFps;
					int num20;
					if (num5.HasValue)
					{
						num = -2145761092;
						num20 = -2145761092;
					}
					else
					{
						num = -2104351961;
						num20 = -2104351961;
					}
					continue;
				}
				case 3u:
				{
					valueOrDefault4 = num5.GetValueOrDefault();
					int num17;
					int num18;
					if (valueOrDefault4 == a.BattleFps)
					{
						num17 = -2144514047;
						num18 = -2144514047;
					}
					else
					{
						num17 = -1797496036;
						num18 = -1797496036;
					}
					num = num17 ^ ((int)num2 * -735700241);
					continue;
				}
				case 2u:
				{
					int num13;
					int num14;
					if (num9 == a.Height)
					{
						num13 = 1273934705;
						num14 = 1273934705;
					}
					else
					{
						num13 = 814270816;
						num14 = 814270816;
					}
					num = num13 ^ (int)(num2 * 883257600);
					continue;
				}
				case 1u:
					num5 = BattleQuality;
					num = -1711140217;
					continue;
				case 0u:
				{
					int num3;
					int num4;
					if (valueOrDefault != a.Engine)
					{
						num3 = -189728679;
						num4 = -189728679;
					}
					else
					{
						num3 = -1747855952;
						num4 = -1747855952;
					}
					num = num3 ^ (int)(num2 * 412682547);
					continue;
				}
				case 18u:
					break;
				default:
					{
						return list;
					}
					IL_029f:
					num9 = num25;
					num = -1254043484;
					continue;
					IL_022f:
					num10 = num26;
					num = -344114835;
					continue;
					IL_03af:
					num8 = num33;
					num = -855617968;
					continue;
				}
				break;
			}
		}
	}

	public TacGraphicsChoice? GraphicsChoice(TacDisplaySnapshot a)
	{
		int? num = BattleFps;
		int num6 = default;
		int num4 = default;
		int num5 = default;
		int num7 = default;
		while (true)
		{
			int num2 = -586072874;
			while (true)
			{
				uint num3;
				int num8;
				int num16;
				int num9;
				int num17;
				switch ((num3 = (uint)(num2 ^ -1460310013)) % 15)
				{
				case 13u:
					num = LobbyFps;
					if (!num.HasValue)
					{
						num2 = ((int)num3 * -185721051) ^ -813863107;
						continue;
					}
					num8 = num.GetValueOrDefault();
					goto IL_0038;
				case 11u:
				{
					int num18;
					int num19;
					if (num6 < 0)
					{
						num18 = 553461970;
						num19 = 553461970;
					}
					else
					{
						num18 = 1290179059;
						num19 = 1290179059;
					}
					num2 = num18 ^ (int)(num3 * 1123975248);
					continue;
				}
				case 10u:
				{
					int num12;
					int num13;
					if (num4 >= 0)
					{
						num12 = -2029075393;
						num13 = -2029075393;
					}
					else
					{
						num12 = -1534609544;
						num13 = -1534609544;
					}
					num2 = num12 ^ (int)(num3 * 1567069055);
					continue;
				}
				case 8u:
					if (!num.HasValue)
					{
						num2 = (int)((num3 * 1639492147) ^ 0x1238A75C);
						continue;
					}
					num16 = num.GetValueOrDefault();
					goto IL_00b8;
				case 7u:
				{
					int num10;
					int num11;
					if (num5 >= 0)
					{
						num10 = -1762756203;
						num11 = -1762756203;
					}
					else
					{
						num10 = -593887342;
						num11 = -593887342;
					}
					num2 = num10 ^ ((int)num3 * -1205840272);
					continue;
				}
				case 6u:
					num9 = a.LobbyQuality;
					goto IL_00f2;
				case 5u:
					num16 = a.BattleQuality;
					goto IL_00b8;
				case 4u:
					if (!num.HasValue)
					{
						num2 = (int)(num3 * 2111296275) ^ -755525718;
						continue;
					}
					num17 = num.GetValueOrDefault();
					goto IL_0125;
				case 3u:
					num17 = a.BattleFps;
					goto IL_0125;
				case 2u:
				{
					int num14;
					int num15;
					if (num7 < 0)
					{
						num14 = -342450382;
						num15 = -342450382;
					}
					else
					{
						num14 = -1376237505;
						num15 = -1376237505;
					}
					num2 = num14 ^ (int)(num3 * 807511408);
					continue;
				}
				case 1u:
					num = LobbyQuality;
					if (!num.HasValue)
					{
						num2 = (int)(num3 * 765932915) ^ -211328398;
						continue;
					}
					num9 = num.GetValueOrDefault();
					goto IL_00f2;
				case 0u:
					num8 = a.LobbyFps;
					goto IL_0038;
				case 14u:
					break;
				case 9u:
					return null;
				default:
					{
						return new TacGraphicsChoice
						{
							BattleFps = num4,
							BattleQuality = num5,
							LobbyFps = num6,
							LobbyQuality = num7
						};
					}
					IL_00b8:
					num5 = num16;
					num2 = -1867751389;
					continue;
					IL_0038:
					num6 = num8;
					num2 = -1145011068;
					continue;
					IL_0125:
					num4 = num17;
					num = BattleQuality;
					num2 = -1762578484;
					continue;
					IL_00f2:
					num7 = num9;
					num2 = -1727717963;
					continue;
				}
				break;
			}
		}
	}

	public void ClearGraphics()
	{
		int? num = (LobbyQuality = null);
		int? num3 = (LobbyFps = num);
		int? battleFps = (BattleQuality = num3);
		BattleFps = battleFps;
	}

	public void ClearHost()
	{
		int? num = (Dpi = null);
		int? width = (Height = num);
		Width = width;
		Picture = null;
		Engine = null;
		RefreshEngine = false;
	}

	private static string Window(int w, int h, int dpi)
	{
		if (w <= 0)
		{
			goto IL_0037;
		}
		goto IL_009a;
		IL_0037:
		int num = 1937077692;
		goto IL_006d;
		IL_006d:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x50F04B5)) % 7)
			{
			case 6u:
				defaultInterpolatedStringHandler.AppendFormatted(dpi);
				num = ((int)num2 * -1179692306) ^ 0x11A8D062;
				continue;
			case 5u:
				defaultInterpolatedStringHandler.AppendFormatted(w);
				num = ((int)num2 * -1895477323) ^ 0x22D3FF7B;
				continue;
			case 3u:
				break;
			case 1u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1041104374));
				defaultInterpolatedStringHandler.AppendFormatted(h);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(425011590));
				num = 834151307;
				continue;
			case 2u:
				goto IL_009a;
			default:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1096324089));
				return defaultInterpolatedStringHandler.ToStringAndClear();
			case 4u:
				return _003CModule_003E.smethod_3<string>(-691120615);
			}
			break;
		}
		goto IL_0037;
		IL_009a:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 3);
		num = 631620848;
		goto IL_006d;
	}

	public static TacDisplayPlan Load(string file)
	{
		TacDisplayPlan result = default;
		try
		{
			if (!File.Exists(file))
			{
				goto IL_001f;
			}
			object obj = JsonSerializer.Deserialize<TacDisplayPlan>(File.ReadAllText(file)) ?? new TacDisplayPlan();
			goto IL_0044;
			IL_001f:
			int num = 999500496;
			goto IL_0024;
			IL_003f:
			obj = new TacDisplayPlan();
			goto IL_0044;
			IL_0044:
			result = (TacDisplayPlan)obj;
			num = 1246001567;
			goto IL_0024;
			IL_0024:
			switch ((uint)(num ^ 0x10ACDE48) % 3u)
			{
			case 0u:
				break;
			default:
				goto end_IL_0000;
			case 1u:
				goto IL_003f;
			case 2u:
				goto end_IL_0000;
			}
			goto IL_001f;
			end_IL_0000:;
		}
		catch
		{
			result = new TacDisplayPlan();
		}
		return result;
	}

	public void Save(string file)
	{
		try
		{
			if (IsEmpty)
			{
				goto IL_0033;
			}
			goto IL_0076;
			IL_0033:
			int num = -855364388;
			goto IL_004d;
			IL_004d:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -473137439)) % 6)
				{
				case 5u:
				{
					int num3;
					int num4;
					if (File.Exists(file))
					{
						num3 = -1806850693;
						num4 = -1806850693;
					}
					else
					{
						num3 = -2079826562;
						num4 = -2079826562;
					}
					num = num3 ^ ((int)num2 * -1704495474);
					continue;
				}
				case 4u:
					break;
				case 0u:
					File.Delete(file);
					num = (int)(num2 * 1029087902) ^ -425107392;
					continue;
				case 2u:
					goto IL_0076;
				case 1u:
					return;
				default:
					File.WriteAllText(file, JsonSerializer.Serialize(this, Json));
					return;
				}
				break;
			}
			goto IL_0033;
			IL_0076:
			Directory.CreateDirectory(Path.GetDirectoryName(file));
			num = -1967941422;
			goto IL_004d;
		}
		catch
		{
		}
	}

	static TacDisplayPlan()
	{
		while (true)
		{
			int num = 1917993430;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2590EC03)) % 3)
				{
				case 1u:
					goto IL_0019;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_0019:
				Json = new JsonSerializerOptions
				{
					WriteIndented = true
				};
				num = ((int)num2 * -1162411436) ^ 0x47C08831;
			}
		}
	}
}
