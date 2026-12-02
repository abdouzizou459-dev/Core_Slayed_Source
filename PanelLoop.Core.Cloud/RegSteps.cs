using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using Microsoft.Win32;
using PanelLoop.Core.Tac;

namespace PanelLoop.Core.Cloud;

public static class RegSteps
{
	private static readonly (string Hive, string Prefix)[] Allowed = new (string, string)[8]
	{
		(_003CModule_003E.smethod_4<string>(-1555348297), _003CModule_003E.smethod_2<string>(588487070)),
		(_003CModule_003E.smethod_4<string>(-1555348297), _003CModule_003E.smethod_4<string>(-748105548)),
		(_003CModule_003E.smethod_3<string>(497275892), _003CModule_003E.smethod_6<string>(-736901654)),
		(_003CModule_003E.smethod_6<string>(1168783486), _003CModule_003E.smethod_2<string>(-20381039)),
		(_003CModule_003E.smethod_3<string>(1063886790), _003CModule_003E.smethod_2<string>(-202828678)),
		(_003CModule_003E.smethod_5<string>(950584019), _003CModule_003E.smethod_6<string>(348153134)),
		(_003CModule_003E.smethod_5<string>(-354485187), _003CModule_003E.smethod_3<string>(1472273996)),
		(_003CModule_003E.smethod_3<string>(497275892), _003CModule_003E.smethod_6<string>(1543823570))
	};

	public static bool IsAllowed(RegStep s)
	{
		while (true)
		{
			int num = 809534633;
			while (true)
			{
				switch ((uint)(num ^ 0x2E2919AB) % 5u)
				{
				case 4u:
				{
					int num3;
					if (s.Path.Contains(_003CModule_003E.smethod_3<string>(-1669118863), StringComparison.OrdinalIgnoreCase))
					{
						num = 1856221014;
						num3 = 1856221014;
					}
					else
					{
						num = 749002899;
						num3 = 749002899;
					}
					continue;
				}
				case 3u:
				{
					int num2;
					if (s.Path.Contains(_003CModule_003E.smethod_3<string>(-1434379182), StringComparison.Ordinal))
					{
						num = 1856221014;
						num2 = 1856221014;
					}
					else
					{
						num = 1593265266;
						num2 = 1593265266;
					}
					continue;
				}
				case 0u:
					break;
				case 1u:
					return Allowed.Any(((string Hive, string Prefix) a) =>
					{
						if (a.Hive == s.Hive)
						{
							while (true)
							{
								int num4 = -48927568;
								while (true)
								{
									uint num5;
									switch ((num5 = (uint)(num4 ^ -1693625434)) % 5)
									{
									case 1u:
									{
										int num6;
										int num7;
										if (s.Path.Equals(a.Prefix.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
										{
											num6 = 2059189454;
											num7 = 2059189454;
										}
										else
										{
											num6 = 2115726773;
											num7 = 2115726773;
										}
										num4 = num6 ^ ((int)num5 * -1852220812);
										continue;
									}
									case 0u:
										break;
									case 2u:
										return true;
									case 3u:
										return s.Path.StartsWith(a.Prefix.TrimEnd('\\') + _003CModule_003E.smethod_4<string>(-2060985498), StringComparison.OrdinalIgnoreCase);
									default:
										goto end_IL_0081;
									}
									break;
								}
								continue;
								end_IL_0081:
								break;
							}
						}
						return false;
					});
				default:
					return false;
				}
				break;
			}
		}
	}

	public static TweakHive Hive(RegStep s)
	{
		if (!(s.Hive == _003CModule_003E.smethod_3<string>(497275892)))
		{
			return TweakHive.CurrentUser;
		}
		return TweakHive.LocalMachine;
	}

	public static RegOp ToOp(RegStep s)
	{
		if (!IsAllowed(s))
		{
			goto IL_00fb;
		}
		goto IL_01e6;
		IL_00fb:
		int num = -1040263572;
		goto IL_018f;
		IL_018f:
		(RegistryValueKind, object) tuple2 = default;
		RegistryValueKind item = default;
		object item2 = default;
		string kind = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -413185238)) % 17)
			{
			case 16u:
				break;
			case 15u:
				tuple2 = (RegistryValueKind.Binary, Convert.FromBase64String(s.Value));
				num = -1992122206;
				continue;
			case 14u:
				goto IL_005a;
			case 13u:
				goto IL_0088;
			case 12u:
				tuple2 = (RegistryValueKind.String, s.Value);
				num = -1805537721;
				continue;
			case 11u:
				goto IL_00cd;
			case 10u:
				goto end_IL_018f;
			case 9u:
				tuple2 = (RegistryValueKind.DWord, int.Parse(s.Value, CultureInfo.InvariantCulture));
				num = -185639281;
				continue;
			case 7u:
				num = (int)(num2 * 797145571) ^ -2070966547;
				continue;
			case 6u:
				num = (int)(num2 * 23688771) ^ -1759001649;
				continue;
			case 5u:
				num = (int)((num2 * 901004808) ^ 0x3E6931CA);
				continue;
			case 3u:
				tuple2 = (RegistryValueKind.QWord, long.Parse(s.Value, CultureInfo.InvariantCulture));
				num = -1992122206;
				continue;
			case 0u:
			{
				(RegistryValueKind, object) tuple = tuple2;
				item = tuple.Item1;
				item2 = tuple.Item2;
				num = -1509596383;
				continue;
			}
			case 8u:
				goto IL_01e6;
			case 1u:
				throw new TacException(_003CModule_003E.smethod_4<string>(-399765260));
			case 4u:
				throw new TacException(_003CModule_003E.smethod_3<string>(-1820947908));
			default:
				return new RegOp(Hive(s), s.Path, s.Name, item, item2);
			}
			int num3;
			if (!(kind == _003CModule_003E.smethod_4<string>(-592058915)))
			{
				num = -1814255911;
				num3 = -1814255911;
			}
			else
			{
				num = -1664920757;
				num3 = -1664920757;
			}
			continue;
			IL_00cd:
			int num4;
			if (!(kind == _003CModule_003E.smethod_5<string>(101228700)))
			{
				num = -594198066;
				num4 = -594198066;
			}
			else
			{
				num = -1308254381;
				num4 = -1308254381;
			}
			continue;
			IL_005a:
			int num5;
			if (kind == _003CModule_003E.smethod_4<string>(851679191))
			{
				num = -666800233;
				num5 = -666800233;
			}
			else
			{
				num = -387601139;
				num5 = -387601139;
			}
			continue;
			IL_0088:
			int num6;
			if (!(kind == _003CModule_003E.smethod_2<string>(1168720520)))
			{
				num = -2133803342;
				num6 = -2133803342;
			}
			else
			{
				num = -460987297;
				num6 = -460987297;
			}
			continue;
			end_IL_018f:
			break;
		}
		goto IL_00fb;
		IL_01e6:
		kind = s.Kind;
		num = -1702759558;
		goto IL_018f;
	}

	private static RegistryKey Root(TweakHive hive)
	{
		if (hive != TweakHive.CurrentUser)
		{
			return Registry.LocalMachine;
		}
		return Registry.CurrentUser;
	}

	public static bool Matches(RegStep s)
	{
		bool result = default;
		try
		{
			RegOp regOp = ToOp(s);
			RegistryKey registryKey = Root(regOp.Hive).OpenSubKey(regOp.Path);
			try
			{
				object? obj;
				if (registryKey != null)
				{
					obj = registryKey.GetValue(regOp.Name);
					goto IL_005a;
				}
				goto IL_015d;
				IL_015d:
				int num = -867368394;
				goto IL_011e;
				IL_005a:
				object obj2 = obj;
				num = -915926386;
				goto IL_011e;
				IL_011e:
				byte[] array2 = default;
				byte[] array = default;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1064472790)) % 11)
					{
					case 10u:
						result = array2.SequenceEqual(array);
						num = ((int)num2 * -1221744219) ^ 0x432B9AF1;
						continue;
					case 9u:
						break;
					case 7u:
						result = string.Equals(Convert.ToString(obj2, CultureInfo.InvariantCulture), Convert.ToString(regOp.Value, CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase);
						num = -665719896;
						continue;
					case 6u:
						result = false;
						num = (int)((num2 * 1785725328) ^ 0x48C05A2);
						continue;
					case 5u:
					{
						int num5;
						int num6;
						if (obj2 == null)
						{
							num5 = 508729888;
							num6 = 508729888;
						}
						else
						{
							num5 = 863619216;
							num6 = 863619216;
						}
						num = num5 ^ ((int)num2 * -450987205);
						continue;
					}
					case 2u:
						goto IL_00ca;
					case 0u:
					{
						array = obj2 as byte[];
						int num3;
						int num4;
						if (array != null)
						{
							num3 = 1135539122;
							num4 = 1135539122;
						}
						else
						{
							num3 = 952986738;
							num4 = 952986738;
						}
						num = num3 ^ ((int)num2 * -58223393);
						continue;
					}
					default:
						goto end_IL_001e;
					case 3u:
						goto IL_015d;
					case 1u:
						goto end_IL_001e;
					case 4u:
						goto end_IL_001e;
					case 8u:
						goto end_IL_001e;
					}
					break;
					IL_00ca:
					array2 = regOp.Value as byte[];
					int num7;
					if (array2 == null)
					{
						num = -1308536584;
						num7 = -1308536584;
					}
					else
					{
						num = -1465698916;
						num7 = -1465698916;
					}
				}
				obj = null;
				goto IL_005a;
				end_IL_001e:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_01a1:
						int num8 = -1485322638;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num8 ^ -1064472790)) % 3)
							{
							case 1u:
								goto IL_016f;
							default:
								goto end_IL_0183;
							case 0u:
								break;
							case 2u:
								goto end_IL_0183;
							}
							goto IL_01a1;
							IL_016f:
							((IDisposable)registryKey).Dispose();
							num8 = (int)((num2 * 1630194941) ^ 0x51ABA3F7);
							continue;
							end_IL_0183:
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
				IL_01db:
				int num9 = -2003794332;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num9 ^ -1064472790)) % 3)
					{
					case 1u:
						goto IL_01ac;
					default:
						goto end_IL_01bd;
					case 2u:
						break;
					case 0u:
						goto end_IL_01bd;
					}
					goto IL_01db;
					IL_01ac:
					result = false;
					num9 = ((int)num2 * -279957465) ^ -407345020;
					continue;
					end_IL_01bd:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static bool Apply(RegStep s)
	{
		RegOp regOp = ToOp(s);
		bool result = default;
		try
		{
			RegistryKey registryKey = Root(regOp.Hive).CreateSubKey(regOp.Path, writable: true);
			try
			{
				if (registryKey != null)
				{
					goto IL_0062;
				}
				while (true)
				{
					int num = 239013112;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x533D2BFF)) % 4)
						{
						case 3u:
							result = false;
							num = (int)((num2 * 1405513466) ^ 0xDCAA734);
							continue;
						case 0u:
							break;
						case 1u:
							goto end_IL_0056;
						default:
							goto IL_0062;
						}
						break;
					}
					continue;
					end_IL_0056:
					break;
				}
				goto end_IL_001f;
				IL_0062:
				registryKey.SetValue(regOp.Name, regOp.Value, regOp.Kind);
				result = true;
				end_IL_001f:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_00b8:
						int num3 = 606996544;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x533D2BFF)) % 3)
							{
							case 1u:
								goto IL_0086;
							default:
								goto end_IL_009a;
							case 2u:
								break;
							case 0u:
								goto end_IL_009a;
							}
							goto IL_00b8;
							IL_0086:
							((IDisposable)registryKey).Dispose();
							num3 = ((int)num2 * -1462578413) ^ 0x648E0E05;
							continue;
							end_IL_009a:
							break;
						}
						break;
					}
				}
			}
		}
		catch (Exception ex) when ((ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException) ? true : false)
		{
			while (true)
			{
				IL_0125:
				int num4 = 749242156;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ 0x533D2BFF)) % 3)
					{
					case 2u:
						goto IL_00f7;
					default:
						goto end_IL_0107;
					case 0u:
						break;
					case 1u:
						goto end_IL_0107;
					}
					goto IL_0125;
					IL_00f7:
					result = false;
					num4 = ((int)num2 * -10763501) ^ 0x50262DF1;
					continue;
					end_IL_0107:
					break;
				}
				break;
			}
		}
		return result;
	}
}
