using System;
using System.Collections.Generic;

namespace PanelLoop.Core.Tac;

public sealed class CleanQuarantine
{
	public DateTime Created { get; set; }

	public Dictionary<string, string> Moved { get; set; } = new Dictionary<string, string>();

	public long Bytes { get; set; }
}
