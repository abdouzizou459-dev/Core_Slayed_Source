using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace PanelLoop.Core.Tac;

public static class TacLog
{
	private static readonly object Gate = new object();

	private const long MaxBytes = 2097152L;

	internal static string? PathOverride;

	private const string Mark = "~";

	public static string FilePath => PathOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_6<string>(960904069), _003CModule_003E.smethod_6<string>(829849842));

	public static void Write(string message)
	{
		try
		{
			object gate = Gate;
			bool lockTaken = false;
			try
			{
				Monitor.Enter(gate, ref lockTaken);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
				FileInfo fileInfo = default;
				string line = default;
				while (true)
				{
					int num = 1108156949;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x1FDE54CA)) % 13)
						{
						case 12u:
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
							num = 1565562081;
							continue;
						case 11u:
							fileInfo = new FileInfo(FilePath);
							num = ((int)num2 * -1203062023) ^ 0x364F934E;
							continue;
						case 10u:
						{
							int num5;
							int num6;
							if (fileInfo.Length > 2097152L)
							{
								num5 = 1917767411;
								num6 = 1917767411;
							}
							else
							{
								num5 = 1624991247;
								num6 = 1624991247;
							}
							num = num5 ^ ((int)num2 * -1269839770);
							continue;
						}
						case 9u:
							Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
							num = (int)((num2 * 366918676) ^ 0x22E1025);
							continue;
						case 8u:
						{
							int num3;
							int num4;
							if (fileInfo.Exists)
							{
								num3 = 2000550810;
								num4 = 2000550810;
							}
							else
							{
								num3 = 1295733650;
								num4 = 1295733650;
							}
							num = num3 ^ ((int)num2 * -2080327399);
							continue;
						}
						case 7u:
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1908627633));
							defaultInterpolatedStringHandler.AppendFormatted(message);
							num = 1517315955;
							continue;
						case 5u:
							defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_2<string>(-430194548));
							num = 772996480;
							continue;
						case 4u:
							File.Move(FilePath, Path.ChangeExtension(FilePath, _003CModule_003E.smethod_5<string>(1322496994)), overwrite: true);
							num = 221994181;
							continue;
						case 3u:
							File.AppendAllText(FilePath, line + Environment.NewLine);
							num = ((int)num2 * -2127716224) ^ -1018570341;
							continue;
						case 1u:
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(611033164));
							num = 1929898727;
							continue;
						case 0u:
							line = defaultInterpolatedStringHandler.ToStringAndClear();
							line = Scramble(line);
							num = ((int)num2 * -1133953369) ^ -1757472378;
							continue;
						default:
							return;
						case 2u:
							break;
						case 6u:
							return;
						}
						break;
					}
				}
			}
			finally
			{
				if (lockTaken)
				{
					while (true)
					{
						IL_0216:
						int num7 = 120241958;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num7 ^ 0x1FDE54CA)) % 3)
							{
							case 1u:
								goto IL_01e4;
							default:
								goto end_IL_01f8;
							case 0u:
								break;
							case 2u:
								goto end_IL_01f8;
							}
							goto IL_0216;
							IL_01e4:
							Monitor.Exit(gate);
							num7 = ((int)num2 * -790218319) ^ 0x6FD1B7E3;
							continue;
							end_IL_01f8:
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
	}

	private static byte[] Key()
	{
		return SHA256.HashData(Encoding.UTF8.GetBytes(_003CModule_003E.smethod_3<string>(176445368) + 'L' + _003CModule_003E.smethod_4<string>(485520203) + 42 + _003CModule_003E.smethod_3<string>(808794468) + _003CModule_003E.smethod_4<string>(256979526).Length + _003CModule_003E.smethod_4<string>(978848579)));
	}

	internal static string Scramble(string line)
	{
		Aes aes = Aes.Create();
		string result = default;
		try
		{
			aes.Key = Key();
			byte[] second = default;
			while (true)
			{
				IL_00a3:
				int num = 1684509937;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2DEC24F7)) % 5)
					{
					case 4u:
						aes.GenerateIV();
						num = ((int)num2 * -836765736) ^ -155426373;
						continue;
					case 2u:
						result = _003CModule_003E.smethod_2<string>(648855803) + Convert.ToBase64String(aes.IV.Concat(second).ToArray());
						num = 980908705;
						continue;
					case 1u:
						second = aes.EncryptCbc(Encoding.UTF8.GetBytes(line), aes.IV);
						num = (int)((num2 * 968975005) ^ 0x4C750D2C);
						continue;
					default:
						goto end_IL_007e;
					case 0u:
						break;
					case 3u:
						goto end_IL_007e;
					}
					goto IL_00a3;
					continue;
					end_IL_007e:
					break;
				}
				break;
			}
		}
		finally
		{
			if (aes != null)
			{
				while (true)
				{
					IL_00e1:
					int num3 = 1794016960;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0x2DEC24F7)) % 3)
						{
						case 2u:
							goto IL_00b1;
						default:
							goto end_IL_00c4;
						case 0u:
							break;
						case 1u:
							goto end_IL_00c4;
						}
						goto IL_00e1;
						IL_00b1:
						((IDisposable)aes).Dispose();
						num3 = (int)(num2 * 278723208) ^ -1387568562;
						continue;
						end_IL_00c4:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	public static string Decode(string line)
	{
		if (!line.StartsWith(_003CModule_003E.smethod_5<string>(-1574181867), StringComparison.Ordinal))
		{
			uint num = 466084673u;
			return line;
		}
		try
		{
			byte[] array = Convert.FromBase64String(line.Substring(_003CModule_003E.smethod_2<string>(648855803).Length));
			Aes aes = Aes.Create();
			try
			{
				aes.Key = Key();
				return Encoding.UTF8.GetString(aes.DecryptCbc(array.AsSpan(16), array.AsSpan(0, 16)));
			}
			finally
			{
				if (aes != null)
				{
					while (true)
					{
						IL_00ac:
						int num2 = 1721935130;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num2 ^ 0x3D8F95D)) % 3)
							{
							case 2u:
								goto IL_007c;
							default:
								goto end_IL_008f;
							case 0u:
								break;
							case 1u:
								goto end_IL_008f;
							}
							goto IL_00ac;
							IL_007c:
							((IDisposable)aes).Dispose();
							num2 = (int)((num * 585862036) ^ 0x55329901);
							continue;
							end_IL_008f:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			return _003CModule_003E.smethod_3<string>(1638358174);
		}
	}
}
