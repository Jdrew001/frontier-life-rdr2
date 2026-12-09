using System;

namespace Frontier.Core;

/// <summary>Writes diagnostic messages through the host's logging implementation.</summary>
public interface IFrontierLogger
{
    void Log(FrontierLogLevel level, string message, Exception? exception = null);
}
