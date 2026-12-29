using System;
using System.Collections.Generic;
using System.Text;

namespace VizionIQ.SharedKernel.Common;

public sealed record Error
{
    public string Code { get; }
    public string Message { get; }

    public Error(string code, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        Code = code;
        Message = message;
    }
}
