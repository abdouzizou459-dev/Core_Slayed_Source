using System;

namespace PanelLoop.Core.Cloud;

public sealed class CloudUnavailableException : Exception
{
	public CloudUnavailableException(string message, Exception? inner = null)
		: base(message, inner)
	{
	}
}
