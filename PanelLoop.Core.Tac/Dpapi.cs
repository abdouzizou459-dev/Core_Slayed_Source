using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace PanelLoop.Core.Tac;

internal static class Dpapi
{
	private struct Blob
	{
		public int Size;

		public nint Data;
	}

	private const int UiForbidden = 1;

	[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool CryptProtectData(ref Blob input, string? description, nint entropy, nint reserved, nint prompt, int flags, out Blob output);

	[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool CryptUnprotectData(ref Blob input, nint description, nint entropy, nint reserved, nint prompt, int flags, out Blob output);

	[DllImport("kernel32.dll")]
	private static extern nint LocalFree(nint p);

	public static byte[] Protect(byte[] data)
	{
		return Run(data, protect: true);
	}

	public static byte[] Unprotect(byte[] data)
	{
		return Run(data, protect: false);
	}

	private static byte[] Run(byte[] data, bool protect)
	{
		GCHandle gCHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			Blob blob = new Blob
			{
				Size = data.Length,
				Data = gCHandle.AddrOfPinnedObject()
			};
			Blob input = default;
			Blob output = default;
			while (true)
			{
				int num = -1747975002;
				while (true)
				{
					bool flag;
					uint num2;
					switch ((num2 = (uint)(num ^ -340097795)) % 5)
					{
					case 4u:
						input = blob;
						if (!protect)
						{
							num = ((int)num2 * -882775866) ^ 0x306FAB04;
							continue;
						}
						flag = CryptProtectData(ref input, null, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 1, out output);
						goto IL_0059;
					case 0u:
						flag = CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 1, out output);
						goto IL_0059;
					case 3u:
						break;
					case 2u:
						throw new CryptographicException(Marshal.GetLastWin32Error());
					default:
						{
							try
							{
								byte[] array = new byte[output.Size];
								while (true)
								{
									int num3 = -1625402600;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -340097795)) % 3)
										{
										case 1u:
											goto IL_00ca;
										case 2u:
											break;
										default:
											return array;
										}
										break;
										IL_00ca:
										Marshal.Copy(output.Data, array, 0, output.Size);
										num3 = (int)(num2 * 1729118165) ^ -187666871;
									}
								}
							}
							finally
							{
								LocalFree(output.Data);
							}
						}
						IL_0059:
						if (!flag)
						{
							num = -46772783;
							continue;
						}
						goto default;
					}
					break;
				}
			}
		}
		finally
		{
			gCHandle.Free();
		}
	}
}
