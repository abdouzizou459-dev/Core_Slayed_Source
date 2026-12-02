using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

namespace PanelLoop.Core.Tac;

public static class TacGpuRouting
{
	private sealed record SavedValue(bool Existed, string? Kind, string? Value)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (true)
			{
				int num = -1004193417;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1702857002)) % 6)
					{
					case 5u:
					{
						stringBuilder.Append(_003CModule_003E.smethod_4<string>(416730445));
						int num3;
						if (!PrintMembers(stringBuilder))
						{
							num = -1430702026;
							num3 = -1430702026;
						}
						else
						{
							num = -185437073;
							num3 = -185437073;
						}
						continue;
					}
					case 3u:
						stringBuilder.Append(' ');
						num = ((int)num2 * -1958957117) ^ -1918258723;
						continue;
					case 2u:
						stringBuilder.Append('}');
						num = -1218655944;
						continue;
					case 1u:
						stringBuilder.Append(_003CModule_003E.smethod_5<string>(1857780816));
						num = -1932124623;
						continue;
					case 0u:
						break;
					default:
						return stringBuilder.ToString();
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			while (true)
			{
				int num = -302613014;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1945450318)) % 7)
					{
					case 6u:
						builder.Append(_003CModule_003E.smethod_6<string>(278582879));
						num = -1935522093;
						continue;
					case 5u:
						builder.Append(_003CModule_003E.smethod_6<string>(1358609683));
						num = -657430114;
						continue;
					case 4u:
						builder.Append((object?)Kind);
						num = (int)((num2 * 76525298) ^ 0x5D4461B6);
						continue;
					case 3u:
						builder.Append(_003CModule_003E.smethod_4<string>(1051365900));
						num = -155007751;
						continue;
					case 0u:
						builder.Append(Existed.ToString());
						num = ((int)num2 * -796650485) ^ -1860822649;
						continue;
					case 2u:
						break;
					default:
						builder.Append((object?)Value);
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(SavedValue? other)
		{
			if ((object)this != other)
			{
				while (true)
				{
					int num = 103446400;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x781369F5)) % 8)
						{
						case 5u:
						{
							int num7;
							int num8;
							if ((object)other != null)
							{
								num7 = -1050202202;
								num8 = -1050202202;
							}
							else
							{
								num7 = -1440633039;
								num8 = -1440633039;
							}
							num = num7 ^ (int)(num2 * 94009051);
							continue;
						}
						case 4u:
						{
							int num5;
							int num6;
							if (EqualityContract == other.EqualityContract)
							{
								num5 = 1496056341;
								num6 = 1496056341;
							}
							else
							{
								num5 = 1017845726;
								num6 = 1017845726;
							}
							num = num5 ^ ((int)num2 * -1200490402);
							continue;
						}
						case 1u:
						{
							int num9;
							int num10;
							if (EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField))
							{
								num9 = -539587759;
								num10 = -539587759;
							}
							else
							{
								num9 = -988106256;
								num10 = -988106256;
							}
							num = num9 ^ ((int)num2 * -899413594);
							continue;
						}
						case 0u:
						{
							int num3;
							int num4;
							if (!EqualityComparer<bool>.Default.Equals(Existed__BackingField, other.Existed__BackingField))
							{
								num3 = -2027536178;
								num4 = -2027536178;
							}
							else
							{
								num3 = -849799148;
								num4 = -849799148;
							}
							num = num3 ^ ((int)num2 * -1376664545);
							continue;
						}
						case 6u:
							break;
						case 2u:
							return EqualityComparer<string>.Default.Equals(Value__BackingField, other.Value__BackingField);
						case 3u:
							return false;
						default:
							goto end_IL_0108;
						}
						break;
					}
					continue;
					end_IL_0108:
					break;
				}
			}
			return true;
		}

		[CompilerGenerated]
		private SavedValue(SavedValue original)
		{
			while (true)
			{
				int num = -525714285;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -15101258)) % 4)
					{
					case 2u:
						Value__BackingField = original.Value__BackingField;
						num = (int)((num2 * 768321849) ^ 0x68CBEFA4);
						continue;
					case 1u:
						Existed__BackingField = original.Existed__BackingField;
						Kind__BackingField = original.Kind__BackingField;
						num = ((int)num2 * -28085599) ^ -1852179227;
						continue;
					default:
						return;
					case 3u:
						break;
					case 0u:
						return;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public void Deconstruct(out bool Existed, out string? Kind, out string? Value)
		{
			Existed = this.Existed;
			while (true)
			{
				int num = 1767557555;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7DA9468A)) % 4)
					{
					case 1u:
						Kind = this.Kind;
						num = ((int)num2 * -2073123276) ^ 0x25B78AF6;
						continue;
					case 0u:
						Value = this.Value;
						num = (int)(num2 * 1666981624) ^ -121020807;
						continue;
					default:
						return;
					case 2u:
						break;
					case 3u:
						return;
					}
					break;
				}
			}
		}
	}

	private const string PreferenceKey = "Software\\Microsoft\\DirectX\\UserGpuPreferences";

	private const string HighPerformance = "GpuPreference=2;";

	private static readonly object Gate = new object();

	internal static readonly string[] RenderExecutableNames = new string[3]
	{
		_003CModule_003E.smethod_5<string>(-1715220373),
		_003CModule_003E.smethod_2<string>(-1141805149),
		_003CModule_003E.smethod_3<string>(-947333027)
	};

	private static string BackupFile => Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_5<string>(-2094980051), _003CModule_003E.smethod_3<string>(1253372363));

	private static IReadOnlyList<string> RenderPaths(TacEnvironment env)
	{
		return new string[3]
		{
			Path.Combine(env.AppDir, _003CModule_003E.smethod_4<string>(271132735)),
			Path.Combine(env.AppDir, _003CModule_003E.smethod_5<string>(2020431549)),
			Path.Combine(env.AppDir, _003CModule_003E.smethod_6<string>(-114094751), _003CModule_003E.smethod_5<string>(-1249124228))
		}.Where(File.Exists).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static IReadOnlyList<string> AllGpuPaths(TacEnvironment env)
	{
		DirectoryInfo? parent = Directory.GetParent(env.Root);
		object obj;
		if (parent == null)
		{
			obj = null;
		}
		else
		{
			obj = parent.FullName;
			if (obj != null)
			{
				goto IL_0021;
			}
		}
		obj = env.Root;
		goto IL_0021;
		IL_0021:
		string text = (string)obj;
		return RenderPaths(env).Concat(new string[6]
		{
			Path.Combine(env.AppDir, _003CModule_003E.smethod_5<string>(-316931938)),
			Path.Combine(env.AppDir, _003CModule_003E.smethod_6<string>(2127396357)),
			Path.Combine(env.AppDir, _003CModule_003E.smethod_2<string>(-1537463023)),
			env.Launcher,
			Path.Combine(env.AppDir, _003CModule_003E.smethod_3<string>(-1099162072)),
			Path.Combine(text, _003CModule_003E.smethod_2<string>(516090639), _003CModule_003E.smethod_6<string>(-1092572119), _003CModule_003E.smethod_4<string>(228125558), _003CModule_003E.smethod_6<string>(-821308422))
		}).Where(File.Exists).Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	internal static bool IsHighPerformance(string? value)
	{
		if (value != null)
		{
			return Regex.IsMatch(value, _003CModule_003E.smethod_6<string>(-17573299));
		}
		return false;
	}

	internal static string SafePreference(string? current)
	{
		IEnumerable<string> source = from part in (current ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			where !part.StartsWith(_003CModule_003E.smethod_3<string>(2101657185), StringComparison.OrdinalIgnoreCase) && !part.StartsWith(_003CModule_003E.smethod_6<string>(-1595123080), StringComparison.OrdinalIgnoreCase)
			select part;
		return string.Join(';', source.Append(_003CModule_003E.smethod_5<string>(1647554633).TrimEnd(';'))) + _003CModule_003E.smethod_6<string>(1564757027);
	}

	private static string? Read(string path)
	{
		string result = default;
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_3<string>(-1250991117));
			try
			{
				object? obj;
				if (registryKey != null)
				{
					obj = registryKey.GetValue(path);
					goto IL_0022;
				}
				goto IL_004a;
				IL_004a:
				int num = 18286390;
				goto IL_002d;
				IL_0022:
				result = obj as string;
				num = 95082954;
				goto IL_002d;
				IL_002d:
				uint num2;
				switch ((num2 = (uint)(num ^ 0x515D6B26)) % 3)
				{
				case 2u:
					break;
				default:
					goto end_IL_0015;
				case 0u:
					goto IL_004a;
				case 1u:
					goto end_IL_0015;
				}
				obj = null;
				goto IL_0022;
				end_IL_0015:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_0088:
						int num3 = 773976458;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x515D6B26)) % 3)
							{
							case 1u:
								goto IL_0058;
							default:
								goto end_IL_006b;
							case 0u:
								break;
							case 2u:
								goto end_IL_006b;
							}
							goto IL_0088;
							IL_0058:
							((IDisposable)registryKey).Dispose();
							num3 = (int)((num2 * 2097623234) ^ 0x2FB9E862);
							continue;
							end_IL_006b:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			while (true)
			{
				IL_00bf:
				int num4 = 899261557;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ 0x515D6B26)) % 3)
					{
					case 1u:
						goto IL_0093;
					default:
						goto end_IL_00a2;
					case 2u:
						break;
					case 0u:
						goto end_IL_00a2;
					}
					goto IL_00bf;
					IL_0093:
					result = null;
					num4 = (int)((num2 * 1944709341) ^ 0x61BCC0C7);
					continue;
					end_IL_00a2:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static TacGpuRouteState Status(TacEnvironment env)
	{
		IReadOnlyList<string> readOnlyList = RenderPaths(env);
		return new TacGpuRouteState(Enumerable.Count(readOnlyList, (string path) => IsHighPerformance(Read(path))), readOnlyList.Count);
	}

	public static TacGpuRouteState EnsureHighPerformance(TacEnvironment env, Action<string>? log = null)
	{
		object gate = Gate;
		bool lockTaken = false;
		TacGpuRouteState result = default;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			Dictionary<string, SavedValue> dictionary = LoadBackup();
			int num = 0;
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_003CModule_003E.smethod_3<string>(-1250991117), writable: true) ?? throw new TacException(_003CModule_003E.smethod_6<string>(-1926475146));
			try
			{
				IEnumerator<string> enumerator = AllGpuPaths(env).GetEnumerator();
				try
				{
					string current = default;
					string text = default;
					string text2 = default;
					while (true)
					{
						IL_0051:
						if (enumerator.MoveNext())
						{
							while (true)
							{
								current = enumerator.Current;
								int num2 = 1786336640;
								while (true)
								{
									uint num3;
									switch ((num3 = (uint)(num2 ^ 0x41E93F2C)) % 5)
									{
									case 3u:
										num2 = 180523327;
										continue;
									case 2u:
										break;
									case 0u:
										goto IL_0086;
									case 1u:
										goto end_IL_00b9;
									default:
										goto end_IL_00df;
									}
									if (!dictionary.ContainsKey(current))
									{
										num2 = ((int)num3 * -1275380563) ^ -1382266867;
										continue;
									}
									goto IL_0111;
									IL_0086:
									text = registryKey.GetValue(current) as string;
									text2 = SafePreference(text);
									if (string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
									{
										goto IL_0051;
									}
									num2 = ((int)num3 * -1099991261) ^ -2020453504;
									continue;
									end_IL_00b9:
									break;
								}
								continue;
								end_IL_00df:
								break;
							}
							string kind = null;
							try
							{
								kind = registryKey.GetValueKind(current).ToString();
							}
							catch
							{
							}
							dictionary[current] = new SavedValue(text != null, kind, text);
							goto IL_015c;
						}
						int num4 = 1529093548;
						goto IL_0136;
						IL_015c:
						num4 = 982459481;
						goto IL_0136;
						IL_0111:
						registryKey.SetValue(current, text2, RegistryValueKind.String);
						num4 = 228437117;
						goto IL_0136;
						IL_0136:
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num4 ^ 0x41E93F2C)) % 5)
							{
							case 1u:
								break;
							case 4u:
								goto IL_0111;
							case 0u:
								num++;
								num4 = (int)((num3 * 935026305) ^ 0x83414CD);
								continue;
							default:
								goto end_IL_0051;
							case 2u:
								goto IL_015c;
							case 3u:
								goto end_IL_0051;
							}
							break;
						}
						continue;
						end_IL_0051:
						break;
					}
				}
				finally
				{
					if (enumerator != null)
					{
						while (true)
						{
							IL_01bd:
							int num5 = 2127701274;
							while (true)
							{
								uint num3;
								switch ((num3 = (uint)(num5 ^ 0x41E93F2C)) % 3)
								{
								case 1u:
									goto IL_018a;
								default:
									goto end_IL_019f;
								case 0u:
									break;
								case 2u:
									goto end_IL_019f;
								}
								goto IL_01bd;
								IL_018a:
								enumerator.Dispose();
								num5 = (int)(num3 * 1742644318) ^ -1185489833;
								continue;
								end_IL_019f:
								break;
							}
							break;
						}
					}
				}
				SaveBackup(dictionary);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
				TacGpuRouteState tacGpuRouteState = default;
				while (true)
				{
					IL_0368:
					int num6 = 183019635;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num6 ^ 0x41E93F2C)) % 12)
						{
						case 11u:
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1891903597));
							num6 = 981856573;
							continue;
						case 10u:
						{
							int num9;
							int num10;
							if (log != null)
							{
								num9 = -1943549319;
								num10 = -1943549319;
							}
							else
							{
								num9 = -268795385;
								num10 = -268795385;
							}
							num6 = num9 ^ (int)(num3 * 1931456651);
							continue;
						}
						case 9u:
							result = tacGpuRouteState;
							num6 = 862768864;
							continue;
						case 7u:
						{
							tacGpuRouteState = Status(env);
							int num7;
							int num8;
							if (num <= 0)
							{
								num7 = -241756536;
								num8 = -241756536;
							}
							else
							{
								num7 = -700568077;
								num8 = -700568077;
							}
							num6 = num7 ^ (int)(num3 * 1097516059);
							continue;
						}
						case 6u:
							defaultInterpolatedStringHandler.AppendFormatted(num);
							num6 = (int)(num3 * 812358023) ^ -672349484;
							continue;
						case 5u:
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(73, 3);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(499814175));
							num6 = 1590011718;
							continue;
						case 4u:
							defaultInterpolatedStringHandler.AppendFormatted(tacGpuRouteState.Routed);
							num6 = (int)((num3 * 274102706) ^ 0x593475EB);
							continue;
						case 3u:
							log(_003CModule_003E.smethod_3<string>(-1033423870) + tacGpuRouteState.Summary + _003CModule_003E.smethod_4<string>(-1005500193));
							num6 = 441664345;
							continue;
						case 2u:
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1278405283));
							num6 = 163698808;
							continue;
						case 1u:
							defaultInterpolatedStringHandler.AppendFormatted(tacGpuRouteState.Targets);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-475924795));
							TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
							num6 = 485664141;
							continue;
						default:
							goto end_IL_0325;
						case 0u:
							break;
						case 8u:
							goto end_IL_0325;
						}
						goto IL_0368;
						continue;
						end_IL_0325:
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
						IL_03ad:
						int num11 = 145280816;
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num11 ^ 0x41E93F2C)) % 3)
							{
							case 1u:
								goto IL_037a;
							default:
								goto end_IL_038f;
							case 0u:
								break;
							case 2u:
								goto end_IL_038f;
							}
							goto IL_03ad;
							IL_037a:
							((IDisposable)registryKey).Dispose();
							num11 = ((int)num3 * -468538967) ^ -2147468500;
							continue;
							end_IL_038f:
							break;
						}
						break;
					}
				}
			}
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_03ec:
					int num12 = 485174772;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num12 ^ 0x41E93F2C)) % 3)
						{
						case 2u:
							goto IL_03ba;
						default:
							goto end_IL_03ce;
						case 0u:
							break;
						case 1u:
							goto end_IL_03ce;
						}
						goto IL_03ec;
						IL_03ba:
						Monitor.Exit(gate);
						num12 = ((int)num3 * -873223369) ^ -384154887;
						continue;
						end_IL_03ce:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	public static int Restore(Action<string>? log = null)
	{
		object gate = Gate;
		bool lockTaken = false;
		int result = default;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			Dictionary<string, SavedValue> dictionary = LoadBackup();
			if (dictionary.Count == 0)
			{
				while (true)
				{
					int num = -1147611142;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1588661667)) % 4)
						{
						case 3u:
							result = 0;
							num = (int)(num2 * 1769320593) ^ -1329574106;
							continue;
						case 2u:
							break;
						default:
							goto end_IL_0053;
						case 0u:
							goto end_IL_0008;
						}
						break;
					}
					continue;
					end_IL_0053:
					break;
				}
			}
			int num3 = 0;
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_003CModule_003E.smethod_2<string>(1511133396), writable: true) ?? throw new TacException(_003CModule_003E.smethod_2<string>(-834179189));
			try
			{
				using (Dictionary<string, SavedValue>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					string text = default;
					while (enumerator.MoveNext())
					{
						SavedValue value;
						while (true)
						{
							enumerator.Current.Deconstruct(out var key, out value);
							int num4 = -1478461097;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num4 ^ -1588661667)) % 4)
								{
								case 3u:
									num4 = -784079024;
									continue;
								case 2u:
									text = key;
									num4 = ((int)num2 * -21170156) ^ 0x33E676B5;
									continue;
								case 1u:
									break;
								default:
									goto end_IL_00d0;
								}
								break;
							}
							continue;
							end_IL_00d0:
							break;
						}
						SavedValue savedValue = value;
						try
						{
							if (savedValue.Existed)
							{
								goto IL_0108;
							}
							goto IL_018f;
							IL_0108:
							registryKey.SetValue(text, savedValue.Value ?? "", (!Enum.TryParse<RegistryValueKind>(savedValue.Kind, out var result2)) ? RegistryValueKind.String : result2);
							int num5 = -625142789;
							goto IL_0165;
							IL_0165:
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num5 ^ -1588661667)) % 6)
								{
								case 4u:
									num3++;
									num5 = -1649986309;
									continue;
								case 3u:
									break;
								case 2u:
									num5 = (int)(num2 * 525699823) ^ -745922763;
									continue;
								case 1u:
									registryKey.DeleteValue(text, throwOnMissingValue: false);
									num5 = ((int)num2 * -1297937139) ^ 0x24AFEA52;
									continue;
								default:
									goto end_IL_00ef;
								case 5u:
									goto IL_018f;
								case 0u:
									goto end_IL_00ef;
								}
								break;
							}
							goto IL_0108;
							IL_018f:
							num5 = -900871924;
							goto IL_0165;
							end_IL_00ef:;
						}
						catch (Exception ex)
						{
							while (true)
							{
								IL_0218:
								int num6 = -1369191780;
								while (true)
								{
									uint num2;
									switch ((num2 = (uint)(num6 ^ -1588661667)) % 4)
									{
									case 3u:
										log(_003CModule_003E.smethod_2<string>(-1810070513) + Path.GetFileName(text) + _003CModule_003E.smethod_4<string>(-1202099997) + ex.Message);
										num6 = -2012337075;
										continue;
									case 1u:
									{
										int num7;
										int num8;
										if (log != null)
										{
											num7 = 1928814731;
											num8 = 1928814731;
										}
										else
										{
											num7 = 1576894928;
											num8 = 1576894928;
										}
										num6 = num7 ^ ((int)num2 * -1244762147);
										continue;
									}
									default:
										goto end_IL_01f6;
									case 2u:
										break;
									case 0u:
										goto end_IL_01f6;
									}
									goto IL_0218;
									continue;
									end_IL_01f6:
									break;
								}
								break;
							}
						}
					}
				}
				if (num3 == dictionary.Count)
				{
					goto IL_0258;
				}
				goto IL_02f4;
				IL_02f4:
				int num9;
				int num10;
				if (log != null)
				{
					num9 = -1822192412;
					num10 = -1822192412;
				}
				else
				{
					num9 = -1552317493;
					num10 = -1552317493;
				}
				goto IL_02bf;
				IL_0258:
				num9 = -1147840562;
				goto IL_02bf;
				IL_02bf:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num9 ^ -1588661667)) % 5)
					{
					case 4u:
						break;
					case 2u:
						File.Delete(BackupFile);
						num9 = ((int)num2 * -1200348054) ^ 0x4227063B;
						continue;
					case 1u:
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-439677773));
						defaultInterpolatedStringHandler.AppendFormatted(num3);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1954470063));
						log(defaultInterpolatedStringHandler.ToStringAndClear());
						num9 = -1552317493;
						continue;
					}
					case 3u:
						goto IL_02f4;
					default:
						result = num3;
						goto end_IL_0087;
					}
					break;
				}
				goto IL_0258;
				end_IL_0087:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_033d:
						int num11 = -1693759497;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num11 ^ -1588661667)) % 3)
							{
							case 1u:
								goto IL_030a;
							default:
								goto end_IL_031f;
							case 0u:
								break;
							case 2u:
								goto end_IL_031f;
							}
							goto IL_033d;
							IL_030a:
							((IDisposable)registryKey).Dispose();
							num11 = (int)(num2 * 374916732) ^ -1374000246;
							continue;
							end_IL_031f:
							break;
						}
						break;
					}
				}
			}
			end_IL_0008:;
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_037e:
					int num12 = -2113457347;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num12 ^ -1588661667)) % 3)
						{
						case 1u:
							goto IL_034c;
						default:
							goto end_IL_0360;
						case 0u:
							break;
						case 2u:
							goto end_IL_0360;
						}
						goto IL_037e;
						IL_034c:
						Monitor.Exit(gate);
						num12 = ((int)num2 * -1346458865) ^ -59878859;
						continue;
						end_IL_0360:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	public static TacGpuHostState Inspect(TacEnvironment env, bool includeLiveUsage = false)
	{
		string text = Tail(env.EmulatorLog, 2097152);
		string text2 = LogField(text, _003CModule_003E.smethod_2<string>(2089238909), _003CModule_003E.smethod_6<string>(2066318232));
		string secondaryAdapter = LogField(text, _003CModule_003E.smethod_4<string>(-403430751), _003CModule_003E.smethod_4<string>(-964954781));
		MatchCollection matchCollection = Regex.Matches(text, _003CModule_003E.smethod_3<string>(-158474603), RegexOptions.IgnoreCase);
		string text3;
		if (matchCollection.Count == 0)
		{
			text3 = "";
			goto IL_0102;
		}
		goto IL_01d3;
		IL_01d3:
		int num = -1386367576;
		goto IL_0190;
		IL_0102:
		string text4 = text3;
		num = -521348506;
		goto IL_0190;
		IL_0190:
		double? liveUtilization = default;
		(double?, string) tuple = default;
		string liveEngines = default;
		bool softwareFallback = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -828360381)) % 12)
			{
			case 10u:
				break;
			case 9u:
				liveUtilization = tuple.Item1;
				num = ((int)num2 * -1079041277) ^ -172043187;
				continue;
			case 8u:
				goto IL_00c7;
			case 7u:
				goto end_IL_0190;
			case 6u:
				liveUtilization = null;
				liveEngines = _003CModule_003E.smethod_2<string>(-864941785);
				num = -821333651;
				continue;
			case 5u:
				goto IL_0128;
			case 4u:
				tuple = LiveGpuUse();
				num = -479775578;
				continue;
			case 3u:
				goto IL_0153;
			case 2u:
				num = ((int)num2 * -1231137355) ^ -588142554;
				continue;
			case 1u:
				liveEngines = tuple.Item2;
				num = (int)((num2 * 1608400323) ^ 0x75BBB003);
				continue;
			case 0u:
				goto IL_01d3;
			default:
				return new TacGpuHostState(Status(env), Adapters(), text2, secondaryAdapter, text4, softwareFallback, liveUtilization, liveEngines);
			}
			if (!text2.Contains(_003CModule_003E.smethod_6<string>(-1660239433), StringComparison.OrdinalIgnoreCase))
			{
				num = -684837901;
				continue;
			}
			goto IL_0089;
			IL_0153:
			int num3 = (text4.Contains(_003CModule_003E.smethod_4<string>(-1546134136), StringComparison.OrdinalIgnoreCase) ? 1 : 0);
			goto IL_008a;
			IL_0128:
			if (!text2.Contains(_003CModule_003E.smethod_6<string>(1559729043), StringComparison.OrdinalIgnoreCase))
			{
				num = -1261338931;
				continue;
			}
			goto IL_0089;
			IL_0089:
			num3 = 1;
			goto IL_008a;
			IL_00c7:
			if (!text4.Contains(_003CModule_003E.smethod_4<string>(-2039462512), StringComparison.OrdinalIgnoreCase))
			{
				num = -220229256;
				continue;
			}
			goto IL_0089;
			IL_008a:
			softwareFallback = (byte)num3 != 0;
			int num4;
			if (includeLiveUsage)
			{
				num = -1557996737;
				num4 = -1557996737;
			}
			else
			{
				num = -954958867;
				num4 = -954958867;
			}
			continue;
			end_IL_0190:
			break;
		}
		text3 = matchCollection[matchCollection.Count - 1].Groups[1].Value;
		goto IL_0102;
	}

	private static IReadOnlyList<TacGpuAdapter> Adapters()
	{
		List<TacGpuAdapter> list = new List<TacGpuAdapter>();
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(_003CModule_003E.smethod_2<string>(-1717782725));
			try
			{
				ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				try
				{
					ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectCollection.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ManagementObject managementObject;
							while (true)
							{
								managementObject = (ManagementObject)enumerator.Current;
								int num = 1333742282;
								while (true)
								{
									uint num2;
									switch ((num2 = (uint)(num ^ 0x4077FE57)) % 3)
									{
									case 2u:
										num = 568735644;
										continue;
									case 1u:
										break;
									default:
										goto end_IL_004d;
									}
									break;
								}
								continue;
								end_IL_004d:
								break;
							}
							ManagementObject managementObject2 = managementObject;
							try
							{
								object obj = managementObject[_003CModule_003E.smethod_2<string>(583999642)];
								object obj2;
								if (obj == null)
								{
									obj2 = null;
								}
								else
								{
									obj2 = obj.ToString();
									if (obj2 != null)
									{
										goto IL_0091;
									}
								}
								obj2 = _003CModule_003E.smethod_3<string>(-1388779325);
								goto IL_0091;
								IL_00bc:
								object obj3 = managementObject[_003CModule_003E.smethod_4<string>(-1752557723)];
								object obj4;
								if (obj3 == null)
								{
									obj4 = null;
								}
								else
								{
									obj4 = obj3.ToString();
									if (obj4 != null)
									{
										goto IL_00e7;
									}
								}
								obj4 = _003CModule_003E.smethod_6<string>(926203059);
								goto IL_00e7;
								IL_00e7:
								object obj5;
								list.Add(new TacGpuAdapter((string)obj2, (string)obj5, (string)obj4));
								continue;
								IL_0091:
								object obj6 = managementObject[_003CModule_003E.smethod_2<string>(-695261768)];
								if (obj6 == null)
								{
									obj5 = null;
								}
								else
								{
									obj5 = obj6.ToString();
									if (obj5 != null)
									{
										goto IL_00bc;
									}
								}
								obj5 = _003CModule_003E.smethod_4<string>(-1926423056);
								goto IL_00bc;
							}
							finally
							{
								if (managementObject2 != null)
								{
									while (true)
									{
										IL_012c:
										int num3 = 1966460483;
										while (true)
										{
											uint num2;
											switch ((num2 = (uint)(num3 ^ 0x4077FE57)) % 3)
											{
											case 1u:
												goto IL_00f9;
											default:
												goto end_IL_010e;
											case 2u:
												break;
											case 0u:
												goto end_IL_010e;
											}
											goto IL_012c;
											IL_00f9:
											((IDisposable)managementObject2).Dispose();
											num3 = ((int)num2 * -1163686596) ^ 0x77342B06;
											continue;
											end_IL_010e:
											break;
										}
										break;
									}
								}
							}
						}
					}
					finally
					{
						if (enumerator != null)
						{
							while (true)
							{
								IL_0178:
								int num4 = 1561475771;
								while (true)
								{
									uint num2;
									switch ((num2 = (uint)(num4 ^ 0x4077FE57)) % 3)
									{
									case 1u:
										goto IL_0146;
									default:
										goto end_IL_015a;
									case 0u:
										break;
									case 2u:
										goto end_IL_015a;
									}
									goto IL_0178;
									IL_0146:
									((IDisposable)enumerator).Dispose();
									num4 = (int)(num2 * 1043292405) ^ -1854659150;
									continue;
									end_IL_015a:
									break;
								}
								break;
							}
						}
					}
				}
				finally
				{
					if (managementObjectCollection != null)
					{
						while (true)
						{
							IL_01b9:
							int num5 = 1423294947;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num5 ^ 0x4077FE57)) % 3)
								{
								case 2u:
									goto IL_0187;
								default:
									goto end_IL_019b;
								case 0u:
									break;
								case 1u:
									goto end_IL_019b;
								}
								goto IL_01b9;
								IL_0187:
								((IDisposable)managementObjectCollection).Dispose();
								num5 = (int)(num2 * 64070713) ^ -2021004302;
								continue;
								end_IL_019b:
								break;
							}
							break;
						}
					}
				}
			}
			finally
			{
				if (managementObjectSearcher != null)
				{
					while (true)
					{
						IL_01fa:
						int num6 = 1120859039;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num6 ^ 0x4077FE57)) % 3)
							{
							case 1u:
								goto IL_01c8;
							default:
								goto end_IL_01dc;
							case 0u:
								break;
							case 2u:
								goto end_IL_01dc;
							}
							goto IL_01fa;
							IL_01c8:
							((IDisposable)managementObjectSearcher).Dispose();
							num6 = ((int)num2 * -1223398718) ^ -1909458720;
							continue;
							end_IL_01dc:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static (double? Utilization, string Engines) LiveGpuUse()
	{
		HashSet<int> hashSet = new HashSet<int>();
		IEnumerator<string> enumerator = RenderExecutableNames.Select(Path.GetFileNameWithoutExtension).OfType<string>().GetEnumerator();
		try
		{
			Process process = default;
			int num4 = default;
			Process[] array2 = default;
			while (enumerator.MoveNext())
			{
				string current;
				while (true)
				{
					current = enumerator.Current;
					int num = 1641195775;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x76BC3161)) % 3)
						{
						case 2u:
							num = 53412598;
							continue;
						case 1u:
							break;
						default:
							goto end_IL_005f;
						}
						break;
					}
					continue;
					end_IL_005f:
					break;
				}
				Process[] array = Array.Empty<Process>();
				try
				{
					array = Process.GetProcessesByName(current);
					while (true)
					{
						IL_013d:
						int num3 = 1567411869;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x76BC3161)) % 8)
							{
							case 6u:
								hashSet.Add(process.Id);
								num4++;
								num3 = (int)(num2 * 1321201255) ^ -2007074854;
								continue;
							case 5u:
								process = array2[num4];
								num3 = 968830959;
								continue;
							case 4u:
								array2 = array;
								num3 = (int)((num2 * 1775487763) ^ 0x4EAF8866);
								continue;
							case 3u:
								num4 = 0;
								num3 = ((int)num2 * -2086003372) ^ -1847050385;
								continue;
							case 2u:
								num3 = ((int)num2 * -2138873632) ^ -1122876616;
								continue;
							case 1u:
							{
								int num5;
								if (num4 < array2.Length)
								{
									num3 = 876759412;
									num5 = 876759412;
								}
								else
								{
									num3 = 246765622;
									num5 = 246765622;
								}
								continue;
							}
							default:
								goto end_IL_010b;
							case 0u:
								break;
							case 7u:
								goto end_IL_010b;
							}
							goto IL_013d;
							continue;
							end_IL_010b:
							break;
						}
						break;
					}
				}
				catch
				{
				}
				finally
				{
					array2 = array;
					while (true)
					{
						IL_01ef:
						int num6 = 75480219;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num6 ^ 0x76BC3161)) % 7)
							{
							case 6u:
								num4++;
								num6 = (int)(num2 * 745181266) ^ -1779738900;
								continue;
							case 5u:
							{
								int num7;
								if (num4 >= array2.Length)
								{
									num6 = 1381613878;
									num7 = 1381613878;
								}
								else
								{
									num6 = 2032071719;
									num7 = 2032071719;
								}
								continue;
							}
							case 4u:
								num6 = (int)((num2 * 994859541) ^ 0x373BB35F);
								continue;
							case 2u:
								num4 = 0;
								num6 = ((int)num2 * -1650712405) ^ -23983192;
								continue;
							case 0u:
								array2[num4].Dispose();
								num6 = 1032928057;
								continue;
							default:
								goto end_IL_01c1;
							case 3u:
								break;
							case 1u:
								goto end_IL_01c1;
							}
							goto IL_01ef;
							continue;
							end_IL_01c1:
							break;
						}
						break;
					}
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_023b:
					int num8 = 909716407;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num8 ^ 0x76BC3161)) % 3)
						{
						case 2u:
							goto IL_0209;
						default:
							goto end_IL_021d;
						case 0u:
							break;
						case 1u:
							goto end_IL_021d;
						}
						goto IL_023b;
						IL_0209:
						enumerator.Dispose();
						num8 = ((int)num2 * -2028612692) ^ 0xD7F834F;
						continue;
						end_IL_021d:
						break;
					}
					break;
				}
			}
		}
		if (hashSet.Count == 0)
		{
			uint num2 = 652761556u;
			return (Utilization: null, Engines: _003CModule_003E.smethod_5<string>(-1145882798));
		}
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(_003CModule_003E.smethod_3<string>(-1474870168));
			try
			{
				ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				try
				{
					ManagementObjectCollection.ManagementObjectEnumerator enumerator2 = managementObjectCollection.GetEnumerator();
					try
					{
						int result = default;
						double num10 = default;
						string value = default;
						double value2 = default;
						while (enumerator2.MoveNext())
						{
							ManagementObject managementObject = (ManagementObject)enumerator2.Current;
							ManagementObject managementObject2 = managementObject;
							try
							{
								object obj2 = managementObject[_003CModule_003E.smethod_4<string>(1327212144)];
								object obj3;
								if (obj2 == null)
								{
									obj3 = null;
								}
								else
								{
									obj3 = obj2.ToString();
									if (obj3 != null)
									{
										goto IL_02d8;
									}
								}
								obj3 = "";
								goto IL_02d8;
								IL_02d8:
								Match match = Regex.Match((string)obj3, _003CModule_003E.smethod_2<string>(-207316106), RegexOptions.IgnoreCase);
								if (!match.Success)
								{
									continue;
								}
								while (true)
								{
									IL_0448:
									int num9 = 743379362;
									while (true)
									{
										uint num2;
										switch ((num2 = (uint)(num9 ^ 0x76BC3161)) % 9)
										{
										case 8u:
										{
											int num13;
											int num14;
											if (!int.TryParse(match.Groups[1].Value, out result))
											{
												num13 = -617308020;
												num14 = -617308020;
											}
											else
											{
												num13 = -189758137;
												num14 = -189758137;
											}
											num9 = num13 ^ ((int)num2 * -1241557629);
											continue;
										}
										case 7u:
											num10 = Convert.ToDouble(managementObject[_003CModule_003E.smethod_3<string>(1469308085)] ?? ((object)0), CultureInfo.InvariantCulture);
											num9 = 895747608;
											continue;
										case 5u:
										{
											int num15;
											int num16;
											if (!hashSet.Contains(result))
											{
												num15 = -267792679;
												num16 = -267792679;
											}
											else
											{
												num15 = -1568233665;
												num16 = -1568233665;
											}
											num9 = num15 ^ (int)(num2 * 737410340);
											continue;
										}
										case 3u:
										{
											value = match.Groups[2].Value;
											int num17;
											int num18;
											if (!dictionary.TryGetValue(value, out value2))
											{
												num17 = -596246409;
												num18 = -596246409;
											}
											else
											{
												num17 = -410164987;
												num18 = -410164987;
											}
											num9 = num17 ^ ((int)num2 * -443147719);
											continue;
										}
										case 2u:
										{
											int num11;
											int num12;
											if (num10 > value2)
											{
												num11 = 1883641429;
												num12 = 1883641429;
											}
											else
											{
												num11 = 239809054;
												num12 = 239809054;
											}
											num9 = num11 ^ ((int)num2 * -1557419577);
											continue;
										}
										case 0u:
											dictionary[value] = num10;
											num9 = 1826064333;
											continue;
										default:
											goto end_IL_0411;
										case 4u:
											break;
										case 1u:
											goto end_IL_0411;
										case 6u:
											goto end_IL_0411;
										}
										goto IL_0448;
										continue;
										end_IL_0411:
										break;
									}
									break;
								}
							}
							finally
							{
								if (managementObject2 != null)
								{
									while (true)
									{
										IL_048c:
										int num19 = 2055811228;
										while (true)
										{
											uint num2;
											switch ((num2 = (uint)(num19 ^ 0x76BC3161)) % 3)
											{
											case 1u:
												goto IL_0459;
											default:
												goto end_IL_046e;
											case 2u:
												break;
											case 0u:
												goto end_IL_046e;
											}
											goto IL_048c;
											IL_0459:
											((IDisposable)managementObject2).Dispose();
											num19 = ((int)num2 * -1382342979) ^ 0x217AF0E1;
											continue;
											end_IL_046e:
											break;
										}
										break;
									}
								}
							}
						}
					}
					finally
					{
						if (enumerator2 != null)
						{
							while (true)
							{
								IL_04db:
								int num20 = 1415429048;
								while (true)
								{
									uint num2;
									switch ((num2 = (uint)(num20 ^ 0x76BC3161)) % 3)
									{
									case 2u:
										goto IL_04a8;
									default:
										goto end_IL_04bd;
									case 0u:
										break;
									case 1u:
										goto end_IL_04bd;
									}
									goto IL_04db;
									IL_04a8:
									((IDisposable)enumerator2).Dispose();
									num20 = ((int)num2 * -794542043) ^ -177270628;
									continue;
									end_IL_04bd:
									break;
								}
								break;
							}
						}
					}
				}
				finally
				{
					if (managementObjectCollection != null)
					{
						while (true)
						{
							IL_051e:
							int num21 = 1512964920;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num21 ^ 0x76BC3161)) % 3)
								{
								case 2u:
									goto IL_04eb;
								default:
									goto end_IL_0500;
								case 0u:
									break;
								case 1u:
									goto end_IL_0500;
								}
								goto IL_051e;
								IL_04eb:
								((IDisposable)managementObjectCollection).Dispose();
								num21 = (int)((num2 * 1910306632) ^ 0x4193686F);
								continue;
								end_IL_0500:
								break;
							}
							break;
						}
					}
				}
			}
			finally
			{
				if (managementObjectSearcher != null)
				{
					while (true)
					{
						IL_0561:
						int num22 = 8186947;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num22 ^ 0x76BC3161)) % 3)
							{
							case 1u:
								goto IL_052e;
							default:
								goto end_IL_0543;
							case 0u:
								break;
							case 2u:
								goto end_IL_0543;
							}
							goto IL_0561;
							IL_052e:
							((IDisposable)managementObjectSearcher).Dispose();
							num22 = (int)((num2 * 1093144882) ^ 0x61171A48);
							continue;
							end_IL_0543:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			(double?, string) result2 = default;
			while (true)
			{
				int num23 = 273799011;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num23 ^ 0x76BC3161)) % 3)
					{
					case 1u:
						goto IL_056e;
					case 2u:
						break;
					default:
						return result2;
					}
					break;
					IL_056e:
					result2 = (null, _003CModule_003E.smethod_3<string>(-1975742864));
					num23 = 156255904;
				}
			}
		}
		if (dictionary.Count == 0)
		{
			uint num2 = 1255685366u;
			return (Utilization: 0.0, Engines: _003CModule_003E.smethod_2<string>(704922089));
		}
		double value3 = dictionary.Values.Max();
		string text = string.Join(_003CModule_003E.smethod_2<string>(1769816805), (from pair in dictionary
			where pair.Value > 0.0
			orderby pair.Value descending
			select pair).Select((KeyValuePair<string, double> pair) =>
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(pair.Key);
			defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1155800817));
			defaultInterpolatedStringHandler.AppendFormatted(pair.Value, _003CModule_003E.smethod_6<string>(-1896554681));
			defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1864663578));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));
		return (Utilization: value3, Engines: (text.Length > 0) ? text : _003CModule_003E.smethod_2<string>(-1213970026));
	}

	private static string LogField(string text, string marker, string field)
	{
		int num = text.LastIndexOf(marker, StringComparison.OrdinalIgnoreCase);
		Match match = default;
		int num6 = default;
		while (true)
		{
			int num2 = 1511964823;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x333B6854)) % 8)
				{
				case 7u:
				{
					int num7 = num;
					match = Regex.Match(text.Substring(num7, ((num6 < 0) ? text.Length : num6) - num7).Replace(_003CModule_003E.smethod_3<string>(-862873709), _003CModule_003E.smethod_5<string>(-812490802)), _003CModule_003E.smethod_5<string>(-812490802) + Regex.Escape(field) + _003CModule_003E.smethod_5<string>(739150068), RegexOptions.IgnoreCase);
					num2 = 1300218446;
					continue;
				}
				case 6u:
					num6 = text.IndexOf('\n', num);
					num2 = 2060865163;
					continue;
				case 3u:
				{
					int num8;
					int num9;
					if (num < 0)
					{
						num8 = -1701576835;
						num9 = -1701576835;
					}
					else
					{
						num8 = -1930370201;
						num9 = -1930370201;
					}
					num2 = num8 ^ (int)(num3 * 774046871);
					continue;
				}
				case 2u:
				{
					int num4;
					int num5;
					if (match.Success)
					{
						num4 = -1558271277;
						num5 = -1558271277;
					}
					else
					{
						num4 = -1657315769;
						num5 = -1657315769;
					}
					num2 = num4 ^ (int)(num3 * 1717133321);
					continue;
				}
				case 0u:
					break;
				case 1u:
					return "";
				case 4u:
					return "";
				default:
					return match.Groups[1].Value;
				}
				break;
			}
		}
	}

	private static string Tail(string path, int maximumBytes)
	{
		string result = default;
		try
		{
			if (!File.Exists(path))
			{
				while (true)
				{
					int num = -2041021049;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1315243902)) % 4)
						{
						case 1u:
							result = "";
							num = (int)(num2 * 818452379) ^ -1110372778;
							continue;
						case 2u:
							break;
						default:
							goto end_IL_0040;
						case 3u:
							goto end_IL_0000;
						}
						break;
					}
					continue;
					end_IL_0040:
					break;
				}
			}
			FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			try
			{
				long num3 = Math.Max(0L, fileStream.Length - maximumBytes);
				while (true)
				{
					IL_00a0:
					int num4 = -950855255;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num4 ^ -1315243902)) % 3)
						{
						case 2u:
							goto IL_006b;
						case 0u:
							break;
						default:
						{
							StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
							try
							{
								if (num3 > 0L)
								{
									goto IL_00c0;
								}
								goto IL_00fe;
								IL_00c0:
								int num5 = -389814601;
								goto IL_00dc;
								IL_00dc:
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ -1315243902)) % 4)
									{
									case 3u:
										break;
									case 1u:
										streamReader.ReadLine();
										num5 = (int)((num2 * 1981361871) ^ 0x188ACE3F);
										continue;
									default:
										goto end_IL_00b4;
									case 2u:
										goto IL_00fe;
									case 0u:
										goto end_IL_00b4;
									}
									break;
								}
								goto IL_00c0;
								IL_00fe:
								result = streamReader.ReadToEnd();
								num5 = -736163970;
								goto IL_00dc;
								end_IL_00b4:;
							}
							finally
							{
								if (streamReader != null)
								{
									while (true)
									{
										IL_0148:
										int num6 = -1292333920;
										while (true)
										{
											switch ((num2 = (uint)(num6 ^ -1315243902)) % 3)
											{
											case 2u:
												goto IL_0116;
											default:
												goto end_IL_012a;
											case 0u:
												break;
											case 1u:
												goto end_IL_012a;
											}
											goto IL_0148;
											IL_0116:
											((IDisposable)streamReader).Dispose();
											num6 = ((int)num2 * -1728713942) ^ -629429763;
											continue;
											end_IL_012a:
											break;
										}
										break;
									}
								}
							}
							goto end_IL_0082;
						}
						}
						goto IL_00a0;
						IL_006b:
						fileStream.Seek(num3, SeekOrigin.Begin);
						num4 = ((int)num2 * -1617404026) ^ -1966794842;
						continue;
						end_IL_0082:
						break;
					}
					break;
				}
			}
			finally
			{
				if (fileStream != null)
				{
					while (true)
					{
						IL_0187:
						int num7 = -751198855;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num7 ^ -1315243902)) % 3)
							{
							case 1u:
								goto IL_0155;
							default:
								goto end_IL_0169;
							case 0u:
								break;
							case 2u:
								goto end_IL_0169;
							}
							goto IL_0187;
							IL_0155:
							((IDisposable)fileStream).Dispose();
							num7 = (int)((num2 * 240774723) ^ 0x62F31BA5);
							continue;
							end_IL_0169:
							break;
						}
						break;
					}
				}
			}
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_01c6:
				int num8 = -964987858;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num8 ^ -1315243902)) % 3)
					{
					case 2u:
						goto IL_0194;
					default:
						goto end_IL_01a8;
					case 0u:
						break;
					case 1u:
						goto end_IL_01a8;
					}
					goto IL_01c6;
					IL_0194:
					result = "";
					num8 = (int)((num2 * 1955830437) ^ 0x58AB382);
					continue;
					end_IL_01a8:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static Dictionary<string, SavedValue> LoadBackup()
	{
		try
		{
			return File.Exists(BackupFile) ? (JsonSerializer.Deserialize<Dictionary<string, SavedValue>>(File.ReadAllText(BackupFile)) ?? new Dictionary<string, SavedValue>(StringComparer.OrdinalIgnoreCase)) : new Dictionary<string, SavedValue>(StringComparer.OrdinalIgnoreCase);
		}
		catch
		{
			return new Dictionary<string, SavedValue>(StringComparer.OrdinalIgnoreCase);
		}
	}

	private static void SaveBackup(Dictionary<string, SavedValue> saved)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(BackupFile));
		while (true)
		{
			int num = 276394495;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x691AE524)) % 3)
				{
				case 2u:
					goto IL_0012;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_0012:
				File.WriteAllText(BackupFile, JsonSerializer.Serialize(saved, new JsonSerializerOptions
				{
					WriteIndented = true
				}));
				num = (int)((num2 * 1630882158) ^ 0x54DB6AFE);
			}
		}
	}
}
