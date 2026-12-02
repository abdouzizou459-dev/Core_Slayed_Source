using System;

namespace PanelLoop.Core.Tac;

public sealed class StagingState
{
	public string Folder { get; set; } = "";

	public DateTime Created { get; set; }

	public string Stage { get; set; } = _003CModule_003E.smethod_5<string>(1212732859);

	public int Files { get; set; }

	public long Bytes { get; set; }

	public bool Verified { get; set; }
}
