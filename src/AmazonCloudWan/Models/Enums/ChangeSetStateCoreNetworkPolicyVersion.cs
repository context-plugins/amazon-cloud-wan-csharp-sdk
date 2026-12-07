using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The status of the policy version change set.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChangeSetStateCoreNetworkPolicyVersion>))]
public sealed class ChangeSetStateCoreNetworkPolicyVersion : OpenStringEnum<ChangeSetStateCoreNetworkPolicyVersion>
{
    private ChangeSetStateCoreNetworkPolicyVersion(string value) : base(value)
    {
    }

    public static readonly ChangeSetStateCoreNetworkPolicyVersion PendingGeneration = new("PENDING_GENERATION");

    public static readonly ChangeSetStateCoreNetworkPolicyVersion FailedGeneration = new("FAILED_GENERATION");

    public static readonly ChangeSetStateCoreNetworkPolicyVersion ReadyToExecute = new("READY_TO_EXECUTE");

    public static readonly ChangeSetStateCoreNetworkPolicyVersion Executing = new("EXECUTING");

    public static readonly ChangeSetStateCoreNetworkPolicyVersion ExecutionSucceeded = new("EXECUTION_SUCCEEDED");

    public static readonly ChangeSetStateCoreNetworkPolicyVersion OutOfDate = new("OUT_OF_DATE");

    public TResult Match<TResult>(Func<TResult> onPendingGeneration,
        Func<TResult> onFailedGeneration,
        Func<TResult> onReadyToExecute,
        Func<TResult> onExecuting,
        Func<TResult> onExecutionSucceeded,
        Func<TResult> onOutOfDate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingGeneration => onPendingGeneration(),
            _ when this == FailedGeneration => onFailedGeneration(),
            _ when this == ReadyToExecute => onReadyToExecute(),
            _ when this == Executing => onExecuting(),
            _ when this == ExecutionSucceeded => onExecutionSucceeded(),
            _ when this == OutOfDate => onOutOfDate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingGeneration,
        Action onFailedGeneration,
        Action onReadyToExecute,
        Action onExecuting,
        Action onExecutionSucceeded,
        Action onOutOfDate,
        Action<string> otherwise)
    {
        if (this == PendingGeneration) onPendingGeneration();
        else if (this == FailedGeneration) onFailedGeneration();
        else if (this == ReadyToExecute) onReadyToExecute();
        else if (this == Executing) onExecuting();
        else if (this == ExecutionSucceeded) onExecutionSucceeded();
        else if (this == OutOfDate) onOutOfDate();
        else otherwise(Value);
    }
}
