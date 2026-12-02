using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PanelLoop.Core.Tac;

public sealed class CleanerPolicy
{
	[CompilerGenerated]
	private sealed class _003CDeniedFor_003Ed__10 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private TacEnvironment env;

		public TacEnvironment _003C_003E3__env;

		private string _003Clocal_003E5__2;

		string IEnumerator<string>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CDeniedFor_003Ed__10(int _003C_003E1__state)
		{
			while (true)
			{
				int num = 1815137152;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4D6084E4)) % 3)
					{
					case 1u:
						goto IL_0008;
					case 0u:
						break;
					default:
						_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
						return;
					}
					break;
					IL_0008:
					this._003C_003E1__state = _003C_003E1__state;
					num = (int)(num2 * 1127184285) ^ -570902246;
				}
			}
		}

		void IDisposable.Dispose()
		{
			_003Clocal_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			while (true)
			{
				int num2 = 1001308896;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0xA3D7524)) % 43)
					{
					case 42u:
						_003C_003E1__state = -1;
						_003C_003E2__current = env.ConfigsDb;
						num2 = 1835727606;
						continue;
					case 41u:
						_003C_003E2__current = TacKeymapProfiles.Folder;
						num2 = ((int)num3 * -1980810458) ^ 0x4DF91F52;
						continue;
					case 40u:
						goto IL_004b;
					case 39u:
						_003C_003E1__state = 7;
						num2 = (int)(num3 * 1732715448) ^ -337168769;
						continue;
					case 36u:
						_003C_003E1__state = 2;
						num2 = (int)((num3 * 880019216) ^ 0x44226D69);
						continue;
					case 34u:
						goto IL_008e;
					case 33u:
						_003Clocal_003E5__2 = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
						num2 = ((int)num3 * -973021026) ^ -1393641077;
						continue;
					case 27u:
						_003C_003E2__current = Path.Combine(env.AppDir, _003CModule_003E.smethod_4<string>(21084590));
						num2 = 926987102;
						continue;
					case 26u:
						switch (num)
						{
						case 3:
							break;
						case 8:
							goto IL_004b;
						case 11:
							goto IL_008e;
						default:
							goto IL_0122;
						case 0:
							goto IL_0134;
						case 1:
							goto IL_0145;
						case 2:
							goto IL_0156;
						case 4:
							goto IL_0167;
						case 5:
							goto IL_018e;
						case 6:
							goto IL_019f;
						case 7:
							goto IL_01b0;
						case 9:
							goto IL_01c1;
						case 10:
							goto IL_01d2;
						case 12:
							goto IL_0462;
						}
						goto case 42u;
					case 21u:
						goto IL_0134;
					case 15u:
						goto IL_0145;
					case 6u:
						goto IL_0156;
					case 10u:
						goto IL_0167;
					case 12u:
						goto IL_018e;
					case 11u:
						goto IL_019f;
					case 4u:
						goto IL_01b0;
					case 23u:
						goto IL_01c1;
					case 18u:
						goto IL_01d2;
					case 22u:
						_003C_003E2__current = Path.Combine(_003Clocal_003E5__2, _003CModule_003E.smethod_6<string>(960904069));
						num2 = 1862608358;
						continue;
					case 19u:
						_003C_003E1__state = 9;
						num2 = (int)(num3 * 2104332255) ^ -1048132562;
						continue;
					case 17u:
						_003C_003E1__state = 11;
						num2 = ((int)num3 * -1857849959) ^ 0x1E009225;
						continue;
					case 16u:
						_003C_003E2__current = TacEnvironment.BackupRoot;
						num2 = (int)(num3 * 1368398847) ^ -1438751710;
						continue;
					case 14u:
						_003C_003E1__state = 5;
						num2 = (int)((num3 * 943239201) ^ 0x293708EE);
						continue;
					case 13u:
						_003C_003E2__current = Path.Combine(env.Root, _003CModule_003E.smethod_6<string>(940544694));
						_003C_003E1__state = 1;
						num2 = 30247308;
						continue;
					case 5u:
						_003C_003E2__current = TacDirectX.WatermarkDir;
						num2 = ((int)num3 * -187005606) ^ 0x621C04FD;
						continue;
					case 3u:
						_003C_003E2__current = Path.Combine(env.Root, _003CModule_003E.smethod_6<string>(940544694), _003CModule_003E.smethod_5<string>(-1226664290));
						num2 = 32706457;
						continue;
					case 2u:
						_003C_003E2__current = Path.Combine(env.AppDir, _003CModule_003E.smethod_4<string>(-700784463));
						_003C_003E1__state = 6;
						num2 = 552823893;
						continue;
					case 0u:
						_003C_003E2__current = Path.Combine(env.Root, _003CModule_003E.smethod_3<string>(121353500), _003CModule_003E.smethod_2<string>(420518455));
						_003C_003E1__state = 3;
						num2 = 1754009889;
						continue;
					case 32u:
						break;
					case 7u:
						_003C_003E1__state = 4;
						return true;
					case 8u:
						_003C_003E1__state = 10;
						return true;
					case 9u:
						_003C_003E1__state = 12;
						return true;
					case 20u:
						return true;
					case 24u:
						return true;
					case 25u:
						_003C_003E1__state = 8;
						return true;
					default:
						goto IL_0462;
					case 28u:
						return true;
					case 29u:
						return true;
					case 30u:
						return true;
					case 31u:
						return true;
					case 35u:
						return true;
					case 37u:
						return true;
					case 38u:
						{
							return false;
						}
						IL_0462:
						_003C_003E1__state = -1;
						return false;
						IL_01d2:
						_003C_003E1__state = -1;
						_003C_003E2__current = Path.Combine(_003Clocal_003E5__2, _003CModule_003E.smethod_3<string>(739661763));
						num2 = 123907834;
						continue;
						IL_01c1:
						_003C_003E1__state = -1;
						num2 = 1403964622;
						continue;
						IL_01b0:
						_003C_003E1__state = -1;
						num2 = 1554528193;
						continue;
						IL_019f:
						_003C_003E1__state = -1;
						num2 = 1332686758;
						continue;
						IL_018e:
						_003C_003E1__state = -1;
						num2 = 804826553;
						continue;
						IL_0167:
						_003C_003E1__state = -1;
						_003C_003E2__current = Path.GetDirectoryName(env.ConfigsDb);
						num2 = 248604403;
						continue;
						IL_0156:
						_003C_003E1__state = -1;
						num2 = 261503060;
						continue;
						IL_0145:
						_003C_003E1__state = -1;
						num2 = 1029838320;
						continue;
						IL_0134:
						_003C_003E1__state = -1;
						num2 = 2018969987;
						continue;
						IL_0122:
						num2 = (int)((num3 * 693515027) ^ 0x6801DE34);
						continue;
						IL_008e:
						_003C_003E1__state = -1;
						num2 = 2124672725;
						continue;
						IL_004b:
						_003C_003E1__state = -1;
						num2 = 468286864;
						continue;
					}
					break;
				}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (_003C_003E1__state == -2)
			{
				goto IL_0062;
			}
			goto IL_00a5;
			IL_0062:
			int num = 867179711;
			goto IL_0078;
			IL_0078:
			_003CDeniedFor_003Ed__10 obj = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x764B63D3)) % 7)
				{
				case 6u:
					_003C_003E1__state = 0;
					num = ((int)num2 * -1822420958) ^ 0x17438E26;
					continue;
				case 5u:
					num = (int)((num2 * 2029411521) ^ 0x1FDFEE0E);
					continue;
				case 4u:
				{
					int num3;
					int num4;
					if (_003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
					{
						num3 = -1406782934;
						num4 = -1406782934;
					}
					else
					{
						num3 = -765953725;
						num4 = -765953725;
					}
					num = num3 ^ (int)(num2 * 263546240);
					continue;
				}
				case 3u:
					break;
				case 2u:
					obj = this;
					num = (int)((num2 * 1549355328) ^ 0x7F201FE3);
					continue;
				case 1u:
					goto IL_00a5;
				default:
					obj.env = _003C_003E3__env;
					return obj;
				}
				break;
			}
			goto IL_0062;
			IL_00a5:
			obj = new _003CDeniedFor_003Ed__10(0);
			num = 1968912126;
			goto IL_0078;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private static readonly string[] DeniedExtensions = new string[10]
	{
		_003CModule_003E.smethod_3<string>(644210362),
		_003CModule_003E.smethod_6<string>(-887661970),
		_003CModule_003E.smethod_4<string>(-1458900538),
		_003CModule_003E.smethod_3<string>(-1536142387),
		_003CModule_003E.smethod_2<string>(1457934971),
		_003CModule_003E.smethod_6<string>(-1460357268),
		_003CModule_003E.smethod_5<string>(1469206705),
		_003CModule_003E.smethod_6<string>(-385358448),
		_003CModule_003E.smethod_2<string>(1273359395),
		_003CModule_003E.smethod_4<string>(-2144522569)
	};

	private readonly Func<string, FileAttributes?> _attributes;

	public IReadOnlyList<string> AllowedRoots { get; }

	public IReadOnlyList<string> Denied { get; }

	public CleanerPolicy(IEnumerable<string> allowedRoots, IEnumerable<string> denied, Func<string, FileAttributes?>? attributes = null)
	{
		while (true)
		{
			int num = 1739280033;
			while (true)
			{
				Func<string, string> selector;
				switch ((uint)(num ^ 0x4782BCD1) % 3u)
				{
				case 1u:
					AllowedRoots = allowedRoots.Select(Norm).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
					selector = Norm;
					goto IL_005e;
				case 2u:
					break;
				default:
					_attributes = attributes ?? new Func<string, FileAttributes?>(RealAttributes);
					return;
				}
				break;
				IL_005e:
				Denied = denied.Select(selector).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
				num = 76846858;
			}
		}
	}

	public static CleanerPolicy For(TacEnvironment env)
	{
		return new CleanerPolicy(from r in TacCleaner.Roots(env)
			select r.Path, DeniedFor(env));
	}

	[IteratorStateMachine(typeof(_003CDeniedFor_003Ed__10))]
	public static IEnumerable<string> DeniedFor(TacEnvironment env)
	{
		//yield-return decompiler failed: Missing enumeratorCtor.Body
		return new _003CDeniedFor_003Ed__10(-2)
		{
			_003C_003E3__env = env
		};
	}

	public string? Check(string path)
	{
		string full;
		string result = default;
		try
		{
			full = Norm(path);
		}
		catch
		{
			result = _003CModule_003E.smethod_6<string>(-867550034);
			goto IL_03c1;
		}
		string text = AllowedRoots.FirstOrDefault((string r) => Under(full, r) || Same(full, r));
		if (text == null)
		{
			goto IL_004f;
		}
		goto IL_0086;
		IL_00a2:
		IEnumerator<string> enumerator = Denied.GetEnumerator();
		uint num3;
		try
		{
			string current = default;
			while (true)
			{
				IL_01ca:
				int num;
				int num2;
				if (enumerator.MoveNext())
				{
					num = -771214296;
					num2 = -771214296;
				}
				else
				{
					num = -1014973790;
					num2 = -1014973790;
				}
				while (true)
				{
					switch ((num3 = (uint)(num ^ -906772246)) % 9)
					{
					case 8u:
						num = -771214296;
						continue;
					case 6u:
					{
						int num6;
						int num7;
						if (string.Equals(full, current, StringComparison.OrdinalIgnoreCase))
						{
							num6 = -155518929;
							num7 = -155518929;
						}
						else
						{
							num6 = -197731306;
							num7 = -197731306;
						}
						num = num6 ^ ((int)num3 * -1344843435);
						continue;
					}
					case 5u:
					{
						int num8;
						int num9;
						if (Under(full, current))
						{
							num8 = -927411725;
							num9 = -927411725;
						}
						else
						{
							num8 = -1960217291;
							num9 = -1960217291;
						}
						num = num8 ^ (int)(num3 * 203494520);
						continue;
					}
					case 4u:
						result = _003CModule_003E.smethod_2<string>(-1832506342);
						num = -1262294633;
						continue;
					case 2u:
						current = enumerator.Current;
						num = -1534825594;
						continue;
					case 0u:
					{
						int num4;
						int num5;
						if (Under(current, full))
						{
							num4 = 940888215;
							num5 = 940888215;
						}
						else
						{
							num4 = 1429810028;
							num5 = 1429810028;
						}
						num = num4 ^ ((int)num3 * -527977956);
						continue;
					}
					default:
						goto end_IL_0184;
					case 3u:
						break;
					case 7u:
						goto end_IL_0184;
					case 1u:
						goto IL_03c1;
					}
					goto IL_01ca;
					continue;
					end_IL_0184:
					break;
				}
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_0215:
					int num10 = -1917274354;
					while (true)
					{
						switch ((num3 = (uint)(num10 ^ -906772246)) % 3)
						{
						case 1u:
							goto IL_01e3;
						default:
							goto end_IL_01f7;
						case 2u:
							break;
						case 0u:
							goto end_IL_01f7;
						}
						goto IL_0215;
						IL_01e3:
						enumerator.Dispose();
						num10 = (int)(num3 * 540114558) ^ -1559508119;
						continue;
						end_IL_01f7:
						break;
					}
					break;
				}
			}
		}
		if (DeniedExtensions.Contains(Path.GetExtension(full), StringComparer.OrdinalIgnoreCase))
		{
			goto IL_023c;
		}
		goto IL_039a;
		IL_004f:
		int num11 = -241549161;
		goto IL_0054;
		IL_0054:
		switch ((num3 = (uint)(num11 ^ -906772246)) % 5)
		{
		case 2u:
			break;
		case 3u:
			goto IL_0086;
		case 0u:
			return _003CModule_003E.smethod_5<string>(-1434354918);
		default:
			goto IL_00a2;
		case 4u:
			return _003CModule_003E.smethod_5<string>(-322606932);
		}
		goto IL_004f;
		IL_039a:
		string text2 = full;
		int num12 = -143409398;
		goto IL_034f;
		IL_0086:
		int num13;
		if (string.Equals(full, text, StringComparison.OrdinalIgnoreCase))
		{
			num11 = -528761190;
			num13 = -528761190;
		}
		else
		{
			num11 = -1308281508;
			num13 = -1308281508;
		}
		goto IL_0054;
		IL_023c:
		num12 = -252866247;
		goto IL_034f;
		IL_034f:
		FileAttributes valueOrDefault = default;
		FileAttributes? fileAttributes = default;
		while (true)
		{
			switch ((num3 = (uint)(num12 ^ -906772246)) % 14)
			{
			case 11u:
				break;
			case 9u:
				valueOrDefault = fileAttributes.GetValueOrDefault();
				num12 = ((int)num3 * -186625120) ^ -1533916110;
				continue;
			case 8u:
			{
				int num16;
				int num17;
				if (valueOrDefault.HasFlag(FileAttributes.ReparsePoint))
				{
					num16 = 905204650;
					num17 = 905204650;
				}
				else
				{
					num16 = 1455332849;
					num17 = 1455332849;
				}
				num12 = num16 ^ (int)(num3 * 1721845611);
				continue;
			}
			case 7u:
				goto IL_029f;
			case 6u:
			{
				int num18;
				int num19;
				if (fileAttributes.HasValue)
				{
					num18 = 1297977269;
					num19 = 1297977269;
				}
				else
				{
					num18 = 1068853845;
					num19 = 1068853845;
				}
				num12 = num18 ^ (int)(num3 * 619009627);
				continue;
			}
			case 5u:
			{
				int num14;
				int num15;
				if (text2.Length < text.Length)
				{
					num14 = -374894096;
					num15 = -374894096;
				}
				else
				{
					num14 = -293277200;
					num15 = -293277200;
				}
				num12 = num14 ^ (int)(num3 * 2007504880);
				continue;
			}
			case 4u:
				fileAttributes = _attributes(text2);
				num12 = -657410866;
				continue;
			case 3u:
				text2 = Path.GetDirectoryName(text2);
				num12 = -93640381;
				continue;
			case 0u:
				num12 = (int)(num3 * 507699092) ^ -1291508541;
				continue;
			case 13u:
				goto IL_039a;
			case 1u:
				return _003CModule_003E.smethod_5<string>(1082564265);
			case 2u:
				return _003CModule_003E.smethod_4<string>(-316197153);
			case 12u:
				return null;
			default:
				goto IL_03c1;
			}
			break;
			IL_029f:
			int num20;
			if (text2 != null)
			{
				num12 = -1598566983;
				num20 = -1598566983;
			}
			else
			{
				num12 = -909024480;
				num20 = -909024480;
			}
		}
		goto IL_023c;
		IL_03c1:
		return result;
	}

	public string? CheckRoot(string root)
	{
		string text = Norm(root);
		if (!AllowedRoots.Contains(text, StringComparer.OrdinalIgnoreCase))
		{
			uint num = 190151617u;
			return _003CModule_003E.smethod_6<string>(-626454241);
		}
		IEnumerator<string> enumerator = Denied.GetEnumerator();
		string result = default;
		try
		{
			string current = default;
			while (true)
			{
				IL_0110:
				int num2;
				int num3;
				if (enumerator.MoveNext())
				{
					num2 = -1641225860;
					num3 = -1641225860;
				}
				else
				{
					num2 = -992830058;
					num3 = -992830058;
				}
				while (true)
				{
					uint num;
					switch ((num = (uint)(num2 ^ -231462700)) % 7)
					{
					case 6u:
					{
						int num7;
						int num8;
						if (Under(text, current))
						{
							num7 = 744347530;
							num8 = 744347530;
						}
						else
						{
							num7 = 119496708;
							num8 = 119496708;
						}
						num2 = num7 ^ (int)(num * 101428411);
						continue;
					}
					case 4u:
					{
						int num5;
						int num6;
						if (!Under(current, text))
						{
							num5 = 1696504078;
							num6 = 1696504078;
						}
						else
						{
							num5 = 1591645728;
							num6 = 1591645728;
						}
						num2 = num5 ^ (int)(num * 1561832411);
						continue;
					}
					case 1u:
					{
						current = enumerator.Current;
						int num4;
						if (string.Equals(text, current, StringComparison.OrdinalIgnoreCase))
						{
							num2 = -1066274243;
							num4 = -1066274243;
						}
						else
						{
							num2 = -1741467167;
							num4 = -1741467167;
						}
						continue;
					}
					case 0u:
						num2 = -1641225860;
						continue;
					default:
						goto end_IL_00d3;
					case 3u:
						break;
					case 2u:
						goto end_IL_00d3;
					case 5u:
						result = _003CModule_003E.smethod_5<string>(616468120);
						return result;
					}
					goto IL_0110;
					continue;
					end_IL_00d3:
					break;
				}
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_0166:
					int num9 = -503351448;
					while (true)
					{
						uint num;
						switch ((num = (uint)(num9 ^ -231462700)) % 3)
						{
						case 1u:
							goto IL_0134;
						default:
							goto end_IL_0148;
						case 2u:
							break;
						case 0u:
							goto end_IL_0148;
						}
						goto IL_0166;
						IL_0134:
						enumerator.Dispose();
						num9 = ((int)num * -1384909296) ^ 0x2F0AB383;
						continue;
						end_IL_0148:
						break;
					}
					break;
				}
			}
		}
		string text2 = text;
		FileAttributes? fileAttributes = default;
		while (true)
		{
			int num10;
			int num11;
			if (text2 == null)
			{
				num10 = -1787750167;
				num11 = -1787750167;
			}
			else
			{
				num10 = -1663243008;
				num11 = -1663243008;
			}
			while (true)
			{
				uint num;
				switch ((num = (uint)(num10 ^ -231462700)) % 8)
				{
				case 7u:
					text2 = Path.GetDirectoryName(text2);
					num10 = -968040884;
					continue;
				case 6u:
					num10 = -1663243008;
					continue;
				case 4u:
				{
					fileAttributes = _attributes(text2);
					int num14;
					if (!fileAttributes.HasValue)
					{
						num10 = -939248165;
						num14 = -939248165;
					}
					else
					{
						num10 = -307635209;
						num14 = -307635209;
					}
					continue;
				}
				case 3u:
				{
					FileAttributes valueOrDefault = fileAttributes.GetValueOrDefault();
					int num12;
					int num13;
					if (valueOrDefault.HasFlag(FileAttributes.ReparsePoint))
					{
						num12 = 1141046268;
						num13 = 1141046268;
					}
					else
					{
						num12 = 230955873;
						num13 = 230955873;
					}
					num10 = num12 ^ (int)(num * 843278078);
					continue;
				}
				case 0u:
					break;
				default:
					return result;
				case 2u:
					return _003CModule_003E.smethod_2<string>(-735692571);
				case 5u:
					return null;
				}
				break;
			}
		}
	}

	public static string Norm(string p)
	{
		return Path.TrimEndingDirectorySeparator(Path.GetFullPath(p));
	}

	private static bool Same(string a, string b)
	{
		return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
	}

	private static bool Under(string child, string parent)
	{
		return child.StartsWith(parent + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
	}

	private static FileAttributes? RealAttributes(string p)
	{
		try
		{
			if (File.Exists(p))
			{
				goto IL_0061;
			}
			FileAttributes? fileAttributes = default;
			while (true)
			{
				int num = 14104731;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x68111565)) % 4)
					{
					case 2u:
						break;
					case 1u:
						fileAttributes = null;
						num = ((int)num2 * -1086903660) ^ -1644117955;
						continue;
					case 3u:
						goto end_IL_0036;
					default:
						goto end_IL_0057;
					}
					if (!Directory.Exists(p))
					{
						num = (int)((num2 * 1193104317) ^ 0x3B68D39E);
						continue;
					}
					goto IL_0061;
					continue;
					end_IL_0036:
					break;
				}
				continue;
				end_IL_0057:
				break;
			}
			FileAttributes? result = fileAttributes;
			goto IL_006c;
			IL_006c:
			return result;
			IL_0061:
			result = File.GetAttributes(p);
			goto IL_006c;
		}
		catch
		{
			return FileAttributes.ReparsePoint;
		}
	}
}
