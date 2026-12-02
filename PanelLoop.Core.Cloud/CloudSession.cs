using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using PanelLoop.Core.Licensing;

namespace PanelLoop.Core.Cloud;

internal static class CloudSession
{
	internal sealed class Session
	{
		public required string Sid { get; init; }

		public required byte[] Up { get; init; }

		public required byte[] Down { get; init; }

		public required long ExpServer { get; init; }

		public required long ServerAtOpen { get; init; }

		public required long TickAtOpen { get; init; }

		public required string? Lease { get; init; }

		public long ServerNow => ServerAtOpen + (Environment.TickCount64 - TickAtOpen) / 1000L;
	}

	private static readonly object Gate = new object();

	private static Session? _current;

	internal static readonly HttpClient Http = new HttpClient(CloudHttp.Handler())
	{
		Timeout = Timeout.InfiniteTimeSpan
	};

	private const int CloudSkew = 300;

	private const string DidntCheckOut = "Panel Loop's servers gave an answer that didn't check out, so nothing was changed.";

	internal static (Session? Session, SessionGrant? Refusal) Get(bool fresh)
	{
		object gate = Gate;
		bool lockTaken = false;
		(Session, SessionGrant) result = default;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			Session current = default;
			string leaseForCloud = default;
			while (true)
			{
				IL_0177:
				int num = -585244306;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1744083445)) % 10)
					{
					case 9u:
					{
						current = _current;
						int num9;
						int num10;
						if (current == null)
						{
							num9 = 1141651767;
							num10 = 1141651767;
						}
						else
						{
							num9 = 413488514;
							num10 = 413488514;
						}
						num = num9 ^ ((int)num2 * -571854134);
						continue;
					}
					case 8u:
						_current = null;
						num = -165034732;
						continue;
					case 7u:
					{
						leaseForCloud = TacLicense.LeaseForCloud;
						int num5;
						int num6;
						if (fresh)
						{
							num5 = -1921477227;
							num6 = -1921477227;
						}
						else
						{
							num5 = -1815843132;
							num6 = -1815843132;
						}
						num = num5 ^ (int)(num2 * 329887276);
						continue;
					}
					case 4u:
						result = (current, null);
						num = (int)((num2 * 790778120) ^ 0x5037215D);
						continue;
					case 3u:
					{
						(Session?, SessionGrant?) tuple = Open(leaseForCloud);
						Session item = tuple.Item1;
						SessionGrant item2 = tuple.Item2;
						_current = item;
						result = (item, item2);
						num = (int)(num2 * 125317646) ^ -1189203427;
						continue;
					}
					case 1u:
					{
						int num7;
						int num8;
						if (current.Lease == leaseForCloud)
						{
							num7 = 666723405;
							num8 = 666723405;
						}
						else
						{
							num7 = 1607437307;
							num8 = 1607437307;
						}
						num = num7 ^ ((int)num2 * -1912456482);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (current.ServerNow >= current.ExpServer - 120L)
						{
							num3 = -2139306407;
							num4 = -2139306407;
						}
						else
						{
							num3 = -1036316247;
							num4 = -1036316247;
						}
						num = num3 ^ ((int)num2 * -1071522188);
						continue;
					}
					default:
						goto end_IL_013c;
					case 5u:
						break;
					case 2u:
						goto end_IL_013c;
					case 6u:
						goto end_IL_013c;
					}
					goto IL_0177;
					continue;
					end_IL_013c:
					break;
				}
				break;
			}
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_01b9:
					int num11 = -1895010777;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num11 ^ -1744083445)) % 3)
						{
						case 1u:
							goto IL_0187;
						default:
							goto end_IL_019b;
						case 2u:
							break;
						case 0u:
							goto end_IL_019b;
						}
						goto IL_01b9;
						IL_0187:
						Monitor.Exit(gate);
						num11 = (int)(num2 * 1389392242) ^ -1405824048;
						continue;
						end_IL_019b:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	internal static void Drop(Session s)
	{
		object gate = Gate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			while (true)
			{
				int num = 1387798716;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x23A7EEE9)) % 4)
					{
					case 2u:
						_current = null;
						num = (int)(num2 * 242907879) ^ -258900372;
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if (_current != s)
						{
							num3 = 780954517;
							num4 = 780954517;
						}
						else
						{
							num3 = 700142204;
							num4 = 700142204;
						}
						num = num3 ^ ((int)num2 * -1011017293);
						continue;
					}
					default:
						return;
					case 0u:
						break;
					case 3u:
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
					IL_00ad:
					int num5 = 1696923812;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num5 ^ 0x23A7EEE9)) % 3)
						{
						case 2u:
							goto IL_007d;
						default:
							goto end_IL_0090;
						case 0u:
							break;
						case 1u:
							goto end_IL_0090;
						}
						goto IL_00ad;
						IL_007d:
						Monitor.Exit(gate);
						num5 = ((int)num2 * -2142187685) ^ -1086739303;
						continue;
						end_IL_0090:
						break;
					}
					break;
				}
			}
		}
	}

	private static (Session?, SessionGrant?) Open(string? lease)
	{
		ECDiffieHellman eCDiffieHellman = SessionCrypto.NewKey();
		(Session, SessionGrant) result = default;
		try
		{
			SessionOpen sessionOpen = new SessionOpen
			{
				App = _003CModule_003E.smethod_6<string>(890433089),
				Licence = _003CModule_003E.smethod_6<string>(624197376),
				Hwid = TacLicense.DeviceId,
				Lease = lease,
				Nonce = SessionCrypto.NewNonce(),
				Ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
				ClientKey = SessionCrypto.PublicKey(eCDiffieHellman)
			};
			string text = default;
			string publicKey = default;
			GrantEnvelope env = default;
			string sid = default;
			byte[] array = default;
			while (true)
			{
				IL_0168:
				int num = -1677784729;
				while (true)
				{
					long tickCount;
					SessionGrant sessionGrant;
					int num9;
					uint num2;
					switch ((num2 = (uint)(num ^ -1407098875)) % 7)
					{
					case 6u:
						sessionOpen.DeviceSig = text;
						num = (int)((num2 * 930859460) ^ 0x47228BFF);
						continue;
					case 5u:
						sessionOpen.DeviceKey = publicKey;
						num = (int)((num2 * 1095246405) ^ 0x474DBBA4);
						continue;
					case 3u:
					{
						text = DeviceKey.Sign(DeviceProof.SessionText(sessionOpen.App, sessionOpen.Hwid, sessionOpen.Nonce, sessionOpen.Ts, sessionOpen.ClientKey));
						int num7;
						int num8;
						if (text == null)
						{
							num7 = 1030034375;
							num8 = 1030034375;
						}
						else
						{
							num7 = 22513295;
							num8 = 22513295;
						}
						num = num7 ^ ((int)num2 * -665807052);
						continue;
					}
					case 2u:
						sessionOpen.Proof = SessionCrypto.Proof(BuildSeal.Secret, sessionOpen);
						num = ((int)num2 * -1971793576) ^ -917654902;
						continue;
					case 1u:
					{
						publicKey = DeviceKey.PublicKey;
						int num18;
						int num19;
						if (publicKey == null)
						{
							num18 = -270842268;
							num19 = -270842268;
						}
						else
						{
							num18 = -769969089;
							num19 = -769969089;
						}
						num = num18 ^ (int)(num2 * 1443135353);
						continue;
					}
					case 4u:
						break;
					default:
						{
							tickCount = Environment.TickCount64;
							CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(25.0));
							try
							{
								HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, CloudClient.BaseUrl + _003CModule_003E.smethod_4<string>(1790412995))
								{
									Content = JsonContent.Create(sessionOpen, null, SessionCrypto.Json)
								};
								try
								{
									HttpResponseMessage httpResponseMessage = Send(httpRequestMessage, cancellationTokenSource.Token);
									try
									{
										Ensure(httpResponseMessage);
										while (true)
										{
											IL_0212:
											int num3 = -2055839594;
											while (true)
											{
												switch ((num2 = (uint)(num3 ^ -1407098875)) % 3)
												{
												case 2u:
													goto IL_01d6;
												default:
													goto end_IL_01f4;
												case 0u:
													break;
												case 1u:
													goto end_IL_01f4;
												}
												goto IL_0212;
												IL_01d6:
												env = Read<GrantEnvelope>(httpResponseMessage, cancellationTokenSource.Token);
												num3 = (int)(num2 * 1661642847) ^ -1419633252;
												continue;
												end_IL_01f4:
												break;
											}
											break;
										}
									}
									finally
									{
										if (httpResponseMessage != null)
										{
											while (true)
											{
												IL_0257:
												int num4 = -1253007981;
												while (true)
												{
													switch ((num2 = (uint)(num4 ^ -1407098875)) % 3)
													{
													case 1u:
														goto IL_0224;
													default:
														goto end_IL_0239;
													case 2u:
														break;
													case 0u:
														goto end_IL_0239;
													}
													goto IL_0257;
													IL_0224:
													((IDisposable)httpResponseMessage).Dispose();
													num4 = ((int)num2 * -1925170421) ^ -1854866346;
													continue;
													end_IL_0239:
													break;
												}
												break;
											}
										}
									}
								}
								finally
								{
									if (httpRequestMessage != null)
									{
										while (true)
										{
											IL_0298:
											int num5 = -980571456;
											while (true)
											{
												switch ((num2 = (uint)(num5 ^ -1407098875)) % 3)
												{
												case 1u:
													goto IL_0265;
												default:
													goto end_IL_027a;
												case 2u:
													break;
												case 0u:
													goto end_IL_027a;
												}
												goto IL_0298;
												IL_0265:
												((IDisposable)httpRequestMessage).Dispose();
												num5 = (int)(num2 * 1672913724) ^ -1292411799;
												continue;
												end_IL_027a:
												break;
											}
											break;
										}
									}
								}
							}
							finally
							{
								if (cancellationTokenSource != null)
								{
									while (true)
									{
										IL_02d9:
										int num6 = -233185666;
										while (true)
										{
											switch ((num2 = (uint)(num6 ^ -1407098875)) % 3)
											{
											case 1u:
												goto IL_02a6;
											default:
												goto end_IL_02bb;
											case 2u:
												break;
											case 0u:
												goto end_IL_02bb;
											}
											goto IL_02d9;
											IL_02a6:
											((IDisposable)cancellationTokenSource).Dispose();
											num6 = ((int)num2 * -212601264) ^ -151332624;
											continue;
											end_IL_02bb:
											break;
										}
										break;
									}
								}
							}
							sessionGrant = SessionCrypto.OpenGrant(env, CloudClient.Roots, sessionOpen.Nonce, sessionOpen.Hwid, DateTime.UtcNow) ?? throw new CloudUnavailableException(_003CModule_003E.smethod_5<string>(434740715));
							if (sessionGrant.Error != null)
							{
								goto IL_03e9;
							}
							goto IL_04a3;
						}
						IL_04a3:
						sid = sessionGrant.Sid;
						num9 = -814740693;
						goto IL_0464;
						IL_0464:
						while (true)
						{
							switch ((num2 = (uint)(num9 ^ -1407098875)) % 11)
							{
							case 9u:
							{
								int num12;
								int num13;
								if (array != null)
								{
									num12 = 1255372065;
									num13 = 1255372065;
								}
								else
								{
									num12 = 588184079;
									num13 = 588184079;
								}
								num9 = num12 ^ (int)(num2 * 1155532280);
								continue;
							}
							case 8u:
							{
								(byte[] Up, byte[] Down) tuple = SessionCrypto.Derive(array, sessionOpen.Nonce);
								byte[] item = tuple.Up;
								byte[] item2 = tuple.Down;
								result = (new Session
								{
									Sid = sid,
									Up = item,
									Down = item2,
									ExpServer = sessionGrant.SessionExp,
									ServerAtOpen = sessionGrant.Now,
									TickAtOpen = tickCount,
									Lease = lease
								}, null);
								num9 = -1751504932;
								continue;
							}
							case 7u:
							{
								int num14;
								int num15;
								if (sid == null)
								{
									num14 = -493911121;
									num15 = -493911121;
								}
								else
								{
									num14 = -1547282254;
									num15 = -1547282254;
								}
								num9 = num14 ^ (int)(num2 * 1559728428);
								continue;
							}
							case 4u:
								break;
							case 3u:
							{
								int num16;
								int num17;
								if (sid.Length > 0)
								{
									num16 = -28897492;
									num17 = -28897492;
								}
								else
								{
									num16 = -1115040192;
									num17 = -1115040192;
								}
								num9 = num16 ^ (int)(num2 * 1287704153);
								continue;
							}
							case 2u:
							{
								int num10;
								int num11;
								if (sessionGrant.ServerKey != null)
								{
									num10 = -981414768;
									num11 = -981414768;
								}
								else
								{
									num10 = -184601127;
									num11 = -184601127;
								}
								num9 = num10 ^ ((int)num2 * -690830711);
								continue;
							}
							case 1u:
								array = SessionCrypto.Agree(eCDiffieHellman, sessionGrant.ServerKey);
								num9 = ((int)num2 * -1445864369) ^ -2024665769;
								continue;
							default:
								goto end_IL_013a;
							case 0u:
								goto IL_04a3;
							case 5u:
								throw new CloudUnavailableException(_003CModule_003E.smethod_6<string>(-445773460));
							case 6u:
								result = (null, sessionGrant);
								goto end_IL_013a;
							case 10u:
								goto end_IL_013a;
							}
							break;
						}
						goto IL_03e9;
						IL_03e9:
						num9 = -2013917890;
						goto IL_0464;
					}
					goto IL_0168;
					continue;
					end_IL_013a:
					break;
				}
				break;
			}
		}
		finally
		{
			if (eCDiffieHellman != null)
			{
				while (true)
				{
					IL_0509:
					int num20 = -1066422969;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num20 ^ -1407098875)) % 3)
						{
						case 1u:
							goto IL_04d7;
						default:
							goto end_IL_04eb;
						case 2u:
							break;
						case 0u:
							goto end_IL_04eb;
						}
						goto IL_0509;
						IL_04d7:
						((IDisposable)eCDiffieHellman).Dispose();
						num20 = (int)((num2 * 995812081) ^ 0x5DECEA8A);
						continue;
						end_IL_04eb:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	internal static CloudReply? Call(Session s, CloudAsk ask, TimeSpan timeout)
	{
		long serverNow = s.ServerNow;
		string nonce = SessionCrypto.NewNonce();
		SessionCall inputValue = default;
		SessionAnswer sessionAnswer = default;
		CloudReply result = default;
		while (true)
		{
			int num = 1622123560;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x137AE63D)) % 3)
				{
				case 1u:
					goto IL_000f;
				case 0u:
					break;
				default:
					{
						CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(timeout);
						try
						{
							HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, CloudClient.BaseUrl + _003CModule_003E.smethod_3<string>(-155294396))
							{
								Content = JsonContent.Create(inputValue, null, SessionCrypto.Json)
							};
							try
							{
								HttpResponseMessage httpResponseMessage = Send(httpRequestMessage, cancellationTokenSource.Token);
								try
								{
									if (httpResponseMessage.StatusCode == HttpStatusCode.Unauthorized)
									{
										goto IL_0127;
									}
									goto IL_015a;
									IL_0127:
									int num3 = 115093756;
									goto IL_012c;
									IL_012c:
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x137AE63D)) % 7)
										{
										case 5u:
											sessionAnswer = Read<SessionAnswer>(httpResponseMessage, cancellationTokenSource.Token);
											num3 = ((int)num2 * -1574793646) ^ 0x417F8D7;
											continue;
										case 3u:
											result = null;
											num3 = (int)((num2 * 601019886) ^ 0x3594D357);
											continue;
										case 2u:
											Drop(s);
											num3 = ((int)num2 * -1883125181) ^ 0x3C7FCD42;
											continue;
										case 0u:
											break;
										default:
											goto end_IL_00cf;
										case 1u:
											goto IL_015a;
										case 4u:
											goto end_IL_00cf;
										case 6u:
											goto IL_0378;
										}
										break;
									}
									goto IL_0127;
									IL_015a:
									Ensure(httpResponseMessage);
									num3 = 69422738;
									goto IL_012c;
									end_IL_00cf:;
								}
								finally
								{
									if (httpResponseMessage != null)
									{
										while (true)
										{
											IL_01ab:
											int num4 = 1345495630;
											while (true)
											{
												switch ((num2 = (uint)(num4 ^ 0x137AE63D)) % 3)
												{
												case 1u:
													goto IL_0178;
												default:
													goto end_IL_018d;
												case 2u:
													break;
												case 0u:
													goto end_IL_018d;
												}
												goto IL_01ab;
												IL_0178:
												((IDisposable)httpResponseMessage).Dispose();
												num4 = (int)((num2 * 1044607550) ^ 0x22D06B03);
												continue;
												end_IL_018d:
												break;
											}
											break;
										}
									}
								}
							}
							finally
							{
								if (httpRequestMessage != null)
								{
									while (true)
									{
										IL_01ec:
										int num5 = 269186716;
										while (true)
										{
											switch ((num2 = (uint)(num5 ^ 0x137AE63D)) % 3)
											{
											case 1u:
												goto IL_01b9;
											default:
												goto end_IL_01ce;
											case 0u:
												break;
											case 2u:
												goto end_IL_01ce;
											}
											goto IL_01ec;
											IL_01b9:
											((IDisposable)httpRequestMessage).Dispose();
											num5 = (int)((num2 * 938961627) ^ 0x4AD145B3);
											continue;
											end_IL_01ce:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (cancellationTokenSource != null)
							{
								while (true)
								{
									IL_022d:
									int num6 = 214623267;
									while (true)
									{
										switch ((num2 = (uint)(num6 ^ 0x137AE63D)) % 3)
										{
										case 2u:
											goto IL_01fa;
										default:
											goto end_IL_020f;
										case 0u:
											break;
										case 1u:
											goto end_IL_020f;
										}
										goto IL_022d;
										IL_01fa:
										((IDisposable)cancellationTokenSource).Dispose();
										num6 = (int)((num2 * 1107959238) ^ 0x77DEC48B);
										continue;
										end_IL_020f:
										break;
									}
									break;
								}
							}
						}
						byte[] array = SessionCrypto.Open(s.Down, sessionAnswer?.Box, SessionCrypto.AnswerContext(nonce)) ?? throw new CloudUnavailableException(_003CModule_003E.smethod_3<string>(-89556194));
						CloudReply cloudReply;
						try
						{
							cloudReply = JsonSerializer.Deserialize<CloudReply>(array, CloudSeal.Json);
						}
						catch (JsonException inner)
						{
							throw new CloudUnavailableException(_003CModule_003E.smethod_6<string>(-445773460), inner);
						}
						if (cloudReply != null)
						{
							while (true)
							{
								int num7 = 1330385163;
								while (true)
								{
									switch ((num2 = (uint)(num7 ^ 0x137AE63D)) % 7)
									{
									case 3u:
									{
										int num12;
										int num13;
										if (cloudReply.Nonce != ask.Nonce)
										{
											num12 = -273585641;
											num13 = -273585641;
										}
										else
										{
											num12 = -214669325;
											num13 = -214669325;
										}
										num7 = num12 ^ (int)(num2 * 2075665440);
										continue;
									}
									case 2u:
									{
										int num10;
										int num11;
										if (cloudReply.Exp + 300L >= s.ServerNow)
										{
											num10 = 769512144;
											num11 = 769512144;
										}
										else
										{
											num10 = 1457811069;
											num11 = 1457811069;
										}
										num7 = num10 ^ (int)(num2 * 604585654);
										continue;
									}
									case 1u:
									{
										int num8;
										int num9;
										if (cloudReply.Hwid != ask.Hwid)
										{
											num8 = -1002061691;
											num9 = -1002061691;
										}
										else
										{
											num8 = -1726294176;
											num9 = -1726294176;
										}
										num7 = num8 ^ (int)(num2 * 657347791);
										continue;
									}
									case 4u:
										break;
									default:
										goto end_IL_0371;
									case 6u:
										goto IL_037b;
									case 5u:
										return cloudReply;
									}
									break;
								}
								continue;
								end_IL_0371:
								break;
							}
							goto IL_0378;
						}
						goto IL_037b;
					}
					IL_0378:
					return result;
					IL_037b:
					throw new CloudUnavailableException(_003CModule_003E.smethod_6<string>(-445773460));
				}
				break;
				IL_000f:
				inputValue = new SessionCall
				{
					Sid = s.Sid,
					Ts = serverNow,
					Nonce = nonce,
					Box = SessionCrypto.Seal(s.Up, JsonSerializer.SerializeToUtf8Bytes(ask, CloudSeal.Json), SessionCrypto.CallContext(serverNow, nonce))
				};
				num = (int)((num2 * 1481317947) ^ 0x45EAA147);
			}
		}
	}

	private static HttpResponseMessage Send(HttpRequestMessage req, CancellationToken token)
	{
		try
		{
			return Http.Send(req, token);
		}
		catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException || ex is AuthenticationException || ex is IOException) ? true : false)
		{
			throw new CloudUnavailableException(CloudHttp.JustRefused ? _003CModule_003E.smethod_4<string>(2127694738) : _003CModule_003E.smethod_6<string>(-1249508583), ex);
		}
	}

	private static void Ensure(HttpResponseMessage res)
	{
		if (res.IsSuccessStatusCode)
		{
			goto IL_0011;
		}
		goto IL_0035;
		IL_0011:
		int num = -53428593;
		goto IL_0016;
		IL_0016:
		switch ((uint)(num ^ -1309609776) % 4u)
		{
		case 2u:
			break;
		case 0u:
			goto IL_0035;
		default:
			goto IL_0044;
		case 3u:
			return;
		}
		goto IL_0011;
		IL_0035:
		if (res.StatusCode != HttpStatusCode.TooManyRequests)
		{
			num = -22454835;
			goto IL_0016;
		}
		string message = _003CModule_003E.smethod_2<string>(1600368342);
		goto IL_005a;
		IL_005a:
		throw new CloudUnavailableException(message);
		IL_0044:
		message = _003CModule_003E.smethod_2<string>(1791327729);
		goto IL_005a;
	}

	private static T? Read<T>(HttpResponseMessage res, CancellationToken token) where T : class
	{
		try
		{
			System.IO.Stream stream = res.Content.ReadAsStream(token);
			try
			{
				return JsonSerializer.Deserialize<T>(stream, SessionCrypto.Json);
			}
			finally
			{
				if (stream != null)
				{
					while (true)
					{
						IL_0055:
						int num = 453544263;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x3585CED6)) % 3)
							{
							case 1u:
								goto IL_0023;
							default:
								goto end_IL_0037;
							case 2u:
								break;
							case 0u:
								goto end_IL_0037;
							}
							goto IL_0055;
							IL_0023:
							((IDisposable)stream).Dispose();
							num = (int)((num2 * 1408109617) ^ 0x13BD5C96);
							continue;
							end_IL_0037:
							break;
						}
						break;
					}
				}
			}
		}
		catch (Exception ex) when ((ex is JsonException || ex is NotSupportedException || ex is IOException || ex is TaskCanceledException || ex is HttpRequestException) ? true : false)
		{
			throw new CloudUnavailableException(_003CModule_003E.smethod_2<string>(729532428), ex);
		}
	}
}
