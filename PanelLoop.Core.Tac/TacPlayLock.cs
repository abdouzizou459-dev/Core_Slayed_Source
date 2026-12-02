using System;
using System.IO;
using System.Threading;

namespace PanelLoop.Core.Tac;

public static class TacPlayLock
{
	private sealed class Held : IDisposable
	{
		private Mutex? _m;

		public Held(Mutex m)
		{
			_m = m;
		}

		public void Dispose()
		{
			if (_m == null)
			{
				uint num = 785133758u;
				return;
			}
			try
			{
				_m.ReleaseMutex();
			}
			catch (ApplicationException)
			{
			}
			_m.Dispose();
			while (true)
			{
				int num2 = -1118429904;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num2 ^ -743017506)) % 3)
					{
					case 1u:
						goto IL_002d;
					default:
						return;
					case 2u:
						break;
					case 0u:
						return;
					}
					break;
					IL_002d:
					_m = null;
					num2 = ((int)num * -1727710202) ^ 0x4DACDC6D;
				}
			}
		}
	}

	private const string Name = "Local\\TacPanelLoop2.PlaySetup";

	private static string Marker => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_6<string>(-214654431), _003CModule_003E.smethod_4<string>(-453830982));

	public static IDisposable? TryHold(TimeSpan wait)
	{
		Mutex mutex = new Mutex(initiallyOwned: false, _003CModule_003E.smethod_2<string>(1745669574));
		try
		{
			if (mutex.WaitOne(wait))
			{
				return new Held(mutex);
			}
		}
		catch (AbandonedMutexException)
		{
			return new Held(mutex);
		}
		mutex.Dispose();
		return null;
	}

	public static void MarkPrepared()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(Marker));
			File.WriteAllText(Marker, DateTime.UtcNow.Ticks.ToString());
		}
		catch
		{
		}
	}

	public static bool PreparedSince(DateTime utc)
	{
		return PreparedSince(utc, LastPrepared());
	}

	public static bool PreparedSince(DateTime utc, DateTime? lastPrepared)
	{
		if (lastPrepared.HasValue)
		{
			DateTime valueOrDefault = default;
			while (true)
			{
				int num = -840375119;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -829512618)) % 4)
					{
					case 3u:
						valueOrDefault = lastPrepared.GetValueOrDefault();
						num = (int)((num2 * 665540909) ^ 0x37D9E1FB);
						continue;
					case 0u:
						break;
					case 2u:
						return valueOrDefault > utc;
					default:
						goto end_IL_0041;
					}
					break;
				}
				continue;
				end_IL_0041:
				break;
			}
		}
		return false;
	}

	private static DateTime? LastPrepared()
	{
		DateTime? dateTime2 = default;
		try
		{
			DateTime? dateTime;
			if (long.TryParse(File.ReadAllText(Marker).Trim(), out var result))
			{
				dateTime = new DateTime(result, DateTimeKind.Utc);
				goto IL_002f;
			}
			goto IL_0052;
			IL_0052:
			int num = -1657493069;
			goto IL_0035;
			IL_002f:
			dateTime2 = dateTime;
			num = -1256316409;
			goto IL_0035;
			IL_0035:
			uint num2;
			switch ((num2 = (uint)(num ^ -677110838)) % 3)
			{
			case 1u:
				break;
			default:
				goto end_IL_0000;
			case 2u:
				goto IL_0052;
			case 0u:
				goto end_IL_0000;
			}
			dateTime2 = null;
			dateTime = dateTime2;
			goto IL_002f;
			end_IL_0000:;
		}
		catch
		{
			DateTime? dateTime3 = null;
			while (true)
			{
				IL_0092:
				int num3 = -537237820;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -677110838)) % 3)
					{
					case 1u:
						goto IL_0066;
					default:
						goto end_IL_0075;
					case 0u:
						break;
					case 2u:
						goto end_IL_0075;
					}
					goto IL_0092;
					IL_0066:
					dateTime2 = dateTime3;
					num3 = ((int)num2 * -832819079) ^ 0x37EF806D;
					continue;
					end_IL_0075:
					break;
				}
				break;
			}
		}
		return dateTime2;
	}
}
