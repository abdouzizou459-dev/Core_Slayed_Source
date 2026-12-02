using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using PanelLoop.Core.Cloud;
using PanelLoop.Core.Licensing;

namespace PanelLoop.Core.Tac;

public static class TacEngines
{
	private sealed class Lock : IDisposable
	{
		private readonly Mutex _m;

		private readonly bool _mine;

		public Lock(Mutex m)
		{
			_m = m;
			try
			{
				_mine = m.WaitOne(TimeSpan.FromSeconds(60.0));
			}
			catch (AbandonedMutexException)
			{
				_mine = true;
			}
			if (!_mine)
			{
				throw new TacException(_003CModule_003E.smethod_5<string>(1968148835));
			}
		}

		public void Dispose()
		{
			if (_mine)
			{
				while (true)
				{
					int num = 913020376;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x6184C116)) % 3)
						{
						case 1u:
							_m.ReleaseMutex();
							num = ((int)num2 * -483018207) ^ 0x7924058B;
							continue;
						case 2u:
							break;
						default:
							goto end_IL_003f;
						}
						break;
					}
					continue;
					end_IL_003f:
					break;
				}
			}
			_m.Dispose();
		}
	}

	private static string ChoiceFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_3<string>(739661763), _003CModule_003E.smethod_4<string>(-1030696429));

	public static TacEngine? Chosen
	{
		get
		{
			TacEngine? tacEngine2 = default;
			try
			{
				if (File.Exists(ChoiceFile))
				{
					goto IL_0035;
				}
				goto IL_005b;
				IL_0035:
				int num = -1836327696;
				goto IL_003a;
				IL_003a:
				while (true)
				{
					uint num2;
					TacEngine? tacEngine;
					switch ((num2 = (uint)(num ^ -6214745)) % 4)
					{
					case 3u:
					{
						if (!Enum.TryParse<TacEngine>(File.ReadAllText(ChoiceFile).Trim(), out var result))
						{
							num = ((int)num2 * -1671860491) ^ 0x4D54672D;
							continue;
						}
						tacEngine = result;
						goto IL_0073;
					}
					case 0u:
						break;
					case 1u:
						goto IL_005b;
					default:
						{
							tacEngine = tacEngine2;
							goto IL_0073;
						}
						IL_0073:
						tacEngine2 = tacEngine;
						goto end_IL_0000;
					}
					break;
				}
				goto IL_0035;
				IL_005b:
				tacEngine2 = null;
				num = -467167255;
				goto IL_003a;
				end_IL_0000:;
			}
			catch
			{
				TacEngine? tacEngine3 = default;
				while (true)
				{
					IL_00c0:
					int num3 = -1705740843;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ -6214745)) % 4)
						{
						case 2u:
							tacEngine3 = null;
							num3 = (int)((num2 * 582790670) ^ 0x250ED4FE);
							continue;
						case 1u:
							tacEngine2 = tacEngine3;
							num3 = ((int)num2 * -1802196811) ^ 0x4CA761CD;
							continue;
						default:
							goto end_IL_009f;
						case 0u:
							break;
						case 3u:
							goto end_IL_009f;
						}
						goto IL_00c0;
						continue;
						end_IL_009f:
						break;
					}
					break;
				}
			}
			return tacEngine2;
		}
		set
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(ChoiceFile));
				if (value.HasValue)
				{
					goto IL_0019;
				}
				goto IL_0080;
				IL_0019:
				int num = -2140828337;
				goto IL_005b;
				IL_005b:
				TacEngine valueOrDefault = default;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -646490383)) % 5)
					{
					case 3u:
						break;
					case 2u:
						File.WriteAllText(ChoiceFile, valueOrDefault.ToString());
						num = ((int)num2 * -1835238934) ^ 0x3B9DB11D;
						continue;
					case 1u:
						valueOrDefault = value.GetValueOrDefault();
						num = ((int)num2 * -633686468) ^ 0x7496A65B;
						continue;
					default:
						return;
					case 0u:
						goto IL_0080;
					case 4u:
						return;
					}
					break;
				}
				goto IL_0019;
				IL_0080:
				File.Delete(ChoiceFile);
				num = -1326700535;
				goto IL_005b;
			}
			catch
			{
			}
		}
	}

	public static TacEngine Installed(TacEnvironment env)
	{
		if (TacDirectX.IsLite(env))
		{
			goto IL_00b0;
		}
		goto IL_010a;
		IL_00b0:
		int num = 1518243632;
		goto IL_00b5;
		IL_00b5:
		int num3 = default;
		TacEngine result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x6C143239)) % 13)
			{
			case 12u:
			{
				int num6;
				int num7;
				if (num3 == 1)
				{
					num6 = 685658304;
					num7 = 685658304;
				}
				else
				{
					num6 = 463014771;
					num7 = 463014771;
				}
				num = num6 ^ (int)(num2 * 1779484662);
				continue;
			}
			case 11u:
				num = (int)(num2 * 1120963244) ^ -298848497;
				continue;
			case 10u:
			{
				int num4;
				int num5;
				if (num3 == 2)
				{
					num4 = 1464967525;
					num5 = 1464967525;
				}
				else
				{
					num4 = 2052646912;
					num5 = 2052646912;
				}
				num = num4 ^ (int)(num2 * 432626319);
				continue;
			}
			case 9u:
				result = TacEngine.Auto;
				num = 1091817655;
				continue;
			case 7u:
				num3 = TacConfigStore.ReadRenderMode();
				num = 869118983;
				continue;
			case 5u:
				result = TacEngine.OpenGl;
				num = 1014967795;
				continue;
			case 4u:
				num = ((int)num2 * -920874028) ^ 0x7254C20;
				continue;
			case 1u:
				result = TacEngine.Vulkan;
				num = 1091817655;
				continue;
			case 0u:
				break;
			case 8u:
				goto IL_010a;
			case 2u:
				return TacEngine.const_4;
			case 3u:
				return TacEngine.DirectX;
			default:
				return result;
			}
			break;
		}
		goto IL_00b0;
		IL_010a:
		int num8;
		if (!TacDirectX.IsActive(env))
		{
			num = 1687825888;
			num8 = 1687825888;
		}
		else
		{
			num = 990766476;
			num8 = 990766476;
		}
		goto IL_00b5;
	}

	public static TacEngine Current(TacEnvironment env)
	{
		TacEngine tacEngine = Installed(env);
		bool flag2 = default;
		bool flag = default;
		TacEngine valueOrDefault = default;
		TacEngine? chosen = default;
		while (true)
		{
			int num = -37402447;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -866026255)) % 14)
				{
				case 13u:
					flag2 = false;
					num = -1199228688;
					continue;
				case 12u:
					flag = tacEngine == TacEngine.Vulkan;
					num = ((int)num2 * -600718611) ^ -2126737673;
					continue;
				case 11u:
				{
					int num8;
					int num9;
					if ((uint)(valueOrDefault - 3) > 1u)
					{
						num8 = -524941940;
						num9 = -524941940;
					}
					else
					{
						num8 = -1781380383;
						num9 = -1781380383;
					}
					num = num8 ^ ((int)num2 * -1452293262);
					continue;
				}
				case 10u:
				{
					int num4;
					int num5;
					if (!flag)
					{
						num4 = -1542593234;
						num5 = -1542593234;
					}
					else
					{
						num4 = -427656761;
						num5 = -427656761;
					}
					num = num4 ^ ((int)num2 * -2000987921);
					continue;
				}
				case 7u:
				{
					int num6;
					int num7;
					if (!chosen.HasValue)
					{
						num6 = 1597394141;
						num7 = 1597394141;
					}
					else
					{
						num6 = 1894361458;
						num7 = 1894361458;
					}
					num = num6 ^ ((int)num2 * -1756496801);
					continue;
				}
				case 5u:
					flag = flag2;
					num = -851005068;
					continue;
				case 4u:
					flag2 = true;
					num = ((int)num2 * -836686026) ^ -1372700828;
					continue;
				case 3u:
				{
					int num3;
					if (flag)
					{
						num = -316045336;
						num3 = -316045336;
					}
					else
					{
						num = -1134022213;
						num3 = -1134022213;
					}
					continue;
				}
				case 2u:
					chosen = Chosen;
					num = (int)((num2 * 1509542079) ^ 0x22C0E4C);
					continue;
				case 1u:
					num = (int)((num2 * 124492768) ^ 0x6BF15510);
					continue;
				case 0u:
					valueOrDefault = chosen.GetValueOrDefault();
					num = ((int)num2 * -766259) ^ -1920436962;
					continue;
				case 6u:
					break;
				default:
					return tacEngine;
				case 9u:
					return Chosen.Value;
				}
				break;
			}
		}
	}

	public static string? RendererProblem(TacEnvironment env)
	{
		string path = TacDirectX.RendererDir(env);
		string[] array = new string[2]
		{
			_003CModule_003E.smethod_6<string>(397443218),
			_003CModule_003E.smethod_4<string>(-1158483198)
		};
		string text = default;
		int num3 = default;
		while (true)
		{
			int num = 573566396;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x18FBE2F8)) % 18)
				{
				case 17u:
				{
					int num9;
					if (!File.Exists(Path.Combine(path, _003CModule_003E.smethod_3<string>(-1577276261))))
					{
						num = 1397571543;
						num9 = 1397571543;
					}
					else
					{
						num = 1494716631;
						num9 = 1494716631;
					}
					continue;
				}
				case 16u:
				{
					int num6;
					int num7;
					if (!File.Exists(Path.Combine(path, text)))
					{
						num6 = 2115156770;
						num7 = 2115156770;
					}
					else
					{
						num6 = 2077453315;
						num7 = 2077453315;
					}
					num = num6 ^ ((int)num2 * -272684203);
					continue;
				}
				case 15u:
				{
					int num11;
					if (File.Exists(Path.Combine(path, _003CModule_003E.smethod_3<string>(1097637380))))
					{
						num = 1856167005;
						num11 = 1856167005;
					}
					else
					{
						num = 1069185201;
						num11 = 1069185201;
					}
					continue;
				}
				case 14u:
					num3 = 0;
					num = ((int)num2 * -2074672119) ^ -1551791094;
					continue;
				case 12u:
					text = array[num3];
					num = 1655845524;
					continue;
				case 10u:
				{
					int num5;
					if (num3 >= array.Length)
					{
						num = 1175277599;
						num5 = 1175277599;
					}
					else
					{
						num = 1813592700;
						num5 = 1813592700;
					}
					continue;
				}
				case 7u:
				{
					int num10;
					if (!File.Exists(Path.Combine(path, _003CModule_003E.smethod_2<string>(-343319093))))
					{
						num = 1789842727;
						num10 = 1789842727;
					}
					else
					{
						num = 611962746;
						num10 = 611962746;
					}
					continue;
				}
				case 6u:
					num = ((int)num2 * -506498545) ^ -1033818160;
					continue;
				case 5u:
				{
					int num8;
					if (string.IsNullOrWhiteSpace(FileVersionInfo.GetVersionInfo(Path.Combine(path, _003CModule_003E.smethod_4<string>(-1158483198))).FileVersion))
					{
						num = 1689306879;
						num8 = 1689306879;
					}
					else
					{
						num = 1101914004;
						num8 = 1101914004;
					}
					continue;
				}
				case 3u:
				{
					int num4;
					if (!File.Exists(Path.Combine(path, _003CModule_003E.smethod_4<string>(6337277))))
					{
						num = 1789842727;
						num4 = 1789842727;
					}
					else
					{
						num = 1946614959;
						num4 = 1946614959;
					}
					continue;
				}
				case 1u:
					num3++;
					num = 1194549786;
					continue;
				case 4u:
					break;
				case 0u:
					return _003CModule_003E.smethod_6<string>(-1194943076) + text + _003CModule_003E.smethod_6<string>(-657443666);
				default:
					return null;
				case 8u:
					return null;
				case 9u:
					return _003CModule_003E.smethod_2<string>(1883198982);
				case 11u:
					return null;
				case 13u:
					return _003CModule_003E.smethod_4<string>(906370053);
				}
				break;
			}
		}
	}

	public static void Apply(TacEnvironment env, TacConfigStore config, TacEngine engine, Action<string> log)
	{
		if (engine == TacEngine.Auto)
		{
			goto IL_024f;
		}
		goto IL_02e9;
		IL_024f:
		int num = -1617657140;
		goto IL_0254;
		IL_0254:
		bool flag = default;
		TacEngine tacEngine = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -78703428)) % 29)
			{
			case 28u:
				break;
			case 27u:
				Chosen = engine;
				num = -832857146;
				continue;
			case 26u:
			{
				int num5;
				int num6;
				if ((uint)(engine - 3) > 1u)
				{
					num5 = -1176952886;
					num6 = -1176952886;
				}
				else
				{
					num5 = -238513533;
					num6 = -238513533;
				}
				num = num5 ^ ((int)num2 * -1346936591);
				continue;
			}
			case 25u:
				goto IL_0081;
			case 24u:
				goto IL_0091;
			case 23u:
				num = (int)((num2 * 1470151777) ^ 0xBB92651);
				continue;
			case 21u:
				flag = false;
				num = -1594149629;
				continue;
			case 20u:
				TacDirectX.Remove(env, log);
				num = (int)((num2 * 1473322166) ^ 0x4EF01564);
				continue;
			case 19u:
				num = ((int)num2 * -187497040) ^ 0x2CF723AC;
				continue;
			case 18u:
				flag = true;
				num = ((int)num2 * -1085406133) ^ 0x729361B5;
				continue;
			case 16u:
				flag = true;
				num = ((int)num2 * -1436397671) ^ -381183636;
				continue;
			case 15u:
				goto IL_0121;
			case 14u:
				flag = false;
				num = -2024898372;
				continue;
			case 13u:
				flag = false;
				num = -925540030;
				continue;
			case 12u:
				TacDirectX.InstallWatermark(env, log);
				num = (int)((num2 * 630579629) ^ 0x451959E6);
				continue;
			case 11u:
				TacDirectX.InstallGlWatermark(env, log);
				num = -86336403;
				continue;
			case 10u:
			{
				int num3;
				int num4;
				if ((uint)(engine - 3) <= 1u)
				{
					num3 = -1842115056;
					num4 = -1842115056;
				}
				else
				{
					num3 = -12914725;
					num4 = -12914725;
				}
				num = num3 ^ ((int)num2 * -886482335);
				continue;
			}
			case 9u:
				num = ((int)num2 * -940135731) ^ 0x1AC831C4;
				continue;
			case 7u:
				flag = true;
				num = ((int)num2 * -1618087415) ^ -536940956;
				continue;
			case 6u:
				log(TacDisplayPlan.EngineName(engine) + _003CModule_003E.smethod_5<string>(566597153));
				num = -222577184;
				continue;
			case 4u:
				config.ApplyRenderer(openGl: false, log);
				num = -1641274485;
				continue;
			case 3u:
				goto IL_0206;
			case 2u:
				TacLicense.RequirePro();
				num = (int)((num2 * 1523670778) ^ 0x36975ACE);
				continue;
			case 1u:
				config.ApplyRenderer(openGl: true, log);
				num = ((int)num2 * -1865648825) ^ -1904938573;
				continue;
			case 0u:
				goto end_IL_0254;
			default:
				return;
			case 5u:
				goto IL_02e9;
			case 8u:
				throw new TacException(_003CModule_003E.smethod_4<string>(2143684572) + TacDisplayPlan.EngineName(tacEngine) + _003CModule_003E.smethod_2<string>(-431351007));
			case 22u:
				throw new TacException(_003CModule_003E.smethod_3<string>(-1957664636));
			case 17u:
				return;
			}
			int num7 = (int)engine;
			goto IL_001c;
			IL_0206:
			int num8;
			if (engine != TacEngine.OpenGl)
			{
				num = -1885897283;
				num8 = -1885897283;
			}
			else
			{
				num = -447940925;
				num8 = -447940925;
			}
			continue;
			IL_0091:
			int num9;
			if (!flag)
			{
				num = -2146231878;
				num9 = -2146231878;
			}
			else
			{
				num = -88351362;
				num9 = -88351362;
			}
			continue;
			IL_0081:
			if (!flag)
			{
				num = -874625989;
				continue;
			}
			num7 = 1;
			goto IL_001c;
			IL_0121:
			int num10;
			if (flag)
			{
				num = -1379577225;
				num10 = -1379577225;
			}
			else
			{
				num = -222577184;
				num10 = -222577184;
			}
			continue;
			IL_001c:
			tacEngine = (TacEngine)num7;
			int num11;
			if (Installed(env) != tacEngine)
			{
				num = -594635648;
				num11 = -594635648;
			}
			else
			{
				num = -783067;
				num11 = -783067;
			}
			continue;
			end_IL_0254:
			break;
		}
		goto IL_024f;
		IL_02e9:
		int num12;
		if ((uint)(engine - 3) > 1u)
		{
			num = -86512613;
			num12 = -86512613;
		}
		else
		{
			num = -1554780114;
			num12 = -1554780114;
		}
		goto IL_0254;
	}

	public static string? PrepareForPlay(TacEnvironment env, Action<string> log)
	{
		Lock obj = Gate();
		try
		{
			TacEngine? tacEngine = Chosen;
			TacEngine tacEngine3 = default;
			bool flag = default;
			while (true)
			{
				int num = 1271460468;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x10FE3969)) % 14)
					{
					case 13u:
						EndLocked(env, log);
						num = (int)(num2 * 1652032337) ^ -240508567;
						continue;
					case 11u:
					{
						int num6;
						int num7;
						if (!tacEngine.HasValue)
						{
							num6 = 1991851148;
							num7 = 1991851148;
						}
						else
						{
							num6 = 920707857;
							num7 = 920707857;
						}
						num = num6 ^ ((int)num2 * -279976691);
						continue;
					}
					case 10u:
						tacEngine3 = Installed(env);
						num = ((int)num2 * -1194139419) ^ 0x73151C1A;
						continue;
					case 9u:
						flag = false;
						num = 1507689027;
						continue;
					case 7u:
						flag = true;
						num = ((int)num2 * -1426820189) ^ 0x6D842700;
						continue;
					case 6u:
						EndLocked(env, log);
						num = 1419484101;
						continue;
					case 5u:
					{
						int num4;
						int num5;
						if (tacEngine3 == TacEngine.Auto)
						{
							num4 = 702261338;
							num5 = 702261338;
						}
						else
						{
							num4 = 1072192543;
							num5 = 1072192543;
						}
						num = num4 ^ ((int)num2 * -1875251250);
						continue;
					}
					case 4u:
					{
						TacEngine valueOrDefault = tacEngine.GetValueOrDefault();
						int num9;
						int num10;
						if ((uint)(valueOrDefault - 3) <= 1u)
						{
							num9 = -1216750156;
							num10 = -1216750156;
						}
						else
						{
							num9 = -2140023190;
							num10 = -2140023190;
						}
						num = num9 ^ (int)(num2 * 409455515);
						continue;
					}
					case 3u:
					{
						int num8;
						if (!tacEngine.HasValue)
						{
							num = 830346070;
							num8 = 830346070;
						}
						else
						{
							num = 2043150365;
							num8 = 2043150365;
						}
						continue;
					}
					case 2u:
					{
						int num3;
						if (!flag)
						{
							num = 1537488146;
							num3 = 1537488146;
						}
						else
						{
							num = 616123359;
							num3 = 616123359;
						}
						continue;
					}
					case 0u:
						tacEngine = (Chosen = tacEngine3);
						num = (int)((num2 * 1008549705) ^ 0x6D32D40C);
						continue;
					case 8u:
						break;
					case 1u:
						return Marks(env, log);
					default:
						Marks(env, log);
						return null;
					}
					break;
				}
			}
		}
		finally
		{
			if (obj != null)
			{
				while (true)
				{
					IL_01fc:
					int num11 = 736207417;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num11 ^ 0x10FE3969)) % 3)
						{
						case 1u:
							goto IL_01ca;
						default:
							goto end_IL_01de;
						case 0u:
							break;
						case 2u:
							goto end_IL_01de;
						}
						goto IL_01fc;
						IL_01ca:
						((IDisposable)obj).Dispose();
						num11 = ((int)num2 * -938954650) ^ -976379125;
						continue;
						end_IL_01de:
						break;
					}
					break;
				}
			}
		}
	}

	public static bool EndSession(TacEnvironment env, Action<string> log)
	{
		Lock obj = Gate();
		try
		{
			bool result = EndLocked(env, log);
			if (!TacEnvironment.VmProcesses.Any(TacEnvironment.AnyProcess))
			{
				try
				{
					if (TacDirectX.RestFree(env, log))
					{
						while (true)
						{
							IL_0075:
							int num = -227088915;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num ^ -1782122022)) % 3)
								{
								case 2u:
									goto IL_0043;
								default:
									goto end_IL_0057;
								case 0u:
									break;
								case 1u:
									goto end_IL_0057;
								}
								goto IL_0075;
								IL_0043:
								TacLog.Write(_003CModule_003E.smethod_4<string>(-1850248003));
								num = -1009942926;
								continue;
								end_IL_0057:
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex) when ((ex is TacException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
				{
					TacLog.Write(_003CModule_003E.smethod_5<string>(759918373) + ex.Message);
				}
			}
			return result;
		}
		finally
		{
			if (obj != null)
			{
				while (true)
				{
					IL_0108:
					int num3 = -1513607518;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ -1782122022)) % 3)
						{
						case 1u:
							goto IL_00d6;
						default:
							goto end_IL_00ea;
						case 0u:
							break;
						case 2u:
							goto end_IL_00ea;
						}
						goto IL_0108;
						IL_00d6:
						((IDisposable)obj).Dispose();
						num3 = (int)(num2 * 844539214) ^ -149539728;
						continue;
						end_IL_00ea:
						break;
					}
					break;
				}
			}
		}
	}

	private static bool EndLocked(TacEnvironment env, Action<string> log)
	{
		if (TacEnvironment.VmProcesses.Any(TacEnvironment.AnyProcess))
		{
			goto IL_0082;
		}
		goto IL_00ea;
		IL_00ea:
		TacEngine tacEngine = Installed(env);
		int num = -1062273809;
		goto IL_00ac;
		IL_00ac:
		bool flag = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -759211155)) % 11)
			{
			case 10u:
				flag = true;
				num = ((int)num2 * -532355606) ^ 0x5E6B01F9;
				continue;
			case 9u:
				num = (int)((num2 * 1302827996) ^ 0x47B1640);
				continue;
			case 6u:
				TacDirectX.InstallWatermark(env, log);
				num = -1275565480;
				continue;
			case 5u:
			{
				int num3;
				int num4;
				if ((uint)(tacEngine - 3) > 1u)
				{
					num3 = -1080224151;
					num4 = -1080224151;
				}
				else
				{
					num3 = -2020969405;
					num4 = -2020969405;
				}
				num = num3 ^ ((int)num2 * -1853359869);
				continue;
			}
			case 3u:
				break;
			case 2u:
				goto IL_0089;
			case 0u:
				flag = false;
				num = -141087440;
				continue;
			case 1u:
				goto IL_00ea;
			default:
				TacLog.Write(_003CModule_003E.smethod_3<string>(-779057279));
				return true;
			case 7u:
				return false;
			case 8u:
				return false;
			}
			break;
			IL_0089:
			int num5;
			if (!flag)
			{
				num = -1038226907;
				num5 = -1038226907;
			}
			else
			{
				num = -1048714373;
				num5 = -1048714373;
			}
		}
		goto IL_0082;
		IL_0082:
		num = -1543072957;
		goto IL_00ac;
	}

	private static string? Marks(TacEnvironment env, Action<string> log)
	{
		string result = default;
		try
		{
			IReadOnlyDictionary<string, byte[]> readOnlyDictionary = CloudRecipes.PictureFiles();
			TacEngine tacEngine = Installed(env);
			if ((uint)tacEngine <= 1u)
			{
				goto IL_0085;
			}
			goto IL_019e;
			IL_0085:
			int num = -1968964311;
			goto IL_015f;
			IL_015f:
			bool flag = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -522995259)) % 11)
				{
				case 9u:
					flag = true;
					num = (int)(num2 * 439841942) ^ -1489789677;
					continue;
				case 8u:
					TacLog.Write(_003CModule_003E.smethod_3<string>(-2064108120) + ((TacLicense.LeaseForCloud == null) ? _003CModule_003E.smethod_5<string>(-1711477050) : _003CModule_003E.smethod_6<string>(-436459809)) + _003CModule_003E.smethod_6<string>(779896645));
					result = null;
					num = -1732350866;
					continue;
				case 7u:
					num = ((int)num2 * -1160905408) ^ -1754102158;
					continue;
				case 6u:
					break;
				case 5u:
				{
					int num3;
					int num4;
					if (TacDirectX.VulkanWatermarkCurrent(env, readOnlyDictionary))
					{
						num3 = 919737229;
						num4 = 919737229;
					}
					else
					{
						num3 = 1211277256;
						num4 = 1211277256;
					}
					num = num3 ^ (int)(num2 * 712890283);
					continue;
				}
				case 3u:
					TacDirectX.InstallWatermark(env, log, readOnlyDictionary);
					num = (int)((num2 * 976968248) ^ 0x1C62FB57);
					continue;
				case 2u:
					TacDirectX.InstallGlWatermark(env, (string _) =>
					{
					}, readOnlyDictionary[_003CModule_003E.smethod_5<string>(1067107108)]);
					num = -56826607;
					continue;
				case 1u:
					goto IL_0114;
				case 0u:
					goto IL_0145;
				default:
					goto end_IL_0000;
				case 10u:
					goto IL_019e;
				case 4u:
					goto end_IL_0000;
				}
				break;
				IL_0145:
				int num5;
				if (flag)
				{
					num = -1636393997;
					num5 = -1636393997;
				}
				else
				{
					num = -290117729;
					num5 = -290117729;
				}
				continue;
				IL_0114:
				int num6;
				if (TacDirectX.GlWatermarkIn(env, readOnlyDictionary[_003CModule_003E.smethod_2<string>(-1075237586)]))
				{
					num = -56826607;
					num6 = -56826607;
				}
				else
				{
					num = -1609363675;
					num6 = -1609363675;
				}
			}
			goto IL_0085;
			IL_019e:
			flag = false;
			num = -638628878;
			goto IL_015f;
			end_IL_0000:;
		}
		catch (Exception ex) when ((ex is CloudUnavailableException || ex is TacException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			TacLog.Write(_003CModule_003E.smethod_2<string>(-736849030) + ex.Message);
			while (true)
			{
				IL_028e:
				int num7 = -1956672836;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num7 ^ -522995259)) % 5)
					{
					case 4u:
						EnsureMarks(env, log);
						num7 = ((int)num2 * -150997895) ^ -2103272151;
						continue;
					case 1u:
					{
						int num8;
						int num9;
						if (ex is CloudUnavailableException)
						{
							num8 = -1099357851;
							num9 = -1099357851;
						}
						else
						{
							num8 = -1786120180;
							num9 = -1786120180;
						}
						num7 = num8 ^ (int)(num2 * 836969623);
						continue;
					}
					case 0u:
						if (TacPictureQuality.Load().Upscale <= 0)
						{
							num7 = (int)(num2 * 1579119275) ^ -1753513474;
							continue;
						}
						obj = _003CModule_003E.smethod_5<string>(-79054688);
						goto IL_02a2;
					case 3u:
						break;
					default:
						{
							obj = null;
							goto IL_02a2;
						}
						IL_02a2:
						result = (string)obj;
						goto end_IL_0268;
					}
					goto IL_028e;
					continue;
					end_IL_0268:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static void EnsureMarks(TacEnvironment env, Action<string> log)
	{
		try
		{
			if (!TacDirectX.WatermarkPresent)
			{
				goto IL_00c5;
			}
			goto IL_015d;
			IL_00c5:
			int num = -726147525;
			goto IL_0117;
			IL_0117:
			TacEngine tacEngine = default;
			bool flag = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1604278071)) % 13)
				{
				case 12u:
				{
					int num5;
					int num6;
					if (TacDirectX.VulkanWatermarkCurrent(env))
					{
						num5 = 1324485312;
						num6 = 1324485312;
					}
					else
					{
						num5 = 504462177;
						num6 = 504462177;
					}
					num = num5 ^ (int)(num2 * 1128416432);
					continue;
				}
				case 10u:
					TacDirectX.InstallGlWatermark(env, (string _) =>
					{
					});
					num = -2115809843;
					continue;
				case 7u:
					break;
				case 6u:
				{
					int num3;
					int num4;
					if ((uint)tacEngine > 1u)
					{
						num3 = 1605784433;
						num4 = 1605784433;
					}
					else
					{
						num3 = 1331403389;
						num4 = 1331403389;
					}
					num = num3 ^ (int)(num2 * 471073411);
					continue;
				}
				case 5u:
					num = (int)((num2 * 952215675) ^ 0x168D5605);
					continue;
				case 4u:
					goto end_IL_0117;
				case 3u:
					TacDirectX.InstallWatermark(env, log);
					num = ((int)num2 * -921640785) ^ -1361863144;
					continue;
				case 2u:
					flag = false;
					num = -822136165;
					continue;
				case 1u:
					goto IL_00ec;
				case 0u:
					flag = true;
					num = (int)((num2 * 2001790117) ^ 0x558E209F);
					continue;
				default:
					return;
				case 9u:
					goto IL_015d;
				case 8u:
					return;
				case 11u:
					return;
				}
				int num7;
				if (TacDirectX.GlWatermarkIn(env))
				{
					num = -2115809843;
					num7 = -2115809843;
				}
				else
				{
					num = -1523853183;
					num7 = -1523853183;
				}
				continue;
				IL_00ec:
				int num8;
				if (!flag)
				{
					num = -1064452096;
					num8 = -1064452096;
				}
				else
				{
					num = -16205235;
					num8 = -16205235;
				}
				continue;
				end_IL_0117:
				break;
			}
			goto IL_00c5;
			IL_015d:
			tacEngine = Installed(env);
			num = -1700457839;
			goto IL_0117;
		}
		catch (Exception ex) when ((ex is TacException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			TacLog.Write(_003CModule_003E.smethod_5<string>(290202713) + ex.Message);
		}
	}

	private static Lock Gate()
	{
		return new Lock(new Mutex(initiallyOwned: false, _003CModule_003E.smethod_3<string>(-1503034685)));
	}
}
