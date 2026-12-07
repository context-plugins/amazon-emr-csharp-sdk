using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The option to choose to cancel RUNNING steps. By default, the value is SEND_INTERRUPT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StepCancellationOption>))]
public sealed class StepCancellationOption : OpenStringEnum<StepCancellationOption>
{
    private StepCancellationOption(string value) : base(value)
    {
    }

    public static readonly StepCancellationOption SendInterrupt = new("SEND_INTERRUPT");

    public static readonly StepCancellationOption TerminateProcess = new("TERMINATE_PROCESS");

    public TResult Match<TResult>(Func<TResult> onSendInterrupt,
        Func<TResult> onTerminateProcess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SendInterrupt => onSendInterrupt(),
            _ when this == TerminateProcess => onTerminateProcess(),
            _ => otherwise(Value)
        };

    public void Match(Action onSendInterrupt, Action onTerminateProcess, Action<string> otherwise)
    {
        if (this == SendInterrupt) onSendInterrupt();
        else if (this == TerminateProcess) onTerminateProcess();
        else otherwise(Value);
    }
}
