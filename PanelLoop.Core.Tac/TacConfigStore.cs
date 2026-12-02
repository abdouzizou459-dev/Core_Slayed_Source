using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using Microsoft.Win32;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

public sealed class TacConfigStore
{
	private const string HostKey = "androws.com.tencent.ig.host_config";

	private const string LocalKey = "androws.com.tencent.ig.local_user_config";

	private const string RendererKey = "Software\\Tencent\\GameLoop\\Settings\\Common";

	private readonly TacEnvironment _env;

	public const string AdbRestartMessage = "TAC was already open when Panel Loop connected to it. Close TAC with its own close button, wait until its window is gone, then try again here in Panel Loop.";

	private static bool? _seenOn;

	public const string LauncherRestartMessage = "TAC needs one full restart to connect. Right-click TAC's icon next to the clock and choose Exit (or restart your PC), then try again.";

	public const int EmulatorCap = 240;

	private static string LinkFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_5<string>(928004062), _003CModule_003E.smethod_6<string>(2004171147));

	private static DateTime? LinkedAt
	{
		get
		{
			DateTime? dateTime2 = default;
			try
			{
				DateTime? dateTime;
				if (long.TryParse(File.ReadAllText(LinkFile).Trim(), out var result))
				{
					dateTime = new DateTime(result, DateTimeKind.Local);
					goto IL_002f;
				}
				goto IL_0052;
				IL_0052:
				int num = 542993021;
				goto IL_0035;
				IL_002f:
				dateTime2 = dateTime;
				num = 195989285;
				goto IL_0035;
				IL_0035:
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1ED65328)) % 3)
				{
				case 1u:
					break;
				default:
					goto end_IL_0000;
				case 0u:
					goto IL_0052;
				case 2u:
					goto end_IL_0000;
				}
				dateTime2 = null;
				dateTime = dateTime2;
				goto IL_002f;
				end_IL_0000:;
			}
			catch
			{
				DateTime? dateTime3 = default;
				while (true)
				{
					IL_00a5:
					int num3 = 156096074;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0x1ED65328)) % 4)
						{
						case 3u:
							dateTime2 = dateTime3;
							num3 = ((int)num2 * -147281033) ^ 0x63814B88;
							continue;
						case 2u:
							dateTime3 = null;
							num3 = ((int)num2 * -1057581109) ^ 0x1BB61DED;
							continue;
						default:
							goto end_IL_0084;
						case 0u:
							break;
						case 1u:
							goto end_IL_0084;
						}
						goto IL_00a5;
						continue;
						end_IL_0084:
						break;
					}
					break;
				}
			}
			return dateTime2;
		}
		set
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(LinkFile));
				while (true)
				{
					int num = -1577660561;
					while (true)
					{
						string linkFile;
						DateTime dateTime;
						switch ((uint)(num ^ -768250656) % 3u)
						{
						case 1u:
							linkFile = LinkFile;
							dateTime = value ?? DateTime.Now;
							goto IL_0030;
						default:
							return;
						case 2u:
							break;
						case 0u:
							return;
						}
						break;
						IL_0030:
						DateTime dateTime2 = dateTime;
						File.WriteAllText(linkFile, dateTime2.Ticks.ToString());
						num = -1056057130;
					}
				}
			}
			catch
			{
			}
		}
	}

	private static string SeenFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_5<string>(928004062), _003CModule_003E.smethod_3<string>(-1099804960));

	private static bool SeenOn
	{
		get
		{
			bool flag = _seenOn == true;
			if (!_seenOn.HasValue)
			{
				while (true)
				{
					int num = 1434132584;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x2185A115)) % 4)
						{
						case 1u:
							flag = File.Exists(SeenFile);
							num = (int)(num2 * 1116421933) ^ -2074715178;
							continue;
						case 3u:
							break;
						case 2u:
							_seenOn = flag;
							return flag;
						default:
							goto end_IL_0052;
						}
						break;
					}
					continue;
					end_IL_0052:
					break;
				}
			}
			return flag;
		}
		set
		{
			if (!value)
			{
				return;
			}
			while (true)
			{
				int num = 1066563482;
				while (true)
				{
					int num4;
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5EBB95E3)) % 4)
					{
					case 1u:
					{
						int num5;
						if (_seenOn == true)
						{
							num4 = 1871006425;
							num5 = 1871006425;
						}
						else
						{
							num4 = 53993056;
							num5 = 53993056;
						}
						goto IL_002a;
					}
					case 0u:
						break;
					default:
						_seenOn = true;
						try
						{
							Directory.CreateDirectory(Path.GetDirectoryName(SeenFile));
							while (true)
							{
								int num3 = 1315069918;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x5EBB95E3)) % 3)
									{
									case 1u:
										goto IL_0078;
									default:
										return;
									case 0u:
										break;
									case 2u:
										return;
									}
									break;
									IL_0078:
									File.WriteAllText(SeenFile, DateTime.Now.ToString(_003CModule_003E.smethod_4<string>(1789209269)));
									num3 = 116964345;
								}
							}
						}
						catch
						{
							return;
						}
					case 3u:
						return;
					}
					break;
					IL_002a:
					num = num4 ^ ((int)num2 * -920192771);
				}
			}
		}
	}

	public TacConfigStore(TacEnvironment env)
	{
		_env = env;
		TacSqlite.EnsureLoaded(env.SqliteDll);
	}

	public TacDisplayState Read()
	{
		JsonObject o = ReadJson(_003CModule_003E.smethod_2<string>(1688955199));
		JsonObject o2 = ReadJson(_003CModule_003E.smethod_4<string>(-162612285));
		var (num, height) = Pair(o2, _003CModule_003E.smethod_3<string>(1262090033));
		while (true)
		{
			int num2 = -1803754464;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -2027422438)) % 4)
				{
				case 2u:
				{
					int num5;
					int num6;
					if (num > 0)
					{
						num5 = 1843763965;
						num6 = 1843763965;
					}
					else
					{
						num5 = 741853583;
						num6 = 741853583;
					}
					num2 = num5 ^ ((int)num3 * -753500432);
					continue;
				}
				case 1u:
				{
					int num4 = Int(o, _003CModule_003E.smethod_4<string>(-848234316));
					height = Int(o, _003CModule_003E.smethod_6<string>(-2130148100));
					num = num4;
					num2 = -1725192035;
					continue;
				}
				case 0u:
					break;
				default:
					return new TacDisplayState
					{
						Width = num,
						Height = height,
						Dpi = Int(o, _003CModule_003E.smethod_6<string>(286085253)),
						FrameRate = Int(o2, _003CModule_003E.smethod_6<string>(1893555499)),
						DefaultFrameRate = Int(o, _003CModule_003E.smethod_5<string>(-341807412)),
						MaxFrameRate = Int(o, _003CModule_003E.smethod_5<string>(-1080678482)),
						VulkanPreferred = Bool(o, _003CModule_003E.smethod_3<string>(2025915537), fallback: false),
						RenderMode = ReadRenderMode(),
						AutoSize = (Int(o, _003CModule_003E.smethod_4<string>(-1497609325)) == 1 || Bool(o2, _003CModule_003E.smethod_5<string>(131171495), fallback: false))
					};
				}
				break;
			}
		}
	}

	public string ApplyDisplay(int width, int height, int dpi, Action<string> log)
	{
		if (width >= 640)
		{
			goto IL_0036;
		}
		goto IL_0542;
		IL_0036:
		int num = -472738283;
		goto IL_0497;
		IL_0497:
		JsonObject o = default;
		bool flag = default;
		(int, int) tuple = default;
		int num5 = default;
		int num6 = default;
		string text = default;
		JsonObject host = default;
		JsonObject local = default;
		bool flag2 = default;
		bool flag3 = default;
		JsonObject o2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -49484006)) % 38)
			{
			case 36u:
				o = ReadJson(_003CModule_003E.smethod_4<string>(-162612285));
				num = -1058521302;
				continue;
			case 35u:
				flag = false;
				num = -698694508;
				continue;
			case 34u:
				break;
			case 33u:
				goto IL_0040;
			case 31u:
				flag = true;
				num = -1431266062;
				continue;
			case 30u:
				goto IL_0080;
			case 29u:
			{
				int num9;
				int num10;
				if (tuple.Item1 == num5)
				{
					num9 = -1609580887;
					num10 = -1609580887;
				}
				else
				{
					num9 = -1554626339;
					num10 = -1554626339;
				}
				num = num9 ^ (int)(num2 * 657907725);
				continue;
			}
			case 28u:
			{
				int num15;
				int num16;
				if (tuple.Item2 == num6)
				{
					num15 = -1119624841;
					num16 = -1119624841;
				}
				else
				{
					num15 = -1376096072;
					num16 = -1376096072;
				}
				num = num15 ^ ((int)num2 * -1375388660);
				continue;
			}
			case 27u:
				goto IL_0100;
			case 26u:
			{
				int num11;
				int num12;
				if (height >= 480)
				{
					num11 = -340187646;
					num12 = -340187646;
				}
				else
				{
					num11 = -1499827789;
					num12 = -1499827789;
				}
				num = num11 ^ ((int)num2 * -549123707);
				continue;
			}
			case 25u:
				text = BackupDb(_003CModule_003E.smethod_3<string>(-274921533));
				num = -953500237;
				continue;
			case 24u:
			{
				int num13;
				int num14;
				if (height <= 4320)
				{
					num13 = -1771184151;
					num14 = -1771184151;
				}
				else
				{
					num13 = -534178029;
					num14 = -534178029;
				}
				num = num13 ^ ((int)num2 * -582294366);
				continue;
			}
			case 23u:
				goto IL_0195;
			case 22u:
				goto IL_01c4;
			case 21u:
				host = ReadJson(_003CModule_003E.smethod_2<string>(1688955199));
				local = ReadJson(_003CModule_003E.smethod_3<string>(-483128222));
				num = -1708929318;
				continue;
			case 20u:
				PinFrameRate(host, local);
				PinFrameGen(host, local);
				num = ((int)num2 * -1793600637) ^ -2055202557;
				continue;
			case 19u:
				goto IL_0233;
			case 18u:
				flag2 = true;
				num = -1366163463;
				continue;
			case 16u:
				goto IL_0263;
			case 15u:
				RequireWritable();
				num = -1054995349;
				continue;
			case 14u:
				flag3 = false;
				num = -311401059;
				continue;
			case 12u:
				goto IL_02af;
			case 11u:
			{
				int num7;
				int num8;
				if (width <= 7680)
				{
					num7 = 1156295338;
					num8 = 1156295338;
				}
				else
				{
					num7 = 821595965;
					num8 = 821595965;
				}
				num = num7 ^ ((int)num2 * -1949689846);
				continue;
			}
			case 10u:
				goto IL_030c;
			case 8u:
				num = ((int)num2 * -372822688) ^ -1642127331;
				continue;
			case 7u:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-452588461));
				defaultInterpolatedStringHandler.AppendFormatted(width);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(344236401));
				defaultInterpolatedStringHandler.AppendFormatted(height);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(714638440));
				defaultInterpolatedStringHandler.AppendFormatted(dpi);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1778159306));
				log(defaultInterpolatedStringHandler.ToStringAndClear());
				num = -302225097;
				continue;
			}
			case 6u:
				flag2 = flag;
				num = -12494364;
				continue;
			case 5u:
				tuple = Pair(o, _003CModule_003E.smethod_5<string>(-1460438160));
				num5 = width;
				num6 = height;
				num = -1686065253;
				continue;
			case 4u:
				num = ((int)num2 * -1102121358) ^ 0x7FA649C4;
				continue;
			case 3u:
				SetDisplay(host, local, width, height, dpi);
				WriteAndPin(host, local);
				o2 = ReadJson(_003CModule_003E.smethod_6<string>(1657487690));
				num = -627490480;
				continue;
			case 2u:
				flag2 = false;
				num = -1366163463;
				continue;
			case 1u:
				goto IL_0444;
			case 0u:
			{
				int num3;
				int num4;
				if (dpi > 640)
				{
					num3 = -199041932;
					num4 = -199041932;
				}
				else
				{
					num3 = -1768210554;
					num4 = -1768210554;
				}
				num = num3 ^ ((int)num2 * -551215170);
				continue;
			}
			case 13u:
				goto IL_0542;
			case 9u:
				throw new TacException(_003CModule_003E.smethod_3<string>(-2051484512));
			case 32u:
				throw new TacException(_003CModule_003E.smethod_6<string>(-1451865138) + text);
			case 37u:
				throw new TacException(_003CModule_003E.smethod_6<string>(150577124));
			default:
				return text;
			}
			break;
			IL_0444:
			int num17;
			if (Int(o2, _003CModule_003E.smethod_6<string>(1094848360)) == 0)
			{
				num = -2063072924;
				num17 = -2063072924;
			}
			else
			{
				num = -1936691632;
				num17 = -1936691632;
			}
			continue;
			IL_0040:
			int num18;
			if (Int(o2, _003CModule_003E.smethod_3<string>(826955539)) == 300)
			{
				num = -1518101447;
				num18 = -1518101447;
			}
			else
			{
				num = -1936691632;
				num18 = -1936691632;
			}
			continue;
			IL_0100:
			int num19;
			if (!flag2)
			{
				num = -1407575979;
				num19 = -1407575979;
			}
			else
			{
				num = -1369749405;
				num19 = -1369749405;
			}
			continue;
			IL_030c:
			int num20;
			if (Int(o2, _003CModule_003E.smethod_3<string>(1894439133)) != width)
			{
				num = -1936691632;
				num20 = -1936691632;
			}
			else
			{
				num = -1973898713;
				num20 = -1973898713;
			}
			continue;
			IL_0233:
			int num21;
			if (flag2 = flag3)
			{
				num = -12494364;
				num21 = -12494364;
			}
			else
			{
				num = -834295894;
				num21 = -834295894;
			}
			continue;
			IL_0195:
			int num22;
			if (Int(o2, _003CModule_003E.smethod_2<string>(1108721749)) == height)
			{
				num = -408224356;
				num22 = -408224356;
			}
			else
			{
				num = -1936691632;
				num22 = -1936691632;
			}
			continue;
			IL_02af:
			int num23;
			if (Bool(o, _003CModule_003E.smethod_3<string>(-1985746310), fallback: true))
			{
				num = -1936691632;
				num23 = -1936691632;
			}
			else
			{
				num = -553772387;
				num23 = -553772387;
			}
			continue;
			IL_0080:
			int num24;
			if (!flag2)
			{
				num = -461047320;
				num24 = -461047320;
			}
			else
			{
				num = -423766563;
				num24 = -423766563;
			}
			continue;
			IL_01c4:
			int num25;
			if (dpi >= 120)
			{
				num = -227447942;
				num25 = -227447942;
			}
			else
			{
				num = -2144533708;
				num25 = -2144533708;
			}
			continue;
			IL_0263:
			int num26;
			if (Int(o2, _003CModule_003E.smethod_2<string>(-383749896)) == dpi)
			{
				num = -28662293;
				num26 = -28662293;
			}
			else
			{
				num = -1936691632;
				num26 = -1936691632;
			}
		}
		goto IL_0036;
		IL_0542:
		flag3 = true;
		num = -1196248418;
		goto IL_0497;
	}

	public string ApplyFrameRate(int fps, Action<string> log)
	{
		if (fps >= 60)
		{
			goto IL_0016;
		}
		goto IL_019f;
		IL_0016:
		int num = -1207265151;
		goto IL_0150;
		IL_0150:
		bool flag = default;
		JsonObject host = default;
		JsonObject jsonObject = default;
		string text = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1265148669)) % 15)
			{
			case 13u:
				flag = false;
				num = -614262407;
				continue;
			case 12u:
				break;
			case 11u:
				RequireWritable();
				num = -740840040;
				continue;
			case 10u:
				num = ((int)num2 * -1835287641) ^ 0x3B154729;
				continue;
			case 9u:
				PinFrameRate(host, jsonObject);
				PinFrameGen(host, jsonObject);
				jsonObject[_003CModule_003E.smethod_4<string>(2039241896)] = fps;
				num = -152118890;
				continue;
			case 8u:
				jsonObject = ReadJson(_003CModule_003E.smethod_6<string>(1119988280));
				num = -1558300158;
				continue;
			case 7u:
				text = BackupDb(_003CModule_003E.smethod_4<string>(798855990));
				host = ReadJson(_003CModule_003E.smethod_3<string>(1980529976));
				num = -2094656461;
				continue;
			case 5u:
				goto IL_00b9;
			case 4u:
				goto IL_00d5;
			case 3u:
				WriteAndPin(host, jsonObject);
				num = (int)((num2 * 271213080) ^ 0xDFCC32);
				continue;
			case 1u:
			{
				int num3;
				int num4;
				if (fps <= 300)
				{
					num3 = 476791058;
					num4 = 476791058;
				}
				else
				{
					num3 = 778003359;
					num4 = 778003359;
				}
				num = num3 ^ (int)(num2 * 819218278);
				continue;
			}
			case 14u:
				goto IL_019f;
			case 2u:
				throw new TacException(_003CModule_003E.smethod_3<string>(-143445129));
			case 6u:
				throw new TacException(_003CModule_003E.smethod_6<string>(667964598) + text);
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(44798511));
				defaultInterpolatedStringHandler.AppendFormatted(fps);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1821759764));
				log(defaultInterpolatedStringHandler.ToStringAndClear());
				return text;
			}
			}
			break;
			IL_00d5:
			int num5;
			if (Int(ReadJson(_003CModule_003E.smethod_5<string>(-1746978609)), _003CModule_003E.smethod_3<string>(-1267306367)) == fps)
			{
				num = -649668012;
				num5 = -649668012;
			}
			else
			{
				num = -832486565;
				num5 = -832486565;
			}
			continue;
			IL_00b9:
			int num6;
			if (flag)
			{
				num = -488631046;
				num6 = -488631046;
			}
			else
			{
				num = -2091010695;
				num6 = -2091010695;
			}
		}
		goto IL_0016;
		IL_019f:
		flag = true;
		num = -1919261645;
		goto IL_0150;
	}

	public string ApplyRenderer(bool openGl, Action<string> log)
	{
		RequireWritable();
		JsonObject jsonObject = default;
		JsonObject local = default;
		string text = default;
		long num3 = default;
		while (true)
		{
			int num = -889916489;
			while (true)
			{
				int num8;
				uint num2;
				switch ((num2 = (uint)(num ^ -1164008828)) % 9)
				{
				case 8u:
					PinFrameGen(jsonObject, local);
					WriteAndPin(jsonObject, local);
					if (!openGl)
					{
						num = (int)(num2 * 368568025) ^ -707759359;
						continue;
					}
					num8 = 1;
					goto IL_0032;
				case 7u:
					jsonObject = ReadJson(_003CModule_003E.smethod_3<string>(1980529976));
					num = -1281377112;
					continue;
				case 6u:
					jsonObject[_003CModule_003E.smethod_3<string>(2025915537)] = !openGl;
					PinFrameRate(jsonObject, local);
					num = -1764222755;
					continue;
				case 5u:
					text = BackupDb(_003CModule_003E.smethod_3<string>(1100900430));
					num = -1336398861;
					continue;
				case 4u:
					num8 = 2;
					goto IL_0032;
				case 2u:
					BackupRendererRegistry();
					num = (int)((num2 * 1242554757) ^ 0x4AA319A4);
					continue;
				case 0u:
					local = ReadJson(_003CModule_003E.smethod_2<string>(-443147151));
					num = -1544246356;
					continue;
				case 3u:
					break;
				default:
					{
						RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_003CModule_003E.smethod_6<string>(-15593787), writable: true) ?? throw new TacException(_003CModule_003E.smethod_3<string>(-1646063217));
						try
						{
							registryKey.SetValue(_003CModule_003E.smethod_5<string>(1388061367), num3, RegistryValueKind.QWord);
							while (true)
							{
								IL_01ce:
								int num4 = -785953907;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ -1164008828)) % 5)
									{
									case 4u:
									{
										int num6;
										if (registryKey.GetValueKind(_003CModule_003E.smethod_6<string>(-959617584)) == RegistryValueKind.QWord)
										{
											num4 = -777173962;
											num6 = -777173962;
										}
										else
										{
											num4 = -460313640;
											num6 = -460313640;
										}
										continue;
									}
									case 1u:
									{
										int num5;
										if (Convert.ToInt64(registryKey.GetValue(_003CModule_003E.smethod_4<string>(2072417531))) != num3)
										{
											num4 = -460313640;
											num5 = -460313640;
										}
										else
										{
											num4 = -1417881691;
											num5 = -1417881691;
										}
										continue;
									}
									default:
										goto end_IL_01a8;
									case 0u:
										break;
									case 2u:
										throw new TacException(_003CModule_003E.smethod_3<string>(-1165543162) + text);
									case 3u:
										goto end_IL_01a8;
									}
									goto IL_01ce;
									continue;
									end_IL_01a8:
									break;
								}
								break;
							}
						}
						finally
						{
							if (registryKey != null)
							{
								while (true)
								{
									IL_0226:
									int num7 = -1595285394;
									while (true)
									{
										switch ((num2 = (uint)(num7 ^ -1164008828)) % 3)
										{
										case 1u:
											goto IL_01f3;
										default:
											goto end_IL_0208;
										case 0u:
											break;
										case 2u:
											goto end_IL_0208;
										}
										goto IL_0226;
										IL_01f3:
										((IDisposable)registryKey).Dispose();
										num7 = ((int)num2 * -1926988516) ^ -554979547;
										continue;
										end_IL_0208:
										break;
									}
									break;
								}
							}
						}
						if (Bool(ReadJson(_003CModule_003E.smethod_2<string>(1688955199)), _003CModule_003E.smethod_6<string>(1898583483), openGl) == openGl)
						{
							num2 = 1530666778u;
							throw new TacException(_003CModule_003E.smethod_2<string>(108451640) + text);
						}
						log(_003CModule_003E.smethod_2<string>(1631685881) + (openGl ? _003CModule_003E.smethod_6<string>(916394530) : _003CModule_003E.smethod_6<string>(-962339413)) + _003CModule_003E.smethod_5<string>(-569542442));
						return text;
					}
					IL_0032:
					num3 = num8;
					num = -498468111;
					continue;
				}
				break;
			}
		}
	}

	public static int ReadRenderMode()
	{
		int result = default;
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_2<string>(-1860354504));
			try
			{
				object obj;
				if (registryKey != null)
				{
					obj = registryKey.GetValue(_003CModule_003E.smethod_3<string>(731504138), 0L);
					if (obj == null)
					{
						goto IL_003c;
					}
					goto IL_004b;
				}
				goto IL_0073;
				IL_0073:
				int num = 1597730937;
				goto IL_0056;
				IL_003c:
				obj = 0L;
				goto IL_004b;
				IL_004b:
				result = Convert.ToInt32(obj);
				num = 1073001791;
				goto IL_0056;
				IL_0056:
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7B2E3975)) % 3)
				{
				case 1u:
					break;
				default:
					goto end_IL_0015;
				case 0u:
					goto IL_0073;
				case 2u:
					goto end_IL_0015;
				}
				obj = null;
				goto IL_003c;
				end_IL_0015:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_00b1:
						int num3 = 292811383;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x7B2E3975)) % 3)
							{
							case 2u:
								goto IL_0081;
							default:
								goto end_IL_0094;
							case 0u:
								break;
							case 1u:
								goto end_IL_0094;
							}
							goto IL_00b1;
							IL_0081:
							((IDisposable)registryKey).Dispose();
							num3 = ((int)num2 * -721630436) ^ -1324687496;
							continue;
							end_IL_0094:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			result = 0;
		}
		return result;
	}

	public static bool AdbEnabled()
	{
		try
		{
			List<RegStep> list = CloudRecipes.Link();
			bool result = default;
			while (true)
			{
				IL_00b5:
				int num = 312410339;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2EC51613)) % 6)
					{
					case 5u:
					{
						int num5;
						int num6;
						if (list.Count <= 0)
						{
							num5 = 1540823751;
							num6 = 1540823751;
						}
						else
						{
							num5 = 82886804;
							num6 = 82886804;
						}
						num = num5 ^ (int)(num2 * 674971491);
						continue;
					}
					case 4u:
					{
						int num3;
						int num4;
						if (list != null)
						{
							num3 = 1111407308;
							num4 = 1111407308;
						}
						else
						{
							num3 = 1672775930;
							num4 = 1672775930;
						}
						num = num3 ^ (int)(num2 * 97301924);
						continue;
					}
					case 2u:
					{
						bool flag = list.All(RegSteps.Matches);
						if (flag)
						{
							SeenOn = true;
						}
						result = flag;
						num = 160634640;
						continue;
					}
					default:
						goto end_IL_008b;
					case 0u:
						break;
					case 1u:
						goto end_IL_008b;
					case 3u:
						return result;
					}
					goto IL_00b5;
					continue;
					end_IL_008b:
					break;
				}
				break;
			}
		}
		catch (Exception ex) when ((ex is CloudUnavailableException || ex is TacException) ? true : false)
		{
		}
		if (!LinkedAt.HasValue)
		{
			uint num2 = 1819723341u;
			return SeenOn;
		}
		return true;
	}

	public static bool EnsureAdbEnabled()
	{
		bool result = default;
		try
		{
			if (!TacInstalled())
			{
				goto IL_0035;
			}
			goto IL_0185;
			IL_0035:
			int num = 924140549;
			goto IL_0128;
			IL_0128:
			List<RegStep> list = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x712C75F9)) % 15)
				{
				case 14u:
					LinkedAt = DateTime.Now;
					num = 1168300335;
					continue;
				case 13u:
					break;
				case 11u:
					goto IL_003f;
				case 10u:
					TacLog.Write(_003CModule_003E.smethod_4<string>(1952617920));
					result = true;
					num = 1867883765;
					continue;
				case 9u:
				{
					int num3;
					int num4;
					if (list.Count <= 0)
					{
						num3 = 1008221772;
						num4 = 1008221772;
					}
					else
					{
						num3 = 710104051;
						num4 = 710104051;
					}
					num = num3 ^ ((int)num2 * -2126869371);
					continue;
				}
				case 7u:
					result = false;
					num = ((int)num2 * -1971326701) ^ -556189474;
					continue;
				case 6u:
					result = false;
					num = (int)(num2 * 414198044) ^ -839953768;
					continue;
				case 2u:
					goto IL_00e5;
				case 1u:
					result = false;
					num = 1148720162;
					continue;
				default:
					goto end_IL_0000;
				case 0u:
					goto IL_0185;
				case 3u:
					goto end_IL_0000;
				case 4u:
					goto end_IL_0000;
				case 5u:
					goto end_IL_0000;
				case 8u:
					result = false;
					goto end_IL_0000;
				case 12u:
					goto end_IL_0000;
				}
				break;
				IL_00e5:
				int num5;
				if (!list.All(RegSteps.Matches))
				{
					num = 978369402;
					num5 = 978369402;
				}
				else
				{
					num = 141904462;
					num5 = 141904462;
				}
				continue;
				IL_003f:
				int num6;
				if (!list.All(RegSteps.Apply))
				{
					num = 74744797;
					num6 = 74744797;
				}
				else
				{
					num = 1364848386;
					num6 = 1364848386;
				}
			}
			goto IL_0035;
			IL_0185:
			list = CloudRecipes.Link();
			int num7;
			if (list != null)
			{
				num = 1982296601;
				num7 = 1982296601;
			}
			else
			{
				num = 1708239148;
				num7 = 1708239148;
			}
			goto IL_0128;
			end_IL_0000:;
		}
		catch (Exception ex)
		{
			TacLog.Write(_003CModule_003E.smethod_3<string>(-1469201252) + ex.Message);
			result = false;
		}
		return result;
	}

	private static bool TacInstalled()
	{
		bool result = default;
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_6<string>(938238539));
			try
			{
				if (registryKey != null)
				{
					while (true)
					{
						int num = -1818933617;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -1257358347)) % 4)
							{
							case 2u:
								result = true;
								num = ((int)num2 * -2067411375) ^ 0x7AF096F2;
								continue;
							case 3u:
								break;
							default:
								goto end_IL_004c;
							case 1u:
								goto end_IL_0015;
							}
							break;
						}
						continue;
						end_IL_004c:
						break;
					}
				}
				RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(_003CModule_003E.smethod_5<string>(1022067213));
				try
				{
					object? obj;
					if (registryKey2 != null)
					{
						obj = registryKey2.GetValue(_003CModule_003E.smethod_6<string>(632768710));
						goto IL_007e;
					}
					goto IL_00be;
					IL_00be:
					int num3 = -1310844565;
					goto IL_009c;
					IL_007e:
					string text = obj as string;
					num3 = -261296412;
					goto IL_009c;
					IL_009c:
					while (true)
					{
						uint num2;
						int num4;
						switch ((num2 = (uint)(num3 ^ -1257358347)) % 4)
						{
						case 2u:
							break;
						case 1u:
							if (text != null)
							{
								num3 = ((int)num2 * -1638612510) ^ -350451273;
								continue;
							}
							num4 = 0;
							goto IL_00d1;
						case 3u:
							goto IL_00be;
						default:
							{
								num4 = ((text.Length > 0) ? 1 : 0);
								goto IL_00d1;
							}
							IL_00d1:
							result = (byte)num4 != 0;
							goto end_IL_0068;
						}
						break;
					}
					obj = null;
					goto IL_007e;
					end_IL_0068:;
				}
				finally
				{
					if (registryKey2 != null)
					{
						while (true)
						{
							IL_010e:
							int num5 = -130338337;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num5 ^ -1257358347)) % 3)
								{
								case 2u:
									goto IL_00dc;
								default:
									goto end_IL_00f0;
								case 0u:
									break;
								case 1u:
									goto end_IL_00f0;
								}
								goto IL_010e;
								IL_00dc:
								((IDisposable)registryKey2).Dispose();
								num5 = (int)((num2 * 1760431411) ^ 0x4B58C57F);
								continue;
								end_IL_00f0:
								break;
							}
							break;
						}
					}
				}
				end_IL_0015:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_014f:
						int num6 = -31882611;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num6 ^ -1257358347)) % 3)
							{
							case 1u:
								goto IL_011d;
							default:
								goto end_IL_0131;
							case 2u:
								break;
							case 0u:
								goto end_IL_0131;
							}
							goto IL_014f;
							IL_011d:
							((IDisposable)registryKey).Dispose();
							num6 = ((int)num2 * -208863728) ^ 0x3D3F6D61;
							continue;
							end_IL_0131:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool AdbNeedsRestart(TacEnvironment env)
	{
		DateTime? dateTime = LinkedAt;
		if (dateTime.HasValue)
		{
			DateTime valueOrDefault = default;
			DateTime valueOrDefault2 = default;
			DateTime valueOrDefault3 = default;
			while (true)
			{
				int num = 2037674005;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x365CF5E6)) % 12)
					{
					case 10u:
						valueOrDefault = dateTime.GetValueOrDefault();
						num = ((int)num2 * -3947926) ^ -1950463387;
						continue;
					case 7u:
					{
						dateTime = env.VmStartTime();
						int num5;
						int num6;
						if (!dateTime.HasValue)
						{
							num5 = 1486180686;
							num6 = 1486180686;
						}
						else
						{
							num5 = 1143896475;
							num6 = 1143896475;
						}
						num = num5 ^ (int)(num2 * 1062269592);
						continue;
					}
					case 6u:
						break;
					case 5u:
						dateTime = TacEnvironment.LauncherStartTime();
						num = (int)(num2 * 513275014) ^ -1098672042;
						continue;
					case 3u:
						valueOrDefault2 = dateTime.GetValueOrDefault();
						num = (int)(num2 * 621578201) ^ -1233085570;
						continue;
					case 2u:
					{
						int num3;
						int num4;
						if (!dateTime.HasValue)
						{
							num3 = 280396789;
							num4 = 280396789;
						}
						else
						{
							num3 = 158836946;
							num4 = 158836946;
						}
						num = num3 ^ (int)(num2 * 2123369057);
						continue;
					}
					case 1u:
						valueOrDefault3 = dateTime.GetValueOrDefault();
						num = ((int)num2 * -1512282545) ^ -2091438329;
						continue;
					case 4u:
						goto end_IL_00f8;
					default:
						return true;
					case 9u:
						return false;
					case 11u:
						return valueOrDefault < valueOrDefault2;
					case 8u:
						goto end_IL_013b;
					}
					int num7;
					if (valueOrDefault3 < valueOrDefault2)
					{
						num = 539545022;
						num7 = 539545022;
					}
					else
					{
						num = 528318011;
						num7 = 528318011;
					}
					continue;
					end_IL_00f8:
					break;
				}
				continue;
				end_IL_013b:
				break;
			}
		}
		return false;
	}

	public static void RestartStaleLauncher(TacEnvironment env, Action<string>? log = null)
	{
		DateTime? dateTime = LinkedAt;
		DateTime valueOrDefault2 = default;
		int num4 = default;
		while (true)
		{
			int num = 1517532124;
			while (true)
			{
				int num9;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x75951CDA)) % 13)
				{
				case 12u:
				{
					int num15;
					if (TacEnvironment.UpdateProcesses.Any(TacEnvironment.AnyProcess))
					{
						num = 1930799519;
						num15 = 1930799519;
					}
					else
					{
						num = 489591159;
						num15 = 489591159;
					}
					continue;
				}
				case 11u:
				{
					valueOrDefault2 = dateTime.GetValueOrDefault();
					int num18;
					int num19;
					if (env.IsVmRunning())
					{
						num18 = -812246770;
						num19 = -812246770;
					}
					else
					{
						num18 = -1002667886;
						num19 = -1002667886;
					}
					num = num18 ^ (int)(num2 * 1358517646);
					continue;
				}
				case 10u:
					dateTime = TacEnvironment.LauncherStartTime();
					num = 2124102362;
					continue;
				case 9u:
				{
					DateTime valueOrDefault3 = dateTime.GetValueOrDefault();
					int num20;
					int num21;
					if (!(valueOrDefault3 >= valueOrDefault2))
					{
						num20 = 290071824;
						num21 = 290071824;
					}
					else
					{
						num20 = 936181377;
						num21 = 936181377;
					}
					num = num20 ^ ((int)num2 * -2026968745);
					continue;
				}
				case 5u:
				{
					int num13;
					int num14;
					if (dateTime.HasValue)
					{
						num13 = 260688224;
						num14 = 260688224;
					}
					else
					{
						num13 = 595552951;
						num14 = 595552951;
					}
					num = num13 ^ ((int)num2 * -1978068842);
					continue;
				}
				case 4u:
				{
					int num16;
					int num17;
					if (!dateTime.HasValue)
					{
						num16 = 826036978;
						num17 = 826036978;
					}
					else
					{
						num16 = 69397771;
						num17 = 69397771;
					}
					num = num16 ^ (int)(num2 * 1460159181);
					continue;
				}
				case 2u:
					log(_003CModule_003E.smethod_4<string>(-332788850));
					num = 982524309;
					continue;
				case 1u:
				{
					int num12;
					if (log == null)
					{
						num = 982524309;
						num12 = 982524309;
					}
					else
					{
						num = 1622218872;
						num12 = 1622218872;
					}
					continue;
				}
				case 6u:
					break;
				case 0u:
					return;
				case 3u:
					return;
				default:
				{
					Process[] processesByName = Process.GetProcessesByName(_003CModule_003E.smethod_6<string>(-1726098103));
					try
					{
						Process[] array = processesByName;
						while (true)
						{
							IL_01ed:
							int num3 = 1406287657;
							while (true)
							{
								int num5;
								switch ((num2 = (uint)(num3 ^ 0x75951CDA)) % 4)
								{
								case 3u:
									goto IL_01b7;
								case 0u:
									break;
								case 1u:
									if (num4 >= array.Length)
									{
										num5 = 1856599568;
										goto IL_0244;
									}
									goto default;
								default:
									{
										Process process = array[num4];
										try
										{
											process.Kill();
										}
										catch (Exception ex)
										{
											TacLog.Write(_003CModule_003E.smethod_4<string>(1832818309) + ex.Message);
										}
										num4++;
										goto IL_026a;
									}
									IL_026a:
									num5 = 219256518;
									goto IL_0244;
									IL_0244:
									while (true)
									{
										int num6;
										switch ((num2 = (uint)(num5 ^ 0x75951CDA)) % 5)
										{
										case 3u:
											break;
										case 0u:
											array = processesByName;
											num5 = ((int)num2 * -1712486210) ^ -1915639320;
											continue;
										case 2u:
											goto IL_026a;
										case 1u:
											num4 = 0;
											goto IL_029c;
										default:
											{
												Process process2 = array[num4];
												try
												{
													process2.WaitForExit(10000);
												}
												catch
												{
												}
												num4++;
												goto IL_02c7;
											}
											IL_029c:
											if (num4 >= array.Length)
											{
												num6 = 1982580805;
												goto IL_02a9;
											}
											goto default;
											IL_02a9:
											switch ((num2 = (uint)(num6 ^ 0x75951CDA)) % 3)
											{
											case 1u:
												break;
											default:
												goto end_IL_01c8;
											case 2u:
												goto IL_02c7;
											case 0u:
												goto end_IL_01c8;
											}
											goto IL_029c;
											IL_02c7:
											num6 = 286505093;
											goto IL_02a9;
										}
										break;
									}
									goto case 1u;
								}
								goto IL_01ed;
								IL_01b7:
								num4 = 0;
								num3 = ((int)num2 * -368427909) ^ -436691122;
								continue;
								end_IL_01c8:
								break;
							}
							break;
						}
					}
					finally
					{
						Process[] array = processesByName;
						while (true)
						{
							IL_0367:
							int num7 = 1863456547;
							while (true)
							{
								switch ((num2 = (uint)(num7 ^ 0x75951CDA)) % 6)
								{
								case 4u:
								{
									int num8;
									if (num4 >= array.Length)
									{
										num7 = 805831254;
										num8 = 805831254;
									}
									else
									{
										num7 = 1829756849;
										num8 = 1829756849;
									}
									continue;
								}
								case 3u:
									array[num4].Dispose();
									num7 = 1037158148;
									continue;
								case 2u:
									num4++;
									num7 = (int)((num2 * 519172824) ^ 0x13269C78);
									continue;
								case 1u:
									num4 = 0;
									num7 = (int)(num2 * 1060959262) ^ -363759610;
									continue;
								default:
									goto end_IL_033d;
								case 5u:
									break;
								case 0u:
									goto end_IL_033d;
								}
								goto IL_0367;
								continue;
								end_IL_033d:
								break;
							}
							break;
						}
					}
					dateTime = TacEnvironment.LauncherStartTime();
					if (dateTime.HasValue)
					{
						goto IL_03ce;
					}
					goto IL_03fd;
				}
				case 8u:
					{
						throw new TacException(_003CModule_003E.smethod_3<string>(-73026648));
					}
					IL_03fd:
					TacLog.Write(_003CModule_003E.smethod_6<string>(190553557));
					num9 = 1615456400;
					goto IL_03d3;
					IL_03d3:
					while (true)
					{
						switch ((num2 = (uint)(num9 ^ 0x75951CDA)) % 6)
						{
						case 4u:
							Thread.Sleep(1500);
							num9 = ((int)num2 * -757362767) ^ 0x79040F8D;
							continue;
						case 2u:
						{
							DateTime valueOrDefault = dateTime.GetValueOrDefault();
							int num10;
							int num11;
							if (!(valueOrDefault < valueOrDefault2))
							{
								num10 = -133756377;
								num11 = -133756377;
							}
							else
							{
								num10 = -1019964287;
								num11 = -1019964287;
							}
							num9 = num10 ^ (int)(num2 * 1782522799);
							continue;
						}
						case 0u:
							break;
						default:
							return;
						case 5u:
							goto IL_03fd;
						case 1u:
							throw new TacException(_003CModule_003E.smethod_2<string>(-1946258481));
						case 3u:
							return;
						}
						break;
					}
					goto IL_03ce;
					IL_03ce:
					num9 = 84386298;
					goto IL_03d3;
				}
				break;
			}
		}
	}

	public static bool IsLinked(TacEnvironment env)
	{
		if (AdbEnabled())
		{
			return !AdbNeedsRestart(env);
		}
		return false;
	}

	public static void RequireAdbReachable(TacEnvironment env)
	{
		EnsureAdbEnabled();
		while (true)
		{
			int num = 1217605530;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x77F42470)) % 4)
				{
				case 2u:
				{
					int num4;
					if (!AdbNeedsRestart(env))
					{
						num3 = 920223323;
						num4 = 920223323;
					}
					else
					{
						num3 = 447763181;
						num4 = 447763181;
					}
					goto IL_0026;
				}
				default:
					return;
				case 0u:
					break;
				case 1u:
					throw new TacException(_003CModule_003E.smethod_3<string>(1948970956));
				case 3u:
					return;
				}
				break;
				IL_0026:
				num = num3 ^ ((int)num2 * -1627176418);
			}
		}
	}

	private void RequireWritable()
	{
		if (_env.IsVmRunning())
		{
			goto IL_000d;
		}
		goto IL_004f;
		IL_000d:
		int num = -1093806552;
		goto IL_0023;
		IL_0023:
		int num3 = default;
		Exception ex = default;
		while (true)
		{
			int num4;
			uint num2;
			int num6;
			switch ((num2 = (uint)(num ^ -312886961)) % 6)
			{
			case 5u:
				break;
			case 2u:
				num3 = 0;
				num = ((int)num2 * -1712357314) ^ -1980349907;
				continue;
			case 3u:
				goto IL_004f;
			case 1u:
				throw new TacException(_003CModule_003E.smethod_3<string>(1357541434));
			case 4u:
				if (num3 >= 4)
				{
					num4 = -409672876;
					goto IL_00fa;
				}
				goto default;
			default:
				{
					try
					{
						TacSqlite.VerifyWriteLockAvailable(_env.ConfigsDb);
						ex = null;
					}
					catch (Exception ex2)
					{
						ex = ex2;
						Thread.Sleep(2500);
						goto IL_0098;
					}
					goto IL_0136;
				}
				IL_0098:
				num3++;
				goto IL_00f5;
				IL_00f5:
				num4 = -1199136634;
				goto IL_00fa;
				IL_00fa:
				while (true)
				{
					switch ((num2 = (uint)(num4 ^ -312886961)) % 7)
					{
					case 6u:
						break;
					case 5u:
						goto IL_00ab;
					case 0u:
						goto IL_00f5;
					default:
						return;
					case 2u:
						goto IL_0136;
					case 3u:
						throw new TacException(_003CModule_003E.smethod_6<string>(1230356489));
					case 4u:
						throw new TacException(_003CModule_003E.smethod_2<string>(-910969902));
					case 1u:
						return;
					}
					break;
					IL_00ab:
					int num5;
					if (!string.Equals(TacSqlite.Scalar(_env.ConfigsDb, _003CModule_003E.smethod_5<string>(1777843246)), _003CModule_003E.smethod_3<string>(1478454347), StringComparison.OrdinalIgnoreCase))
					{
						num4 = -579771849;
						num5 = -579771849;
					}
					else
					{
						num4 = -1192861159;
						num5 = -1192861159;
					}
				}
				goto case 4u;
				IL_0136:
				if (ex == null)
				{
					num4 = -1113079857;
					num6 = -1113079857;
				}
				else
				{
					num4 = -972463952;
					num6 = -972463952;
				}
				goto IL_00fa;
			}
			break;
		}
		goto IL_000d;
		IL_004f:
		ex = null;
		num = -1381078793;
		goto IL_0023;
	}

	internal static void SetDisplay(JsonObject host, JsonObject local, int w, int h, int dpi)
	{
		int num = Gcd(w, h);
		while (true)
		{
			int num2 = -889887873;
			while (true)
			{
				switch ((uint)(num2 ^ -1830695933) % 10u)
				{
				case 9u:
				{
					int num3;
					if (!local.ContainsKey(_003CModule_003E.smethod_2<string>(-1486947478)))
					{
						num2 = -432543456;
						num3 = -432543456;
					}
					else
					{
						num2 = -661617723;
						num3 = -661617723;
					}
					continue;
				}
				case 8u:
					host[_003CModule_003E.smethod_5<string>(-1018733624)] = false;
					num2 = -1780429470;
					continue;
				case 6u:
					host[_003CModule_003E.smethod_2<string>(1748352454)] = w;
					host[_003CModule_003E.smethod_4<string>(-1076774993)] = h;
					host[_003CModule_003E.smethod_3<string>(-1833917265)] = dpi;
					host[_003CModule_003E.smethod_4<string>(-93189628)] = new JsonArray(new JsonNode[2]
					{
						w / num,
						h / num
					});
					num2 = -307606137;
					continue;
				case 5u:
					host[_003CModule_003E.smethod_6<string>(1094848360)] = 0;
					local[_003CModule_003E.smethod_3<string>(1262090033)] = new JsonArray(new JsonNode[2] { w, h });
					local[_003CModule_003E.smethod_3<string>(-1844909348)] = new JsonArray(new JsonNode[2] { w, h });
					num2 = -390786234;
					continue;
				case 4u:
					local[_003CModule_003E.smethod_6<string>(-387169725)] = new JsonArray(new JsonNode[2]
					{
						w / num,
						h / num
					});
					num2 = -432543456;
					continue;
				case 3u:
					local[_003CModule_003E.smethod_5<string>(-179760563)] = new JsonArray(new JsonNode[2] { w, h });
					local[_003CModule_003E.smethod_6<string>(-1467196529)] = 0;
					local[_003CModule_003E.smethod_3<string>(-1985746310)] = false;
					num2 = -1103573476;
					continue;
				case 2u:
					host[_003CModule_003E.smethod_4<string>(1052585144)] = new JsonArray(new JsonNode[2] { w, h });
					num2 = -2046563799;
					continue;
				case 1u:
					host[_003CModule_003E.smethod_5<string>(-272979792)] = false;
					num2 = -1567380784;
					continue;
				default:
					return;
				case 0u:
					break;
				case 7u:
					return;
				}
				break;
			}
		}
	}

	internal static void PinFrameRate(JsonObject host, JsonObject local)
	{
		if (Int(host, _003CModule_003E.smethod_4<string>(138422436)) < 120)
		{
			goto IL_0017;
		}
		goto IL_00b2;
		IL_0017:
		int num = 83423202;
		goto IL_008b;
		IL_008b:
		while (true)
		{
			switch ((uint)(num ^ 0x1E85764C) % 6u)
			{
			case 5u:
				break;
			case 4u:
				host[_003CModule_003E.smethod_6<string>(-1326412977)] = 120;
				num = 38010066;
				continue;
			case 3u:
				goto IL_003c;
			case 1u:
				local[_003CModule_003E.smethod_3<string>(-1267306367)] = 240;
				num = 1223800392;
				continue;
			default:
				return;
			case 0u:
				goto IL_00b2;
			case 2u:
				return;
			}
			break;
			IL_003c:
			int num2;
			if (Int(local, _003CModule_003E.smethod_3<string>(-1267306367)) >= 240)
			{
				num = 1223800392;
				num2 = 1223800392;
			}
			else
			{
				num = 1807279025;
				num2 = 1807279025;
			}
		}
		goto IL_0017;
		IL_00b2:
		host[_003CModule_003E.smethod_4<string>(1582160542)] = 300;
		num = 303073391;
		goto IL_008b;
	}

	public bool ApplyFrameGen(Action<string> log)
	{
		JsonObject jsonObject = default;
		TacFrameGen.Choice forPlay = default;
		JsonObject host = default;
		JsonObject local = default;
		while (true)
		{
			int num = 627180702;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1A741A9F)) % 14)
				{
				case 13u:
				{
					JsonObject jsonObject2 = new JsonObject();
					jsonObject = new JsonObject();
					TacFrameGen.Pin(jsonObject2, jsonObject, forPlay);
					if (jsonObject2.All((KeyValuePair<string, JsonNode> p) => host[p.Key]?.ToJsonString() == p.Value?.ToJsonString()))
					{
						num = ((int)num2 * -2141044025) ^ -792846318;
						continue;
					}
					goto case 5u;
				}
				case 5u:
					BackupDb(_003CModule_003E.smethod_6<string>(150329685));
					PinFrameRate(host, local);
					num = 774183818;
					continue;
				case 11u:
				{
					int num3;
					int num4;
					if (!TacFrameGen.Available(_env))
					{
						num3 = -592996398;
						num4 = -592996398;
					}
					else
					{
						num3 = -1431503746;
						num4 = -1431503746;
					}
					num = num3 ^ ((int)num2 * -1933732063);
					continue;
				}
				case 10u:
					WriteAndPin(host, local);
					num = ((int)num2 * -1359910908) ^ 0x99A81AA;
					continue;
				case 9u:
				{
					Action<string> action = log;
					string obj;
					if (forPlay.Generates)
					{
						obj = _003CModule_003E.smethod_4<string>(1216618935) + TacFrameGen.Describe(forPlay.Multiplier) + (forPlay.LowDelay ? _003CModule_003E.smethod_4<string>(-912741202) : "") + _003CModule_003E.smethod_4<string>(-1703415531);
					}
					else
					{
						obj = (TacFrameGen.Current.Generates ? _003CModule_003E.smethod_6<string>(-1185876864) : _003CModule_003E.smethod_4<string>(-1707104299));
					}
					action(obj);
					num = 1869369783;
					continue;
				}
				case 7u:
					forPlay = TacFrameGen.ForPlay;
					num = ((int)num2 * -1517636680) ^ -74859142;
					continue;
				case 6u:
					host = ReadJson(_003CModule_003E.smethod_3<string>(1980529976));
					local = ReadJson(_003CModule_003E.smethod_5<string>(-1746978609));
					num = 56917976;
					continue;
				case 2u:
					RequireWritable();
					num = 796156683;
					continue;
				case 1u:
					PinFrameGen(host, local);
					num = ((int)num2 * -1722638936) ^ -1666081173;
					continue;
				case 0u:
					if (jsonObject.All((KeyValuePair<string, JsonNode> p) => local[p.Key]?.ToJsonString() == p.Value?.ToJsonString()))
					{
						num = 897269536;
						continue;
					}
					goto case 5u;
				case 12u:
					break;
				case 3u:
					return false;
				case 4u:
					return false;
				default:
					return true;
				}
				break;
			}
		}
	}

	private void PinFrameGen(JsonObject host, JsonObject local)
	{
		if (!TacFrameGen.Available(_env))
		{
			goto IL_0051;
		}
		goto IL_00b5;
		IL_0051:
		int num = -908710267;
		goto IL_0088;
		IL_0088:
		TacFrameGen.Choice forPlay = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -891571469)) % 7)
			{
			case 6u:
			{
				int num5;
				int num6;
				if (!TacFrameGen.SwitchedOffByTac(host))
				{
					num5 = 623134654;
					num6 = 623134654;
				}
				else
				{
					num5 = 2032552970;
					num6 = 2032552970;
				}
				num = num5 ^ (int)(num2 * 1605161968);
				continue;
			}
			case 5u:
				TacLog.Write(_003CModule_003E.smethod_3<string>(-1581956540));
				num = -2076599250;
				continue;
			case 2u:
				break;
			case 0u:
			{
				TacFrameGen.Pin(host, local, forPlay);
				int num3;
				int num4;
				if (!forPlay.Generates)
				{
					num3 = -1827754726;
					num4 = -1827754726;
				}
				else
				{
					num3 = -1284440896;
					num4 = -1284440896;
				}
				num = num3 ^ ((int)num2 * -827012388);
				continue;
			}
			default:
				return;
			case 3u:
				goto IL_00b5;
			case 1u:
				return;
			case 4u:
				return;
			}
			break;
		}
		goto IL_0051;
		IL_00b5:
		forPlay = TacFrameGen.ForPlay;
		num = -2069325848;
		goto IL_0088;
	}

	private void WriteAndPin(JsonObject host, JsonObject local)
	{
		TacSqlite.ExecuteTransaction(_env.ConfigsDb, BuildPinnedWrite(host, local));
	}

	internal static TacSqlite.Statement[] BuildPinnedWrite(JsonObject host, JsonObject local)
	{
		string text = host.ToJsonString();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		int item = default;
		string text2 = default;
		List<TacSqlite.Statement> list2 = default;
		string text3 = default;
		List<string> list3 = default;
		int num9 = default;
		int item2 = default;
		int num6 = default;
		List<string> list4 = default;
		JsonValue jsonValue2 = default;
		JsonValue jsonValue = default;
		bool flag = default;
		string[] array = default;
		string text4 = default;
		List<TacSqlite.Statement> list = default;
		while (true)
		{
			int num = -367997358;
			while (true)
			{
				uint num2;
				int num5;
				int num11;
				switch ((num2 = (uint)(num ^ -917892338)) % 33)
				{
				case 32u:
					defaultInterpolatedStringHandler.AppendFormatted(item);
					num = (int)(num2 * 1422454038) ^ -248655829;
					continue;
				case 31u:
					num5 = ((item > 0) ? 1 : 0);
					goto IL_002e;
				case 30u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-669125008));
					text2 = defaultInterpolatedStringHandler.ToStringAndClear();
					num = -912963239;
					continue;
				case 29u:
					list2.Add(new TacSqlite.Statement(_003CModule_003E.smethod_6<string>(542264998), 1, text3, _003CModule_003E.smethod_3<string>(-483128222)));
					list2.Add(new TacSqlite.Statement(smethod_0(_003CModule_003E.smethod_2<string>(-1851842756), _003CModule_003E.smethod_5<string>(238156248), _003CModule_003E.smethod_6<string>(1657487690), text, list3), 0));
					num = -1638307237;
					continue;
				case 28u:
					num9++;
					num = -1683598325;
					continue;
				case 26u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(611033164));
					defaultInterpolatedStringHandler.AppendFormatted(item2);
					num = -392472668;
					continue;
				case 25u:
					list2.Add(new TacSqlite.Statement(_003CModule_003E.smethod_4<string>(-1924586431), 1, text, _003CModule_003E.smethod_6<string>(1657487690)));
					num = -300549933;
					continue;
				case 24u:
					text3 = local.ToJsonString();
					num = (int)(num2 * 1881124746) ^ -379204011;
					continue;
				case 23u:
				{
					int num7;
					int num8;
					if (num6 <= 0)
					{
						num7 = 423424421;
						num8 = 423424421;
					}
					else
					{
						num7 = 145896910;
						num8 = 145896910;
					}
					num = num7 ^ (int)(num2 * 1156922820);
					continue;
				}
				case 22u:
					list4.Add(_003CModule_003E.smethod_4<string>(578302471) + jsonValue2.ToJsonString());
					num = -1643393322;
					continue;
				case 21u:
					if (Int(host, _003CModule_003E.smethod_6<string>(1094848360)) == 0)
					{
						num = -762325422;
						continue;
					}
					goto IL_01d7;
				case 20u:
					list3.Add(_003CModule_003E.smethod_4<string>(-1790656888) + jsonValue.ToJsonString());
					num = -1476503683;
					continue;
				case 19u:
					list3.Add(_003CModule_003E.smethod_5<string>(206881877));
					list3.Add(_003CModule_003E.smethod_3<string>(-1505226255));
					num = -2066202889;
					continue;
				case 18u:
					if (item2 > 0)
					{
						num = (int)(num2 * 1727624447) ^ -1554540410;
						continue;
					}
					goto IL_01d7;
				case 17u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
					num = ((int)num2 * -1394764134) ^ 0x5180C39A;
					continue;
				case 16u:
					num9 = 0;
					num = (int)((num2 * 1466948700) ^ 0x421B22D3);
					continue;
				case 15u:
				{
					int num13;
					int num14;
					if (!flag)
					{
						num13 = -1181344842;
						num14 = -1181344842;
					}
					else
					{
						num13 = -1540772275;
						num14 = -1540772275;
					}
					num = num13 ^ (int)(num2 * 1210439938);
					continue;
				}
				case 14u:
				{
					(int, int) tuple = Pair(local, _003CModule_003E.smethod_2<string>(-1693773902));
					item2 = tuple.Item1;
					item = tuple.Item2;
					num = -1362743729;
					continue;
				}
				case 13u:
				{
					int num12;
					if (num9 < array.Length)
					{
						num = -568055143;
						num12 = -568055143;
					}
					else
					{
						num = -348728638;
						num12 = -348728638;
					}
					continue;
				}
				case 12u:
				{
					jsonValue = host[_003CModule_003E.smethod_3<string>(-304420436)] as JsonValue;
					int num10;
					if (jsonValue == null)
					{
						num = -1476503683;
						num10 = -1476503683;
					}
					else
					{
						num = -2030537949;
						num10 = -2030537949;
					}
					continue;
				}
				case 11u:
				{
					List<string> list5 = list3;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-812490802));
					defaultInterpolatedStringHandler2.AppendFormatted(text4);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-1733785585));
					defaultInterpolatedStringHandler2.AppendFormatted(num6);
					list5.Add(defaultInterpolatedStringHandler2.ToStringAndClear());
					num = -529706747;
					continue;
				}
				case 10u:
					list4 = new List<string>
					{
						_003CModule_003E.smethod_2<string>(-1821080160),
						_003CModule_003E.smethod_4<string>(-1130223334) + text2,
						_003CModule_003E.smethod_3<string>(-761753392) + text2,
						_003CModule_003E.smethod_3<string>(-2026451592) + text2
					};
					jsonValue2 = local[_003CModule_003E.smethod_5<string>(1708775588)] as JsonValue;
					num = -1516345424;
					continue;
				case 9u:
					list2.Add(new TacSqlite.Statement(smethod_0(_003CModule_003E.smethod_5<string>(-41501439), _003CModule_003E.smethod_2<string>(-328608515), _003CModule_003E.smethod_5<string>(1988673313), text, list3), 0));
					num = -828666535;
					continue;
				case 8u:
					text4 = array[num9];
					num6 = Int(host, text4);
					num = -1406159450;
					continue;
				case 7u:
					list.Add(new TacSqlite.Statement(smethod_0(_003CModule_003E.smethod_4<string>(792713216), _003CModule_003E.smethod_3<string>(-1242273447), _003CModule_003E.smethod_6<string>(1119988280), text3, list4), 0));
					list.Add(new TacSqlite.Statement(smethod_0(_003CModule_003E.smethod_5<string>(811237146), _003CModule_003E.smethod_4<string>(-1395011033), _003CModule_003E.smethod_2<string>(-443147151), text3, list4), 0));
					num = -164750764;
					continue;
				case 6u:
					if (!Bool(local, _003CModule_003E.smethod_2<string>(2023087881), fallback: true))
					{
						num = -1719550185;
						continue;
					}
					goto IL_01d7;
				case 5u:
				{
					int num3;
					int num4;
					if (jsonValue2 == null)
					{
						num3 = 1564036534;
						num4 = 1564036534;
					}
					else
					{
						num3 = 610559759;
						num4 = 610559759;
					}
					num = num3 ^ ((int)num2 * -377521072);
					continue;
				}
				case 4u:
					list2 = new List<TacSqlite.Statement>();
					list2.Add(new TacSqlite.Statement(_003CModule_003E.smethod_4<string>(-1539999121), 0));
					list2.Add(new TacSqlite.Statement(_003CModule_003E.smethod_5<string>(-2012870772), 0));
					list2.Add(new TacSqlite.Statement(_003CModule_003E.smethod_5<string>(1077129309), 0));
					list2.Add(new TacSqlite.Statement(_003CModule_003E.smethod_3<string>(740864696), 0));
					num = -588973806;
					continue;
				case 3u:
					list3 = new List<string>
					{
						_003CModule_003E.smethod_4<string>(-154625127),
						_003CModule_003E.smethod_5<string>(-1191406558) + (Bool(host, _003CModule_003E.smethod_6<string>(1898583483), fallback: false) ? _003CModule_003E.smethod_4<string>(2071807909) : _003CModule_003E.smethod_4<string>(-1562116211))
					};
					array = new string[3]
					{
						_003CModule_003E.smethod_3<string>(1894439133),
						_003CModule_003E.smethod_6<string>(-2130148100),
						_003CModule_003E.smethod_4<string>(-1305315670)
					};
					num = -1853009228;
					continue;
				case 2u:
					list = list2;
					num = ((int)num2 * -868724320) ^ -1718750689;
					continue;
				case 0u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1317396055));
					num = -1649443672;
					continue;
				case 27u:
					break;
				default:
					{
						return list.ToArray();
					}
					IL_01d7:
					num5 = 0;
					goto IL_002e;
					IL_002e:
					flag = (byte)num5 != 0;
					if (num5 == 0)
					{
						num = -2066202889;
						num11 = -2066202889;
					}
					else
					{
						num = -1205859833;
						num11 = -1205859833;
					}
					continue;
				}
				break;
			}
		}
	}

	private string BackupDb(string tag)
	{
		string text = Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_4<string>(-614777868));
		Directory.CreateDirectory(text);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(107091185));
		defaultInterpolatedStringHandler.AppendFormatted(tag);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1703415531));
		defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_6<string>(-143025460));
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1687441215));
		string text2 = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
		TacSqlite.BackupDatabase(_env.ConfigsDb, text2);
		TacKeymapProfiles.ScrubBackup(_env, text2);
		TacEnvironment.Prune(text, _003CModule_003E.smethod_2<string>(-1544216796), 10);
		return text2;
	}

	private static void BackupRendererRegistry()
	{
		string text = Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_6<string>(278830318));
		Directory.CreateDirectory(text);
		StringBuilder stringBuilder = new StringBuilder().AppendLine(_003CModule_003E.smethod_2<string>(1897909560));
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_6<string>(-15593787));
			try
			{
				object? obj;
				if (registryKey != null)
				{
					obj = registryKey.GetValue(_003CModule_003E.smethod_2<string>(-135521191));
					goto IL_005f;
				}
				goto IL_00fc;
				IL_00fc:
				int num = 1130806029;
				goto IL_00de;
				IL_005f:
				object obj2 = obj;
				string value;
				if (obj2 == null)
				{
					value = _003CModule_003E.smethod_3<string>(-1981066031);
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(2030595816));
					defaultInterpolatedStringHandler.AppendFormatted<object>(obj2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-319994656));
					defaultInterpolatedStringHandler.AppendFormatted(registryKey.GetValueKind(_003CModule_003E.smethod_2<string>(-135521191)));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1107319697));
					value = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				stringBuilder.AppendLine(value);
				num = 1185262182;
				goto IL_00de;
				IL_00de:
				uint num2;
				switch ((num2 = (uint)(num ^ 0x78A66B58)) % 3)
				{
				case 1u:
					break;
				default:
					goto end_IL_0046;
				case 0u:
					goto IL_00fc;
				case 2u:
					goto end_IL_0046;
				}
				obj = null;
				goto IL_005f;
				end_IL_0046:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_013c:
						int num3 = 33844128;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x78A66B58)) % 3)
							{
							case 1u:
								goto IL_010a;
							default:
								goto end_IL_011e;
							case 0u:
								break;
							case 2u:
								goto end_IL_011e;
							}
							goto IL_013c;
							IL_010a:
							((IDisposable)registryKey).Dispose();
							num3 = (int)(num2 * 1505994761) ^ -349420959;
							continue;
							end_IL_011e:
							break;
						}
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			stringBuilder.AppendLine(_003CModule_003E.smethod_4<string>(2080404689) + ex.Message);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(15, 1);
		defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(-203430194));
		defaultInterpolatedStringHandler2.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_4<string>(502744799));
		defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(-2040674206));
		File.WriteAllText(Path.Combine(text, defaultInterpolatedStringHandler2.ToStringAndClear()), stringBuilder.ToString());
		TacEnvironment.Prune(text, _003CModule_003E.smethod_3<string>(-215495135), 10);
	}

	public bool HasPubgSettings()
	{
		bool result = default;
		try
		{
			string text = TacSqlite.Scalar(_env.ConfigsDb, _003CModule_003E.smethod_5<string>(158702543), _003CModule_003E.smethod_3<string>(1980529976));
			if (text == null)
			{
				goto IL_00ba;
			}
			while (true)
			{
				int num = -274929720;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -713168470)) % 4)
					{
					case 2u:
						break;
					case 1u:
						goto IL_004e;
					case 3u:
						goto end_IL_0084;
					default:
						goto end_IL_00a5;
					}
					if (text.Length > 0)
					{
						num = ((int)num2 * -1103485895) ^ 0x15EA55B1;
						continue;
					}
					goto IL_00ba;
					IL_004e:
					text = TacSqlite.Scalar(_env.ConfigsDb, _003CModule_003E.smethod_6<string>(1039540536), _003CModule_003E.smethod_6<string>(1119988280));
					if (text != null)
					{
						num = -1302329974;
						continue;
					}
					goto IL_00b7;
					continue;
					end_IL_0084:
					break;
				}
				continue;
				end_IL_00a5:
				break;
			}
			int num3 = ((text.Length > 0) ? 1 : 0);
			goto IL_00bb;
			IL_00b7:
			num3 = 0;
			goto IL_00bb;
			IL_00ba:
			num3 = 0;
			goto IL_00bb;
			IL_00bb:
			result = (byte)num3 != 0;
		}
		catch
		{
			while (true)
			{
				IL_00ed:
				int num4 = -149973008;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ -713168470)) % 3)
					{
					case 1u:
						goto IL_00c1;
					default:
						goto end_IL_00d0;
					case 0u:
						break;
					case 2u:
						goto end_IL_00d0;
					}
					goto IL_00ed;
					IL_00c1:
					result = false;
					num4 = ((int)num2 * -660948614) ^ -1632366865;
					continue;
					end_IL_00d0:
					break;
				}
				break;
			}
		}
		return result;
	}

	private JsonObject ReadJson(string key)
	{
		return (JsonNode.Parse(TacSqlite.Scalar(_env.ConfigsDb, _003CModule_003E.smethod_2<string>(-1695901839), key) ?? throw new TacException(_003CModule_003E.smethod_2<string>(1348438706))) as JsonObject) ?? throw new TacException(_003CModule_003E.smethod_4<string>(-1155411811));
	}

	private static int Int(JsonObject o, string key)
	{
		JsonValue jsonValue = o[key] as JsonValue;
		int result = default;
		double value = default;
		long value2 = default;
		while (true)
		{
			int num = -1014900399;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1378334994)) % 11)
				{
				case 9u:
				{
					int num4;
					int num5;
					if (jsonValue.TryGetValue<int>(out result))
					{
						num4 = -1009353173;
						num5 = -1009353173;
					}
					else
					{
						num4 = -1221099826;
						num5 = -1221099826;
					}
					num = num4 ^ ((int)num2 * -1282454517);
					continue;
				}
				case 8u:
				{
					int num9;
					if (jsonValue.TryGetValue<double>(out value))
					{
						num = -1272792609;
						num9 = -1272792609;
					}
					else
					{
						num = -159056429;
						num9 = -159056429;
					}
					continue;
				}
				case 6u:
				{
					int num6;
					int num7;
					if (jsonValue != null)
					{
						num6 = -2080951429;
						num7 = -2080951429;
					}
					else
					{
						num6 = -1710138965;
						num7 = -1710138965;
					}
					num = num6 ^ ((int)num2 * -1908671494);
					continue;
				}
				case 4u:
				{
					int num8;
					if (jsonValue.TryGetValue<long>(out value2))
					{
						num = -461693482;
						num8 = -461693482;
					}
					else
					{
						num = -462585712;
						num8 = -462585712;
					}
					continue;
				}
				case 2u:
				{
					int num3;
					if (int.TryParse(jsonValue.ToString(), out result))
					{
						num = -1435721103;
						num3 = -1435721103;
					}
					else
					{
						num = -63300563;
						num3 = -63300563;
					}
					continue;
				}
				case 3u:
					break;
				default:
					return -1;
				case 1u:
					return result;
				case 5u:
					return (int)value2;
				case 7u:
					return result;
				case 10u:
					return (int)value;
				}
				break;
			}
		}
	}

	private static bool Bool(JsonObject o, string key, bool fallback)
	{
		JsonValue jsonValue = o[key] as JsonValue;
		bool value = default;
		while (true)
		{
			int num = 1092801556;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x101D1893)) % 7)
				{
				case 6u:
				{
					int num7;
					if (!bool.TryParse(jsonValue.ToString(), out value))
					{
						num = 783566924;
						num7 = 783566924;
					}
					else
					{
						num = 903004558;
						num7 = 903004558;
					}
					continue;
				}
				case 3u:
				{
					int num5;
					int num6;
					if (jsonValue != null)
					{
						num5 = 516533136;
						num6 = 516533136;
					}
					else
					{
						num5 = 267085008;
						num6 = 267085008;
					}
					num = num5 ^ (int)(num2 * 686117252);
					continue;
				}
				case 0u:
				{
					int num3;
					int num4;
					if (jsonValue.TryGetValue<bool>(out value))
					{
						num3 = 508348766;
						num4 = 508348766;
					}
					else
					{
						num3 = 1139559905;
						num4 = 1139559905;
					}
					num = num3 ^ (int)(num2 * 1266360478);
					continue;
				}
				case 2u:
					break;
				case 1u:
					return value;
				case 4u:
					return value;
				default:
					return fallback;
				}
				break;
			}
		}
	}

	private static (int, int) Pair(JsonObject o, string key)
	{
		JsonArray jsonArray = o[key] as JsonArray;
		JsonValue jsonValue2 = default;
		int value2 = default;
		JsonValue jsonValue = default;
		int value = default;
		while (true)
		{
			int num = -1014120796;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -661064167)) % 11)
				{
				case 10u:
					jsonValue2 = jsonArray[1] as JsonValue;
					num = ((int)num2 * -705262243) ^ 0x1EC1DEF4;
					continue;
				case 9u:
				{
					int num13;
					int num14;
					if (!jsonValue2.TryGetValue<int>(out value2))
					{
						num13 = -479662849;
						num14 = -479662849;
					}
					else
					{
						num13 = -197053337;
						num14 = -197053337;
					}
					num = num13 ^ (int)(num2 * 632854603);
					continue;
				}
				case 8u:
				{
					int num5;
					int num6;
					if (jsonValue2 != null)
					{
						num5 = 1815142105;
						num6 = 1815142105;
					}
					else
					{
						num5 = 2099314870;
						num6 = 2099314870;
					}
					num = num5 ^ ((int)num2 * -1510396371);
					continue;
				}
				case 6u:
				{
					int num11;
					int num12;
					if (jsonArray.Count >= 2)
					{
						num11 = 1972537973;
						num12 = 1972537973;
					}
					else
					{
						num11 = 1647181470;
						num12 = 1647181470;
					}
					num = num11 ^ (int)(num2 * 1191203716);
					continue;
				}
				case 5u:
					jsonValue = jsonArray[0] as JsonValue;
					num = ((int)num2 * -591195767) ^ -853585814;
					continue;
				case 3u:
				{
					int num7;
					int num8;
					if (jsonArray != null)
					{
						num7 = 1923941684;
						num8 = 1923941684;
					}
					else
					{
						num7 = 1714309256;
						num8 = 1714309256;
					}
					num = num7 ^ ((int)num2 * -744143662);
					continue;
				}
				case 2u:
				{
					int num9;
					int num10;
					if (jsonValue != null)
					{
						num9 = -284120269;
						num10 = -284120269;
					}
					else
					{
						num9 = -579614507;
						num10 = -579614507;
					}
					num = num9 ^ (int)(num2 * 1590137757);
					continue;
				}
				case 0u:
				{
					int num3;
					int num4;
					if (!jsonValue.TryGetValue<int>(out value))
					{
						num3 = 416470054;
						num4 = 416470054;
					}
					else
					{
						num3 = 1836801002;
						num4 = 1836801002;
					}
					num = num3 ^ (int)(num2 * 1570441821);
					continue;
				}
				case 7u:
					break;
				default:
					return (-1, -1);
				case 4u:
					return (value, value2);
				}
				break;
			}
		}
	}

	private static int Gcd(int a, int b)
	{
		while (true)
		{
			int num;
			int num2;
			if (b == 0)
			{
				num = 1332740914;
				num2 = 1332740914;
			}
			else
			{
				num = 131652244;
				num2 = 131652244;
			}
			while (true)
			{
				switch ((uint)(num ^ 0x26995627) % 4u)
				{
				case 3u:
				{
					int num3 = b;
					b = a % b;
					a = num3;
					num = 1298019509;
					continue;
				}
				case 0u:
					num = 131652244;
					continue;
				case 2u:
					break;
				default:
					return Math.Abs(a);
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	internal static string smethod_0(string name, string evt, string key, string json, IEnumerable<string> markers)
	{
		string value = json.Replace(_003CModule_003E.smethod_6<string>(-1704748972), _003CModule_003E.smethod_5<string>(-2071676191), StringComparison.Ordinal);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		string value2 = default;
		while (true)
		{
			int num = -1801103722;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -815855367)) % 10)
				{
				case 9u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1989083047));
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1669142853));
					defaultInterpolatedStringHandler.AppendFormatted(key);
					num = -978654291;
					continue;
				case 8u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-574232456));
					defaultInterpolatedStringHandler.AppendFormatted(value2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(993396616));
					num = -1567004238;
					continue;
				case 6u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(879644477));
					num = -1286745806;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendFormatted(name);
					num = (int)((num2 * 148041827) ^ 0x70CEBDC8);
					continue;
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1285664313));
					num = -932701889;
					continue;
				case 2u:
					defaultInterpolatedStringHandler.AppendFormatted(evt);
					num = (int)(num2 * 1623364237) ^ -136492423;
					continue;
				case 1u:
					value2 = string.Join(_003CModule_003E.smethod_2<string>(2030998113), markers.Select((string m) => _003CModule_003E.smethod_6<string>(-944286193) + m + _003CModule_003E.smethod_6<string>(2014474554)));
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(121, 6);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(2036852647));
					num = -2023045115;
					continue;
				case 0u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1019428600));
					defaultInterpolatedStringHandler.AppendFormatted(key);
					num = -659150811;
					continue;
				case 5u:
					break;
				default:
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				break;
			}
		}
	}
}
