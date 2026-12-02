using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace PanelLoop.Core.Tac;

public sealed class ApkInfo
{
	public string Path { get; init; } = "";

	public string FileName => System.IO.Path.GetFileName(Path);

	public long Bytes { get; init; }

	public List<string> Abis { get; } = new List<string>();

	public bool Has32 => Abis.Contains(_003CModule_003E.smethod_2<string>(-1431436135));

	public bool Has64 => Abis.Contains(_003CModule_003E.smethod_2<string>(2010690221));

	public string SizeText
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			while (true)
			{
				int num = -2111857464;
				while (true)
				{
					switch ((uint)(num ^ -585767865) % 4u)
					{
					case 3u:
						defaultInterpolatedStringHandler.AppendFormatted((double)Bytes / 1024.0 / 1024.0, _003CModule_003E.smethod_5<string>(880428612));
						num = -962603121;
						continue;
					case 0u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(693990154));
						num = -297525850;
						continue;
					case 2u:
						break;
					default:
						return defaultInterpolatedStringHandler.ToStringAndClear();
					}
					break;
				}
			}
		}
	}
}
