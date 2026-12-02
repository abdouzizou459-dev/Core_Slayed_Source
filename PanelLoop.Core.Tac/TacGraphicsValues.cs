using System;
using System.Collections.Generic;

namespace PanelLoop.Core.Tac;

public sealed class TacGraphicsValues
{
	public Dictionary<string, int> Values { get; } = new Dictionary<string, int>(StringComparer.Ordinal);

	public int Get(string key)
	{
		if (!Values.TryGetValue(key, out var value))
		{
			return -1;
		}
		return value;
	}
}
