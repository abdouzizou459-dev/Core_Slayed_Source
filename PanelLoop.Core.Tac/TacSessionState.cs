using System;

namespace PanelLoop.Core.Tac;

public sealed class TacSessionState
{
	public bool Dirty { get; set; }

	public DateTime? DirtySince { get; set; }

	public string Reason { get; set; } = "";

	public DateTime? LastClean { get; set; }

	public string LastCleanNote { get; set; } = "";
}
