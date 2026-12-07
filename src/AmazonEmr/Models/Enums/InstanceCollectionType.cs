using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The instance fleet configuration is available only in Amazon EMR releases 4.8.0 and later, excluding 5.0.x versions. The instance group configuration of the cluster. A value of INSTANCE_GROUP indicates a uniform instance group configuration. A value of INSTANCE_FLEET indicates an instance fleets configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceCollectionType>))]
public sealed class InstanceCollectionType : OpenStringEnum<InstanceCollectionType>
{
    private InstanceCollectionType(string value) : base(value)
    {
    }

    public static readonly InstanceCollectionType InstanceFleet = new("INSTANCE_FLEET");

    public static readonly InstanceCollectionType InstanceGroup = new("INSTANCE_GROUP");

    public TResult Match<TResult>(Func<TResult> onInstanceFleet,
        Func<TResult> onInstanceGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceFleet => onInstanceFleet(),
            _ when this == InstanceGroup => onInstanceGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceFleet, Action onInstanceGroup, Action<string> otherwise)
    {
        if (this == InstanceFleet) onInstanceFleet();
        else if (this == InstanceGroup) onInstanceGroup();
        else otherwise(Value);
    }
}
