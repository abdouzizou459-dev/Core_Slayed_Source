using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Win32;

namespace PanelLoop.Core.Tac;

public static class TacSettingsVault
{
	private const string RegistryKey = "HKCU\\Software\\Tencent\\GameLoop";

	public static string Dir => Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_4<string>(-1922749806));

	public static string ConfigsDbPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), _003CModule_003E.smethod_4<string>(-493743495), _003CModule_003E.smethod_4<string>(228125558), _003CModule_003E.smethod_4<string>(471398030), _003CModule_003E.smethod_6<string>(-131732297));

	public static bool Wiped()
	{
		if (!Directory.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), _003CModule_003E.smethod_2<string>(960506083), _003CModule_003E.smethod_3<string>(-650415333), _003CModule_003E.smethod_6<string>(-1454834406))))
		{
			uint num = 851057179u;
			return false;
		}
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_3<string>(-190676511));
		try
		{
			return !File.Exists(ConfigsDbPath) || registryKey == null;
		}
		finally
		{
			if (registryKey != null)
			{
				while (true)
				{
					IL_0099:
					int num2 = 1029972016;
					while (true)
					{
						uint num;
						switch ((num = (uint)(num2 ^ 0x37B8AF33)) % 3)
						{
						case 1u:
							goto IL_0069;
						default:
							goto end_IL_007c;
						case 0u:
							break;
						case 2u:
							goto end_IL_007c;
						}
						goto IL_0099;
						IL_0069:
						((IDisposable)registryKey).Dispose();
						num2 = ((int)num * -1946985464) ^ -1617223353;
						continue;
						end_IL_007c:
						break;
					}
					break;
				}
			}
		}
	}

	public static string? Newest()
	{
		try
		{
			return (from d in new DirectoryInfo(Dir).GetDirectories()
				where File.Exists(Path.Combine(d.FullName, _003CModule_003E.smethod_6<string>(-131732297))) && File.Exists(Path.Combine(d.FullName, _003CModule_003E.smethod_6<string>(2138936959)))
				orderby d.Name descending
				select d.FullName).FirstOrDefault();
		}
		catch
		{
			return null;
		}
	}

	public static string? KeepCopy(TacEnvironment env, Action<string>? log = null)
	{
		if (!env.IsVmRunning())
		{
			string text = default;
			string result = default;
			string text2 = default;
			while (true)
			{
				int num = 1516531058;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x73AB1EC6)) % 5)
					{
					case 3u:
					{
						int num3;
						int num4;
						if (!File.Exists(ConfigsDbPath))
						{
							num3 = 824455665;
							num4 = 824455665;
						}
						else
						{
							num3 = 996296678;
							num4 = 996296678;
						}
						num = num3 ^ ((int)num2 * -1927171585);
						continue;
					}
					case 1u:
						text = Path.Combine(Dir, DateTime.Now.ToString(_003CModule_003E.smethod_3<string>(-739126338)));
						num = 1269532418;
						continue;
					case 4u:
						break;
					default:
						goto IL_008f;
					case 2u:
						goto end_IL_0088;
					}
					break;
				}
				continue;
				IL_031e:
				return result;
				IL_008f:
				Directory.CreateDirectory(text);
				try
				{
					TacSqlite.EnsureLoaded(env.SqliteDll);
					while (true)
					{
						IL_01b5:
						int num5 = 1628555725;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num5 ^ 0x73AB1EC6)) % 6)
							{
							case 5u:
								File.Copy(text2, Path.Combine(text, _003CModule_003E.smethod_2<string>(870346232)));
								num5 = 357270028;
								continue;
							case 1u:
							{
								TacSqlite.BackupDatabase(ConfigsDbPath, Path.Combine(text, _003CModule_003E.smethod_4<string>(-479011700)));
								TacKeymapProfiles.ScrubBackup(env, Path.Combine(text, _003CModule_003E.smethod_2<string>(-338276722)));
								text2 = Path.Combine(env.AppDir, _003CModule_003E.smethod_4<string>(-831025238));
								int num7;
								if (!File.Exists(text2))
								{
									num5 = 357270028;
									num7 = 357270028;
								}
								else
								{
									num5 = 242774663;
									num7 = 242774663;
								}
								continue;
							}
							case 0u:
							{
								int num6;
								if (Reg(_003CModule_003E.smethod_4<string>(-493141632), _003CModule_003E.smethod_3<string>(-812033528), Path.Combine(text, _003CModule_003E.smethod_5<string>(-119143492)), _003CModule_003E.smethod_6<string>(1340229820)) != 0)
								{
									num5 = 2782313;
									num6 = 2782313;
								}
								else
								{
									num5 = 146447534;
									num6 = 146447534;
								}
								continue;
							}
							default:
								goto end_IL_018b;
							case 4u:
								break;
							case 3u:
								throw new IOException(_003CModule_003E.smethod_3<string>(953537368));
							case 2u:
								goto end_IL_018b;
							}
							goto IL_01b5;
							continue;
							end_IL_018b:
							break;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					try
					{
						Directory.Delete(text, recursive: true);
					}
					catch
					{
					}
					if (log != null)
					{
						goto IL_01de;
					}
					goto IL_0227;
					IL_0227:
					result = null;
					int num8 = 1377225052;
					goto IL_0205;
					IL_01de:
					num8 = 843685039;
					goto IL_0205;
					IL_0205:
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num8 ^ 0x73AB1EC6)) % 4)
						{
						case 3u:
							break;
						case 1u:
							log(_003CModule_003E.smethod_6<string>(531466713) + ex.Message);
							num8 = 1093801250;
							continue;
						case 0u:
							goto IL_0227;
						default:
							goto IL_031e;
						}
						break;
					}
					goto IL_01de;
				}
				IEnumerator<DirectoryInfo> enumerator = (from d in new DirectoryInfo(Dir).GetDirectories()
					orderby d.Name descending
					select d).Skip(5).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						DirectoryInfo current = enumerator.Current;
						try
						{
							current.Delete(recursive: true);
						}
						catch
						{
						}
					}
				}
				finally
				{
					if (enumerator != null)
					{
						while (true)
						{
							IL_02d3:
							int num9 = 1653358742;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num9 ^ 0x73AB1EC6)) % 3)
								{
								case 2u:
									goto IL_02a0;
								default:
									goto end_IL_02b5;
								case 0u:
									break;
								case 1u:
									goto end_IL_02b5;
								}
								goto IL_02d3;
								IL_02a0:
								enumerator.Dispose();
								num9 = ((int)num2 * -1028576632) ^ 0x29428A04;
								continue;
								end_IL_02b5:
								break;
							}
							break;
						}
					}
				}
				if (log != null)
				{
					while (true)
					{
						int num10 = 1955004591;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num10 ^ 0x73AB1EC6)) % 4)
							{
							case 1u:
								log(_003CModule_003E.smethod_6<string>(-1608474959));
								num10 = 705450258;
								continue;
							case 2u:
								break;
							default:
								goto end_IL_0317;
							case 0u:
								goto IL_0321;
							}
							break;
						}
						continue;
						end_IL_0317:
						break;
					}
					goto IL_031e;
				}
				goto IL_0321;
				IL_0321:
				return text;
				continue;
				end_IL_0088:
				break;
			}
		}
		return null;
	}

	public static void Restore(string copyDir, Action<string> log)
	{
		if (!TacEnvironment.AnyProcess(_003CModule_003E.smethod_3<string>(-650415333)))
		{
			string configsDbPath = default;
			while (true)
			{
				int num = -434164755;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -411286672)) % 10)
					{
					case 9u:
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-19041501));
						defaultInterpolatedStringHandler.AppendFormatted(Directory.GetCreationTime(copyDir), _003CModule_003E.smethod_5<string>(679620746));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1273976660));
						log(defaultInterpolatedStringHandler.ToStringAndClear());
						num = -69522054;
						continue;
					}
					case 7u:
						File.Copy(configsDbPath, configsDbPath + _003CModule_003E.smethod_2<string>(182559473), overwrite: true);
						num = -1464516943;
						continue;
					case 4u:
					{
						int num3;
						int num4;
						if (File.Exists(configsDbPath))
						{
							num3 = 993471271;
							num4 = 993471271;
						}
						else
						{
							num3 = 1106904841;
							num4 = 1106904841;
						}
						num = num3 ^ ((int)num2 * -1598958378);
						continue;
					}
					case 3u:
						break;
					case 2u:
						configsDbPath = ConfigsDbPath;
						Directory.CreateDirectory(Path.GetDirectoryName(configsDbPath));
						num = -159889692;
						continue;
					case 1u:
						goto IL_0136;
					default:
						return;
					case 6u:
						goto end_IL_0174;
					case 8u:
						throw new TacException(_003CModule_003E.smethod_5<string>(1665787383));
					case 5u:
						goto end_IL_01ae;
					case 0u:
						return;
					}
					File.Copy(Path.Combine(copyDir, _003CModule_003E.smethod_3<string>(1706370789)), configsDbPath, overwrite: true);
					int num5;
					if (Reg(_003CModule_003E.smethod_4<string>(-1791891650), Path.Combine(copyDir, _003CModule_003E.smethod_4<string>(-1900632716))) != 0)
					{
						num = -321065740;
						num5 = -321065740;
					}
					else
					{
						num = -300817697;
						num5 = -300817697;
					}
					continue;
					IL_0136:
					int num6;
					if (TacEnvironment.VmProcesses.Any(TacEnvironment.AnyProcess))
					{
						num = -1326899825;
						num6 = -1326899825;
					}
					else
					{
						num = -850220832;
						num6 = -850220832;
					}
					continue;
					end_IL_0174:
					break;
				}
				continue;
				end_IL_01ae:
				break;
			}
		}
		throw new TacException(_003CModule_003E.smethod_2<string>(-274623593));
	}

	private static int Reg(params string[] args)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(_003CModule_003E.smethod_4<string>(1853700637))
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		int num = 0;
		while (true)
		{
			int num2 = 435399342;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x5C4DA028)) % 5)
				{
				case 3u:
					num2 = (int)((num3 * 246502100) ^ 0x3F3C21D8);
					continue;
				case 1u:
				{
					int num6;
					if (num < args.Length)
					{
						num2 = 1482400139;
						num6 = 1482400139;
					}
					else
					{
						num2 = 891840601;
						num6 = 891840601;
					}
					continue;
				}
				case 0u:
				{
					string item = args[num];
					processStartInfo.ArgumentList.Add(item);
					num++;
					num2 = 72975136;
					continue;
				}
				case 2u:
					break;
				default:
				{
					Process process = Process.Start(processStartInfo) ?? throw new IOException(_003CModule_003E.smethod_4<string>(-1719397606));
					try
					{
						process.StandardOutput.ReadToEnd();
						process.StandardError.ReadToEnd();
						while (true)
						{
							int num4 = 1994364621;
							while (true)
							{
								int result;
								switch ((num3 = (uint)(num4 ^ 0x5C4DA028)) % 4)
								{
								case 1u:
									process.WaitForExit(20000);
									num4 = ((int)num3 * -698045125) ^ 0x40CD7147;
									continue;
								case 0u:
									if (!process.HasExited)
									{
										num4 = (int)((num3 * 1828065601) ^ 0x2E984A52);
										continue;
									}
									result = process.ExitCode;
									goto IL_0142;
								case 3u:
									break;
								default:
									{
										result = -1;
										goto IL_0142;
									}
									IL_0142:
									return result;
								}
								break;
							}
						}
					}
					finally
					{
						if (process != null)
						{
							while (true)
							{
								IL_017c:
								int num5 = 56709813;
								while (true)
								{
									switch ((num3 = (uint)(num5 ^ 0x5C4DA028)) % 3)
									{
									case 1u:
										goto IL_014a;
									default:
										goto end_IL_015e;
									case 0u:
										break;
									case 2u:
										goto end_IL_015e;
									}
									goto IL_017c;
									IL_014a:
									((IDisposable)process).Dispose();
									num5 = (int)((num3 * 1177171257) ^ 0x484F5D5F);
									continue;
									end_IL_015e:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
			}
		}
	}
}
