using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace PanelLoop.Core.Cloud;

public static class CloudHttp
{
	private static readonly HashSet<string> Pins = new HashSet<string>(StringComparer.Ordinal)
	{
		_003CModule_003E.smethod_2<string>(-463825005),
		_003CModule_003E.smethod_2<string>(-248486833),
		_003CModule_003E.smethod_4<string>(781639153),
		_003CModule_003E.smethod_2<string>(-1070565177),
		_003CModule_003E.smethod_2<string>(665879299)
	};

	public const string Refused = "Something on this PC is reading Panel Loop's connection (an antivirus' HTTPS scanning, or a proxy), so Panel Loop didn't send anything. Turn it off for Panel Loop, then try again.";

	private static long _refusedAt = -4611686018427387904L;

	public static bool JustRefused => Environment.TickCount64 - Interlocked.Read(in _refusedAt) < 30000L;

	public static HttpMessageHandler Handler()
	{
		return new SocketsHttpHandler
		{
			AllowAutoRedirect = false,
			UseCookies = false,
			SslOptions = new SslClientAuthenticationOptions
			{
				RemoteCertificateValidationCallback = Check
			}
		};
	}

	internal static bool Check(object sender, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors errors)
	{
		if (errors != SslPolicyErrors.None)
		{
			goto IL_0044;
		}
		while (true)
		{
			int num = -1008896676;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1857954980)) % 3)
				{
				case 1u:
					break;
				case 0u:
					goto end_IL_0015;
				default:
					goto end_IL_0032;
				}
				if (chain != null)
				{
					num = ((int)num2 * -549566060) ^ 0x56506B78;
					continue;
				}
				goto IL_0044;
				continue;
				end_IL_0015:
				break;
			}
			continue;
			end_IL_0032:
			break;
		}
		int num3 = (Pinned(chain) ? 1 : 0);
		if (num3 == 0)
		{
			goto IL_0045;
		}
		goto IL_0055;
		IL_0044:
		num3 = 0;
		goto IL_0045;
		IL_0045:
		Interlocked.Exchange(ref _refusedAt, Environment.TickCount64);
		goto IL_0055;
		IL_0055:
		return (byte)num3 != 0;
	}

	internal static bool Pinned(X509Chain chain)
	{
		X509ChainElementEnumerator enumerator = chain.ChainElements.GetEnumerator();
		try
		{
			while (true)
			{
				IL_0089:
				int num;
				int num2;
				if (enumerator.MoveNext())
				{
					num = -549903177;
					num2 = -549903177;
				}
				else
				{
					num = -82526982;
					num2 = -82526982;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ -760830401)) % 5)
					{
					case 4u:
						num = -549903177;
						continue;
					case 3u:
					{
						X509ChainElement current = enumerator.Current;
						int num4;
						if (!Pins.Contains(Spki(current.Certificate)))
						{
							num = -1277781819;
							num4 = -1277781819;
						}
						else
						{
							num = -614401116;
							num4 = -614401116;
						}
						continue;
					}
					default:
						goto end_IL_0058;
					case 1u:
						break;
					case 0u:
						return true;
					case 2u:
						goto end_IL_0058;
					}
					goto IL_0089;
					continue;
					end_IL_0058:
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
					IL_00d1:
					int num5 = -3217386;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num5 ^ -760830401)) % 3)
						{
						case 1u:
							goto IL_00a1;
						default:
							goto end_IL_00b4;
						case 0u:
							break;
						case 2u:
							goto end_IL_00b4;
						}
						goto IL_00d1;
						IL_00a1:
						((IDisposable)enumerator).Dispose();
						num5 = (int)(num3 * 1521291758) ^ -371711540;
						continue;
						end_IL_00b4:
						break;
					}
					break;
				}
			}
		}
		return false;
	}

	internal static string Spki(X509Certificate2 c)
	{
		return Convert.ToBase64String(SHA256.HashData(c.PublicKey.ExportSubjectPublicKeyInfo()));
	}
}
