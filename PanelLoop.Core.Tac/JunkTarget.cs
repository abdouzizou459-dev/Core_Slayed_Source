using System.Collections.Generic;

namespace PanelLoop.Core.Tac;

public sealed class JunkTarget
{
	public string Id { get; init; } = "";

	public string Title { get; init; } = "";

	public string Detail { get; init; } = "";

	public CleanTier Tier { get; init; }

	public bool Quarantine { get; init; }

	public List<string> Paths { get; } = new List<string>();

	public long Bytes { get; set; }

	public int Files { get; set; }

	public bool DefaultOn => Tier == CleanTier.Safe;

	public string SizeLabel
	{
		get
		{
			if (Bytes != 0L)
			{
				return TacCleaner.Human(Bytes);
			}
			return _003CModule_003E.smethod_4<string>(539601443);
		}
	}
}
