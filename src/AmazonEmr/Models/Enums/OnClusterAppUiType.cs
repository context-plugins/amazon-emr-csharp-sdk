using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The application UI type associated with the cluster's application user interface presigned URL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OnClusterAppUiType>))]
public sealed class OnClusterAppUiType : OpenStringEnum<OnClusterAppUiType>
{
    private OnClusterAppUiType(string value) : base(value)
    {
    }

    public static readonly OnClusterAppUiType SparkHistoryServer = new("SparkHistoryServer");

    public static readonly OnClusterAppUiType YarnTimelineService = new("YarnTimelineService");

    public static readonly OnClusterAppUiType TezUi = new("TezUI");

    public static readonly OnClusterAppUiType ApplicationMaster = new("ApplicationMaster");

    public static readonly OnClusterAppUiType JobHistoryServer = new("JobHistoryServer");

    public static readonly OnClusterAppUiType ResourceManager = new("ResourceManager");

    public TResult Match<TResult>(Func<TResult> onSparkHistoryServer,
        Func<TResult> onYarnTimelineService,
        Func<TResult> onTezUi,
        Func<TResult> onApplicationMaster,
        Func<TResult> onJobHistoryServer,
        Func<TResult> onResourceManager,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SparkHistoryServer => onSparkHistoryServer(),
            _ when this == YarnTimelineService => onYarnTimelineService(),
            _ when this == TezUi => onTezUi(),
            _ when this == ApplicationMaster => onApplicationMaster(),
            _ when this == JobHistoryServer => onJobHistoryServer(),
            _ when this == ResourceManager => onResourceManager(),
            _ => otherwise(Value)
        };

    public void Match(Action onSparkHistoryServer,
        Action onYarnTimelineService,
        Action onTezUi,
        Action onApplicationMaster,
        Action onJobHistoryServer,
        Action onResourceManager,
        Action<string> otherwise)
    {
        if (this == SparkHistoryServer) onSparkHistoryServer();
        else if (this == YarnTimelineService) onYarnTimelineService();
        else if (this == TezUi) onTezUi();
        else if (this == ApplicationMaster) onApplicationMaster();
        else if (this == JobHistoryServer) onJobHistoryServer();
        else if (this == ResourceManager) onResourceManager();
        else otherwise(Value);
    }
}
