using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace PanelLoop.Core.Tac;

public static class TacRights
{
	private const uint QueryLimitedInformation = 4096u;

	private const uint TokenQuery = 8u;

	private const int TokenElevation = 20;

	public static bool? IsElevated(int pid)
	{
		nint num = OpenProcess(4096u, inherit: false, (uint)pid);
		if (num == IntPtr.Zero)
		{
			uint num2 = 1615802110u;
			return null;
		}
		bool? flag = default;
		try
		{
			if (!OpenProcessToken(num, 8u, out var token))
			{
				while (true)
				{
					int num3 = -1537747340;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ -619789463)) % 5)
						{
						case 2u:
							flag = flag;
							num3 = ((int)num2 * -1577591273) ^ -421959205;
							continue;
						case 1u:
							flag = null;
							num3 = ((int)num2 * -271395367) ^ -840651303;
							continue;
						case 0u:
							break;
						default:
							goto end_IL_0082;
						case 3u:
							goto end_IL_0027;
						}
						break;
					}
					continue;
					end_IL_0082:
					break;
				}
			}
			try
			{
				bool? flag3;
				if (!GetTokenInformation(token, 20, out var value, 4, out var _))
				{
					bool? flag2 = default;
					while (true)
					{
						int num4 = -1532290299;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num4 ^ -619789463)) % 3)
							{
							case 1u:
								flag2 = null;
								num4 = (int)(num2 * 1716177859) ^ -907858396;
								continue;
							case 2u:
								break;
							default:
								goto end_IL_00cf;
							}
							break;
						}
						continue;
						end_IL_00cf:
						break;
					}
					flag3 = flag2;
				}
				else
				{
					flag3 = value != 0;
				}
				flag = flag3;
			}
			finally
			{
				CloseHandle(token);
			}
			end_IL_0027:;
		}
		finally
		{
			CloseHandle(num);
		}
		return flag;
	}

	public static bool MayMessage(int pid)
	{
		return MayMessage(Environment.IsPrivilegedProcess, IsElevated(pid));
	}

	internal static bool MayMessage(bool selfElevated, bool? otherElevated)
	{
		if (!selfElevated)
		{
			return otherElevated != true;
		}
		return true;
	}

	public static bool AnyWithout(string processName)
	{
		bool flag = false;
		Process[] processesByName = Process.GetProcessesByName(processName);
		int num = 0;
		while (true)
		{
			uint num3;
			if (num < processesByName.Length)
			{
				Process process = processesByName[num];
				Process process2 = process;
				try
				{
					flag |= IsElevated(process.Id) == false;
				}
				catch
				{
				}
				finally
				{
					if (process2 != null)
					{
						while (true)
						{
							IL_0078:
							int num2 = -1908723103;
							while (true)
							{
								switch ((num3 = (uint)(num2 ^ -587084504)) % 3)
								{
								case 1u:
									goto IL_0045;
								default:
									goto end_IL_005a;
								case 0u:
									break;
								case 2u:
									goto end_IL_005a;
								}
								goto IL_0078;
								IL_0045:
								((IDisposable)process2).Dispose();
								num2 = ((int)num3 * -1772754471) ^ 0x1BA0E092;
								continue;
								end_IL_005a:
								break;
							}
							break;
						}
					}
				}
				num++;
				goto IL_00a3;
			}
			int num4 = -1399945524;
			goto IL_0085;
			IL_0085:
			switch ((num3 = (uint)(num4 ^ -587084504)) % 3)
			{
			case 2u:
				continue;
			case 0u:
				goto IL_00a3;
			}
			return flag;
			IL_00a3:
			num4 = -1970345373;
			goto IL_0085;
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint OpenProcess(uint access, bool inherit, uint pid);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(nint process, uint access, out nint token);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool GetTokenInformation(nint token, int kind, out uint value, int size, out int needed);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(nint handle);
}
