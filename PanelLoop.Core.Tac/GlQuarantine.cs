using System;
using System.Collections.Generic;

namespace PanelLoop.Core.Tac;

public sealed class GlQuarantine
{
	public string Stamp { get; set; } = "";

	public DateTime Created { get; set; }

	public Dictionary<string, string> Moved { get; set; } = new Dictionary<string, string>();

	public bool LaunchConfirmed { get; set; }
}
