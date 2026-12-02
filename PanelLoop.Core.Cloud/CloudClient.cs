using System;
using PanelLoop.Core.Licensing;
using PanelLoop.Core.Tac;

namespace PanelLoop.Core.Cloud;

public static class CloudClient
{
	public const string ProductionUrl = "https://panelloop-cloud-321062109840.us-central1.run.app";

	internal static readonly string[] Roots = new string[1] { _003CModule_003E.smethod_2<string>(2063935219) };

	internal const string ProductionRoot = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEsnPhTR+GECSOsFi7uYlNYXZWarhpocuxPyYsYyjEKxd4e310CWIA49jkGaNmN0Y1JND0iwdd3ZgIOOJjgb4uow==";

	public static string BaseUrl => _003CModule_003E.smethod_6<string>(-993328838);

	public static CloudAsk NewAsk(bool free = false)
	{
		return new CloudAsk
		{
			App = _003CModule_003E.smethod_4<string>(-1514826162),
			Licence = _003CModule_003E.smethod_6<string>(624197376),
			Hwid = TacLicense.DeviceId,
			Lease = (free ? null : TacLicense.LeaseForCloud),
			Nonce = CloudSeal.NewNonce()
		};
	}

	public static CloudReply Ask(CloudAsk ask)
	{
		TimeSpan timeSpan;
		if (!(ask.Recipe?.Name == _003CModule_003E.smethod_5<string>(1007821613)))
		{
			while (true)
			{
				int num = -553387946;
				while (true)
				{
					switch ((uint)(num ^ -1794808047) % 3u)
					{
					case 1u:
						break;
					case 0u:
						goto end_IL_004d;
					default:
						goto IL_007f;
					}
					if (!(ask.Recipe?.Name == _003CModule_003E.smethod_6<string>(-1259564551)))
					{
						num = -838914876;
						continue;
					}
					goto IL_006f;
					continue;
					end_IL_004d:
					break;
				}
				continue;
				IL_006f:
				timeSpan = TimeSpan.FromSeconds(120.0);
				break;
				IL_007f:
				timeSpan = TimeSpan.FromSeconds(25.0);
				break;
			}
		}
		else
		{
			timeSpan = TimeSpan.FromSeconds(300.0);
		}
		TimeSpan timeout = timeSpan;
		try
		{
			return AskOnce(ask, timeout);
		}
		catch (CloudUnavailableException)
		{
			CloudUpdate.Unreached();
			throw;
		}
	}

	private static CloudReply AskOnce(CloudAsk ask, TimeSpan timeout)
	{
		int num = 0;
		CloudReply cloudReply = default;
		CloudSession.Session item2 = default;
		SessionGrant item = default;
		UpdateInfo update2 = default;
		while (true)
		{
			int num2 = 994885328;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x469A641F)) % 14)
				{
				case 13u:
					cloudReply = CloudSession.Call(item2, ask, timeout);
					num2 = 1483066280;
					continue;
				default:
				{
					(CloudSession.Session? Session, SessionGrant? Refusal) tuple = CloudSession.Get(num > 0);
					item2 = tuple.Session;
					item = tuple.Refusal;
					num2 = 1976869275;
					continue;
				}
				case 9u:
				{
					int num8;
					int num9;
					if (cloudReply == null)
					{
						num8 = 1549325244;
						num9 = 1549325244;
					}
					else
					{
						num8 = 229330876;
						num9 = 229330876;
					}
					num2 = num8 ^ ((int)num3 * -1102751148);
					continue;
				}
				case 7u:
					CloudUpdate.Seen(update2);
					num2 = ((int)num3 * -24385108) ^ -297927259;
					continue;
				case 6u:
					num++;
					num2 = 792281551;
					continue;
				case 5u:
					update2 = cloudReply.Update;
					num2 = 804920393;
					continue;
				case 3u:
				{
					int num4;
					int num5;
					if (num != 0)
					{
						num4 = -911963831;
						num5 = -911963831;
					}
					else
					{
						num4 = -1659479942;
						num5 = -1659479942;
					}
					num2 = num4 ^ ((int)num3 * -54109531);
					continue;
				}
				case 2u:
				{
					int num10;
					int num11;
					if (update2 != null)
					{
						num10 = 122762290;
						num11 = 122762290;
					}
					else
					{
						num10 = 94629263;
						num11 = 94629263;
					}
					num2 = num10 ^ ((int)num3 * -896000187);
					continue;
				}
				case 0u:
				{
					int num6;
					int num7;
					if (item == null)
					{
						num6 = 225390344;
						num7 = 225390344;
					}
					else
					{
						num6 = 1991374571;
						num7 = 1991374571;
					}
					num2 = num6 ^ ((int)num3 * -825973004);
					continue;
				}
				case 4u:
					break;
				case 8u:
				{
					CloudReply cloudReply2 = new CloudReply
					{
						Nonce = ask.Nonce,
						Hwid = ask.Hwid,
						Error = item.Error,
						Message = item.Message,
						Update = item.Update
					};
					UpdateInfo update = cloudReply2.Update;
					if (update != null)
					{
						CloudUpdate.Seen(update);
					}
					return cloudReply2;
				}
				case 11u:
					throw new CloudUnavailableException(_003CModule_003E.smethod_5<string>(1940013903));
				case 12u:
					return cloudReply;
				}
				break;
			}
		}
	}

	public static CloudReply Require(CloudReply reply)
	{
		if (reply.Error != null)
		{
			throw new TacException(reply.Message ?? _003CModule_003E.smethod_5<string>(2040115894));
		}
		return reply;
	}
}
