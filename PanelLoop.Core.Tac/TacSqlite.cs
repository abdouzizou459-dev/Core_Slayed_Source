using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace PanelLoop.Core.Tac;

internal static class TacSqlite
{
	public sealed class Statement
	{
		public string Sql { get; }

		public int MinimumChanges { get; }

		public string[] Values { get; }

		public Statement(string sql, int minimumChanges, params string[] values)
		{
			while (true)
			{
				int num = -1651823405;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -593738563)) % 4)
					{
					case 2u:
						Sql = sql;
						num = ((int)num2 * -495092176) ^ 0x6ADB5C04;
						continue;
					case 1u:
						MinimumChanges = minimumChanges;
						num = (int)((num2 * 1543492101) ^ 0x4CCE9127);
						continue;
					case 0u:
						break;
					default:
						Values = values;
						return;
					}
					break;
				}
			}
		}
	}

	private const int Ok = 0;

	private const int Busy = 5;

	private const int Locked = 6;

	private const int Row = 100;

	private const int Done = 101;

	private static readonly nint Transient = new IntPtr(-1);

	private static string? _loadedFrom;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint LoadLibrary(string path);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_open([MarshalAs(UnmanagedType.LPUTF8Str)] string filename, out nint db);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_prepare_v2(nint db, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql, int nByte, out nint stmt, out nint tail);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_step(nint stmt);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_column_count(nint stmt);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint sqlite3_column_text(nint stmt, int col);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_finalize(nint stmt);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_close(nint db);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint sqlite3_errmsg(nint db);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_busy_timeout(nint db, int milliseconds);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_changes(nint db);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_bind_text(nint stmt, int index, byte[] value, int n, nint destructor);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint sqlite3_backup_init(nint destinationDb, [MarshalAs(UnmanagedType.LPUTF8Str)] string destinationName, nint sourceDb, [MarshalAs(UnmanagedType.LPUTF8Str)] string sourceName);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_backup_step(nint backup, int pageCount);

	[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int sqlite3_backup_finish(nint backup);

	public static void EnsureLoaded(string dllPath)
	{
		if (_loadedFrom != null)
		{
			goto IL_003f;
		}
		goto IL_00a4;
		IL_003f:
		int num = -1475126051;
		goto IL_0066;
		IL_0066:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			switch ((uint)(num ^ -1486117807) % 8u)
			{
			case 7u:
				break;
			case 5u:
				goto end_IL_0066;
			case 3u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1984551034));
				num = -90642929;
				continue;
			case 2u:
				goto IL_00a4;
			case 0u:
				throw new FileNotFoundException(_003CModule_003E.smethod_4<string>(-1574417277), dllPath);
			default:
				_loadedFrom = dllPath;
				return;
			case 6u:
				defaultInterpolatedStringHandler.AppendFormatted(Marshal.GetLastWin32Error());
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-431523356));
				throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
			case 4u:
				return;
			}
			int num2;
			if (LoadLibrary(dllPath) == IntPtr.Zero)
			{
				num = -1488331614;
				num2 = -1488331614;
			}
			else
			{
				num = -254141560;
				num2 = -254141560;
			}
			continue;
			end_IL_0066:
			break;
		}
		goto IL_003f;
		IL_00a4:
		int num3;
		if (File.Exists(dllPath))
		{
			num = -215357650;
			num3 = -215357650;
		}
		else
		{
			num = -1056238191;
			num3 = -1056238191;
		}
		goto IL_0066;
	}

	public static string? Scalar(string dbPath, string sql, params string[] values)
	{
		nint db = Open(dbPath);
		try
		{
			nint stmt = Prepare(db, sql, values);
			try
			{
				if (sqlite3_step(stmt) == 100)
				{
					while (true)
					{
						int num = 207472050;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x216A5372)) % 3)
							{
							case 1u:
								break;
							case 2u:
								goto end_IL_0032;
							default:
								goto end_IL_004f;
							}
							if (sqlite3_column_count(stmt) <= 0)
							{
								num = ((int)num2 * -1229627708) ^ 0x672653E2;
								continue;
							}
							goto IL_0056;
							continue;
							end_IL_0032:
							break;
						}
						continue;
						end_IL_004f:
						break;
					}
				}
				object result = null;
				goto IL_0065;
				IL_0056:
				result = Marshal.PtrToStringUTF8(sqlite3_column_text(stmt, 0));
				goto IL_0065;
				IL_0065:
				return (string?)result;
			}
			finally
			{
				sqlite3_finalize(stmt);
			}
		}
		finally
		{
			sqlite3_close(db);
		}
	}

	public static void ExecuteTransaction(string dbPath, params Statement[] statements)
	{
		nint db = Open(dbPath);
		bool flag = false;
		try
		{
			Execute(db, _003CModule_003E.smethod_5<string>(552351553));
			flag = true;
			Statement statement = default;
			int num3 = default;
			Statement[] array = default;
			while (true)
			{
				int num = 374598891;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4EC68E4E)) % 9)
					{
					case 8u:
					{
						int num5;
						int num6;
						if (Execute(db, statement.Sql, statement.Values) >= statement.MinimumChanges)
						{
							num5 = -356987083;
							num6 = -356987083;
						}
						else
						{
							num5 = -1116966984;
							num6 = -1116966984;
						}
						num = num5 ^ (int)(num2 * 576460186);
						continue;
					}
					case 6u:
						num3 = 0;
						num = ((int)num2 * -1103677815) ^ -1602361266;
						continue;
					case 5u:
						array = statements;
						num = (int)(num2 * 1898470269) ^ -283336097;
						continue;
					case 4u:
						num3++;
						num = 282477006;
						continue;
					case 2u:
						statement = array[num3];
						num = 1914886197;
						continue;
					case 1u:
					{
						int num4;
						if (num3 < array.Length)
						{
							num = 890390983;
							num4 = 890390983;
						}
						else
						{
							num = 1842991147;
							num4 = 1842991147;
						}
						continue;
					}
					case 3u:
						break;
					case 7u:
						throw new InvalidOperationException(_003CModule_003E.smethod_5<string>(1577763072));
					default:
						Execute(db, _003CModule_003E.smethod_2<string>(-1034575229));
						flag = false;
						return;
					}
					break;
				}
			}
		}
		catch
		{
			if (flag)
			{
				try
				{
					Execute(db, _003CModule_003E.smethod_6<string>(-1747278999));
				}
				catch
				{
				}
			}
			throw;
		}
		finally
		{
			sqlite3_close(db);
		}
	}

	public static void VerifyWriteLockAvailable(string dbPath)
	{
		nint db = Open(dbPath);
		try
		{
			Execute(db, _003CModule_003E.smethod_3<string>(-1251073960));
			Execute(db, _003CModule_003E.smethod_4<string>(2057045078));
		}
		finally
		{
			sqlite3_close(db);
		}
	}

	public static void BackupDatabase(string sourcePath, string destinationPath)
	{
		if (File.Exists(destinationPath))
		{
			uint num = 241588096u;
			throw new IOException(_003CModule_003E.smethod_5<string>(932111231) + destinationPath);
		}
		nint num2 = Open(sourcePath);
		nint num3 = IntPtr.Zero;
		nint num4 = IntPtr.Zero;
		try
		{
			num3 = Open(destinationPath);
			num4 = sqlite3_backup_init(num3, _003CModule_003E.smethod_4<string>(1599963724), num2, _003CModule_003E.smethod_5<string>(1771084292));
			if (num4 == IntPtr.Zero)
			{
				goto IL_010e;
			}
			goto IL_023c;
			IL_010e:
			int num5 = 1189113040;
			goto IL_01d9;
			IL_01d9:
			int num7 = default;
			int num6 = default;
			bool flag = default;
			while (true)
			{
				uint num;
				switch ((num = (uint)(num5 ^ 0x1C421F26)) % 20)
				{
				case 19u:
					num5 = ((int)num * -1066019739) ^ -1204967492;
					continue;
				case 17u:
				{
					int num10;
					int num11;
					if (++num7 <= 200)
					{
						num10 = 1364593059;
						num11 = 1364593059;
					}
					else
					{
						num10 = 2016860731;
						num11 = 2016860731;
					}
					num5 = num10 ^ ((int)num * -1343787709);
					continue;
				}
				case 16u:
					num5 = ((int)num * -447486588) ^ 0x57649FFA;
					continue;
				case 15u:
				{
					int num12;
					int num13;
					if (num6 == 0)
					{
						num12 = 2130253325;
						num13 = 2130253325;
					}
					else
					{
						num12 = 1515581787;
						num13 = 1515581787;
					}
					num5 = num12 ^ (int)(num * 1326763900);
					continue;
				}
				case 13u:
					break;
				case 12u:
					goto end_IL_01d9;
				case 9u:
					flag = true;
					num5 = (int)(num * 1600848500) ^ -356503379;
					continue;
				case 8u:
				{
					int num8;
					int num9;
					if (num6 == 101)
					{
						num8 = -527809794;
						num9 = -527809794;
					}
					else
					{
						num8 = -1934089507;
						num9 = -1934089507;
					}
					num5 = num8 ^ ((int)num * -1312905388);
					continue;
				}
				case 6u:
					Thread.Sleep(50);
					num5 = 1031163702;
					continue;
				case 4u:
					goto IL_0167;
				case 3u:
					num7 = 0;
					num5 = (int)((num * 595103897) ^ 0x5B0BD89D);
					continue;
				case 2u:
					flag = false;
					num5 = 1879616807;
					continue;
				case 1u:
					goto IL_01aa;
				case 0u:
					num6 = sqlite3_backup_step(num4, 128);
					num5 = 948205446;
					continue;
				default:
					goto end_IL_0038;
				case 10u:
					goto IL_023c;
				case 5u:
					throw new InvalidOperationException(_003CModule_003E.smethod_2<string>(1400897207) + Error(num3));
				case 11u:
					throw new InvalidOperationException(_003CModule_003E.smethod_3<string>(-639077501));
				case 14u:
					throw new InvalidOperationException(_003CModule_003E.smethod_3<string>(-1119597556));
				case 18u:
					throw new InvalidOperationException(_003CModule_003E.smethod_6<string>(1482745445) + Error(num3));
				case 7u:
					goto end_IL_0038;
				}
				int num14;
				if ((uint)(num6 - 5) <= 1u)
				{
					num5 = 647883495;
					num14 = 647883495;
				}
				else
				{
					num5 = 1756899316;
					num14 = 1756899316;
				}
				continue;
				IL_01aa:
				int num15;
				if (flag)
				{
					num5 = 1100335163;
					num15 = 1100335163;
				}
				else
				{
					num5 = 1974760947;
					num15 = 1974760947;
				}
				continue;
				IL_0167:
				int num16 = sqlite3_backup_finish(num4);
				num4 = IntPtr.Zero;
				int num17;
				if (num16 != 0)
				{
					num5 = 128741033;
					num17 = 128741033;
				}
				else
				{
					num5 = 1140303033;
					num17 = 1140303033;
				}
				continue;
				end_IL_01d9:
				break;
			}
			goto IL_010e;
			IL_023c:
			num7 = 0;
			num5 = 2023950266;
			goto IL_01d9;
			end_IL_0038:;
		}
		finally
		{
			if (num4 != IntPtr.Zero)
			{
				goto IL_02e5;
			}
			goto IL_031c;
			IL_02e5:
			int num18 = 1865414034;
			goto IL_02ea;
			IL_02ea:
			while (true)
			{
				uint num;
				switch ((num = (uint)(num18 ^ 0x1C421F26)) % 5)
				{
				case 3u:
					sqlite3_backup_finish(num4);
					num18 = (int)(num * 896259871) ^ -367464046;
					continue;
				case 1u:
					sqlite3_close(num3);
					num18 = (int)((num * 2128859560) ^ 0x9C6BAC2);
					continue;
				case 0u:
					break;
				case 4u:
					goto IL_031c;
				default:
					sqlite3_close(num2);
					goto end_IL_02a0;
				}
				break;
			}
			goto IL_02e5;
			IL_031c:
			int num19;
			if (num3 == IntPtr.Zero)
			{
				num18 = 1870231426;
				num19 = 1870231426;
			}
			else
			{
				num18 = 95065902;
				num19 = 95065902;
			}
			goto IL_02ea;
			end_IL_02a0:;
		}
		if (!string.Equals(Scalar(destinationPath, _003CModule_003E.smethod_4<string>(-622765026)), _003CModule_003E.smethod_4<string>(1442705606), StringComparison.OrdinalIgnoreCase))
		{
			uint num = 446350801u;
			throw new InvalidOperationException(_003CModule_003E.smethod_2<string>(-2010466553));
		}
	}

	private static nint Open(string dbPath)
	{
		if (sqlite3_open(dbPath, out var db) != 0)
		{
			string text = default;
			while (true)
			{
				int num = -1289153482;
				while (true)
				{
					uint num2;
					string text2;
					switch ((num2 = (uint)(num ^ -856608913)) % 7)
					{
					case 5u:
					{
						int num3;
						int num4;
						if (db == IntPtr.Zero)
						{
							num3 = -2036104143;
							num4 = -2036104143;
						}
						else
						{
							num3 = -1567329428;
							num4 = -1567329428;
						}
						num = num3 ^ (int)(num2 * 1693586637);
						continue;
					}
					case 2u:
						if (db != IntPtr.Zero)
						{
							num = ((int)num2 * -1965677696) ^ -949395516;
							continue;
						}
						text2 = _003CModule_003E.smethod_2<string>(-913652782);
						goto IL_005c;
					case 1u:
						text2 = Error(db);
						goto IL_005c;
					case 0u:
						sqlite3_close(db);
						num = ((int)num2 * -1879145478) ^ -1060104224;
						continue;
					case 4u:
						break;
					case 3u:
						throw new InvalidOperationException(_003CModule_003E.smethod_5<string>(-738952129) + dbPath + _003CModule_003E.smethod_5<string>(1379730799) + text);
					default:
						goto end_IL_00ad;
						IL_005c:
						text = text2;
						num = -52370562;
						continue;
					}
					break;
				}
				continue;
				end_IL_00ad:
				break;
			}
		}
		sqlite3_busy_timeout(db, 5000);
		return db;
	}

	private static int Execute(nint db, string sql, params string[] values)
	{
		nint stmt = Prepare(db, sql, values);
		int result = default;
		try
		{
			int num = sqlite3_step(stmt);
			while (true)
			{
				IL_00a5:
				int num2;
				int num3;
				if (num != 100)
				{
					num2 = 601357509;
					num3 = 601357509;
				}
				else
				{
					num2 = 1346942764;
					num3 = 1346942764;
				}
				while (true)
				{
					uint num4;
					switch ((num4 = (uint)(num2 ^ 0x4CEDA78B)) % 7)
					{
					case 5u:
						result = sqlite3_changes(db);
						num2 = 188701707;
						continue;
					case 4u:
					{
						int num5;
						int num6;
						if (num == 101)
						{
							num5 = -1940055981;
							num6 = -1940055981;
						}
						else
						{
							num5 = -31014861;
							num6 = -31014861;
						}
						num2 = num5 ^ ((int)num4 * -1878469980);
						continue;
					}
					case 3u:
						num2 = 1346942764;
						continue;
					case 1u:
						num = sqlite3_step(stmt);
						num2 = 900233789;
						continue;
					default:
						goto end_IL_0069;
					case 2u:
						break;
					case 0u:
						throw new InvalidOperationException(_003CModule_003E.smethod_3<string>(124748003) + Error(db));
					case 6u:
						goto end_IL_0069;
					}
					goto IL_00a5;
					continue;
					end_IL_0069:
					break;
				}
				break;
			}
		}
		finally
		{
			sqlite3_finalize(stmt);
		}
		return result;
	}

	private static nint Prepare(nint db, string sql, string[] values)
	{
		if (sqlite3_prepare_v2(db, sql, -1, out var stmt, out var tail) != 0)
		{
			uint num = 1579880149u;
			throw new InvalidOperationException(_003CModule_003E.smethod_5<string>(1125432451) + Error(db));
		}
		try
		{
			int num2 = 0;
			while (true)
			{
				IL_00fb:
				int num3 = 157919077;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num3 ^ 0x19BE55D3)) % 8)
					{
					case 7u:
						num2++;
						num3 = 1943296217;
						continue;
					case 6u:
						num3 = ((int)num * -1178407468) ^ 0x21A72461;
						continue;
					case 4u:
						tail = stmt;
						num3 = ((int)num * -48301034) ^ -948520734;
						continue;
					case 3u:
					{
						byte[] bytes = Encoding.UTF8.GetBytes(values[num2] ?? "");
						int num5;
						if (sqlite3_bind_text(stmt, num2 + 1, bytes, bytes.Length, Transient) != 0)
						{
							num3 = 2009208291;
							num5 = 2009208291;
						}
						else
						{
							num3 = 708191172;
							num5 = 708191172;
						}
						continue;
					}
					case 2u:
					{
						int num4;
						if (num2 < values.Length)
						{
							num3 = 1798224928;
							num4 = 1798224928;
						}
						else
						{
							num3 = 1127181351;
							num4 = 1127181351;
						}
						continue;
					}
					default:
						goto end_IL_00c9;
					case 5u:
						break;
					case 0u:
						throw new InvalidOperationException(_003CModule_003E.smethod_4<string>(1237493504) + Error(db));
					case 1u:
						goto end_IL_00c9;
					}
					goto IL_00fb;
					continue;
					end_IL_00c9:
					break;
				}
				break;
			}
		}
		catch
		{
			sqlite3_finalize(stmt);
			throw;
		}
		return tail;
	}

	private static string Error(nint db)
	{
		return Marshal.PtrToStringUTF8(sqlite3_errmsg(db)) ?? _003CModule_003E.smethod_3<string>(-441862895);
	}
}
