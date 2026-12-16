# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonEmrClient](src/AmazonEmr/AmazonEmrClient.cs)

## Applications

> Source: [Applications](src/AmazonEmr/Api/Applications.cs)

<details>
<summary><code>Task&lt;CreateApplicationResponse&gt; CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.CreateApplication(new CreateApplicationRequest());
    // TODO: Handle 'response' of type CreateApplicationResponse
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.CreateApplicationAsResult(new CreateApplicationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateApplicationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationRequest](src/AmazonEmr/Requests/Applications/CreateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateApplicationResponse](src/AmazonEmr/Models/CreateApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonEmr/Errors/CreateApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateApplicationResponse, CreateApplicationError&gt;&gt; CreateApplicationAsResult(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an application. An application has to be in a stopped or created state in order to be deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.DeleteApplication(new DeleteApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.DeleteApplicationAsResult(new DeleteApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationRequest](src/AmazonEmr/Requests/Applications/DeleteApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonEmr/Errors/DeleteApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteApplicationError&gt;&gt; DeleteApplicationAsResult(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetApplicationResponse&gt; GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays detailed information about a specified application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetApplication(new GetApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type GetApplicationResponse
}
catch (ApiException<GetApplicationError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetApplicationAsResult(new GetApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetApplicationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationRequest](src/AmazonEmr/Requests/Applications/GetApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetApplicationResponse](src/AmazonEmr/Models/GetApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetApplicationError](src/AmazonEmr/Errors/GetApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetApplicationResponse, GetApplicationError&gt;&gt; GetApplicationAsResult(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListApplicationsResponse&gt; ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists applications based on a set of parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListApplications(new ListApplicationsRequest());
    // TODO: Handle 'response' of type ListApplicationsResponse
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.ListApplicationsAsResult(new ListApplicationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListApplicationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsRequest](src/AmazonEmr/Requests/Applications/ListApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListApplicationsResponse](src/AmazonEmr/Models/ListApplicationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonEmr/Errors/ListApplicationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListApplicationsResponse, ListApplicationsError&gt;&gt; ListApplicationsAsResult(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateApplicationResponse&gt; UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specified application. An application has to be in a stopped or created state in order to be updated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.UpdateApplication(new UpdateApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateApplicationResponse
}
catch (ApiException<UpdateApplicationError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.UpdateApplicationAsResult(new UpdateApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateApplicationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationRequest](src/AmazonEmr/Requests/Applications/UpdateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateApplicationResponse](src/AmazonEmr/Models/UpdateApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationError](src/AmazonEmr/Errors/UpdateApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateApplicationResponse, UpdateApplicationError&gt;&gt; UpdateApplicationAsResult(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AutoTerminationPolicyApi

> Source: [AutoTerminationPolicyApi](src/AmazonEmr/Api/AutoTerminationPolicyApi.cs)

<details>
<summary><code>Task GetAutoTerminationPolicy(GetAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the auto-termination policy for an Amazon EMR cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutoTerminationPolicyApi.GetAutoTerminationPolicy(new GetAutoTerminationPolicyRequest
    {
        XAmzTarget = XAmzTarget.ElasticMapReduceGetAutoTerminationPolicy,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AutoTerminationPolicyApi.GetAutoTerminationPolicyAsResult(new GetAutoTerminationPolicyRequest
{
    XAmzTarget = XAmzTarget.ElasticMapReduceGetAutoTerminationPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutoTerminationPolicyRequest](src/AmazonEmr/Requests/AutoTerminationPolicyApi/GetAutoTerminationPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonEmr/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; GetAutoTerminationPolicyAsResult(GetAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAutoTerminationPolicy(PutAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Auto-termination is supported in Amazon EMR releases 5.30.0 and 6.1.0 and later. For more information, see Using an auto-termination policy. Creates or updates an auto-termination policy for an Amazon EMR cluster. An auto-termination policy defines the amount of idle time in seconds after which a cluster automatically terminates. For alternative cluster termination options, see Control cluster termination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutoTerminationPolicyApi.PutAutoTerminationPolicy(new PutAutoTerminationPolicyRequest
    {
        XAmzTarget = XAmzTargetPutAutoTerminationPolicy.ElasticMapReducePutAutoTerminationPolicy,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AutoTerminationPolicyApi.PutAutoTerminationPolicyAsResult(new PutAutoTerminationPolicyRequest
{
    XAmzTarget = XAmzTargetPutAutoTerminationPolicy.ElasticMapReducePutAutoTerminationPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAutoTerminationPolicyRequest](src/AmazonEmr/Requests/AutoTerminationPolicyApi/PutAutoTerminationPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonEmr/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; PutAutoTerminationPolicyAsResult(PutAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveAutoTerminationPolicy(RemoveAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an auto-termination policy from an Amazon EMR cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutoTerminationPolicyApi.RemoveAutoTerminationPolicy(new RemoveAutoTerminationPolicyRequest
    {
        XAmzTarget = XAmzTargetRemoveAutoTerminationPolicy.ElasticMapReduceRemoveAutoTerminationPolicy,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AutoTerminationPolicyApi.RemoveAutoTerminationPolicyAsResult(
    new RemoveAutoTerminationPolicyRequest
    {
        XAmzTarget = XAmzTargetRemoveAutoTerminationPolicy.ElasticMapReduceRemoveAutoTerminationPolicy,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveAutoTerminationPolicyRequest](src/AmazonEmr/Requests/AutoTerminationPolicyApi/RemoveAutoTerminationPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonEmr/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; RemoveAutoTerminationPolicyAsResult(RemoveAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Clusters

> Source: [Clusters](src/AmazonEmr/Api/Clusters.cs)

<details>
<summary><code>Task DescribeCluster(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides cluster-level details including status, hardware and software configuration, VPC settings, and so on.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.DescribeCluster(new DescribeClusterRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrClustersApi.ElasticMapReduceDescribeCluster,
    });
}
catch (ApiException<DescribeClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.DescribeClusterAsResult(new DescribeClusterRequest
{
    XAmzTarget = XAmzTargetAmazonEmrClustersApi.ElasticMapReduceDescribeCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClusterRequest](src/AmazonEmr/Requests/Clusters/DescribeClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeClusterError](src/AmazonEmr/Errors/DescribeClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeClusterError&gt;&gt; DescribeClusterAsResult(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the status of all clusters visible to this Amazon Web Services account. Allows you to filter the list of clusters based on certain criteria; for example, filtering by cluster creation date and time or by status. This call returns a maximum of 50 clusters in unsorted order per call, but returns a marker to track the paging of the cluster list across multiple ListClusters calls.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.ListClusters(new ListClustersRequest
    {
        XAmzTarget = XAmzTargetListClusters.ElasticMapReduceListClusters,
    });
}
catch (ApiException<ListClustersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ListClustersAsResult(new ListClustersRequest
{
    XAmzTarget = XAmzTargetListClusters.ElasticMapReduceListClusters,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClustersRequest](src/AmazonEmr/Requests/Clusters/ListClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListClustersError](src/AmazonEmr/Errors/ListClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListClustersError&gt;&gt; ListClustersAsResult(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyCluster(ModifyClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the number of steps that can be executed concurrently for the cluster specified using ClusterID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.ModifyCluster(new ModifyClusterRequest
    {
        XAmzTarget = XAmzTargetModifyCluster.ElasticMapReduceModifyCluster,
    });
}
catch (ApiException<ModifyClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ModifyClusterAsResult(new ModifyClusterRequest
{
    XAmzTarget = XAmzTargetModifyCluster.ElasticMapReduceModifyCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyClusterRequest](src/AmazonEmr/Requests/Clusters/ModifyClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ModifyClusterError](src/AmazonEmr/Errors/ModifyClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyClusterError&gt;&gt; ModifyClusterAsResult(ModifyClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RunJobFlow(RunJobFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

RunJobFlow creates and starts running a new cluster (job flow). The cluster runs the steps specified. After the steps complete, the cluster stops and the HDFS partition is lost. To prevent loss of data, configure the last step of the job flow to store results in Amazon S3. If the JobFlowInstancesConfig KeepJobFlowAliveWhenNoSteps parameter is set to TRUE, the cluster transitions to the WAITING state rather than shutting down after the steps have completed. For additional protection, you can set the JobFlowInstancesConfig TerminationProtected parameter to TRUE to lock the cluster and prevent it from being terminated by API call, user intervention, or in the event of a job flow error. A maximum of 256 steps are allowed in each job flow. If your cluster is long-running (such as a Hive data warehouse) or complex, you may require more than 256 steps to process your data. You can bypass the 256-step limitation in various ways, including using the SSH shell to connect to the master node and submitting queries directly to the software running on the master node, such as Hive and Hadoop. For long-running clusters, we recommend that you periodically store your results. The instance fleets co

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.RunJobFlow(new RunJobFlowRequest
    {
        XAmzTarget = XAmzTargetRunJobFlow.ElasticMapReduceRunJobFlow,
    });
}
catch (ApiException<RunJobFlowError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.RunJobFlowAsResult(new RunJobFlowRequest
{
    XAmzTarget = XAmzTargetRunJobFlow.ElasticMapReduceRunJobFlow,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RunJobFlowRequest](src/AmazonEmr/Requests/Clusters/RunJobFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RunJobFlowError](src/AmazonEmr/Errors/RunJobFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RunJobFlowError&gt;&gt; RunJobFlowAsResult(RunJobFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Endpoints

> Source: [Endpoints](src/AmazonEmr/Api/Endpoints.cs)

<details>
<summary><code>Task&lt;CreateManagedEndpointResponse&gt; CreateManagedEndpoint(CreateManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a managed endpoint. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.CreateManagedEndpoint(new CreateManagedEndpointRequest
    {
        VirtualClusterId = "some example string",
    });
    // TODO: Handle 'response' of type CreateManagedEndpointResponse
}
catch (ApiException<CreateManagedEndpointError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Endpoints.CreateManagedEndpointAsResult(new CreateManagedEndpointRequest
{
    VirtualClusterId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateManagedEndpointResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateManagedEndpointRequest](src/AmazonEmr/Requests/Endpoints/CreateManagedEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateManagedEndpointResponse](src/AmazonEmr/Models/CreateManagedEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CreateManagedEndpointError](src/AmazonEmr/Errors/CreateManagedEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateManagedEndpointResponse, CreateManagedEndpointError&gt;&gt; CreateManagedEndpointAsResult(CreateManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteManagedEndpointResponse&gt; DeleteManagedEndpoint(DeleteManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a managed endpoint. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.DeleteManagedEndpoint(new DeleteManagedEndpointRequest
    {
        Id = "some example string",
        VirtualClusterId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteManagedEndpointResponse
}
catch (ApiException<DeleteManagedEndpointError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Endpoints.DeleteManagedEndpointAsResult(new DeleteManagedEndpointRequest
{
    Id = "some example string",
    VirtualClusterId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteManagedEndpointResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteManagedEndpointRequest](src/AmazonEmr/Requests/Endpoints/DeleteManagedEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteManagedEndpointResponse](src/AmazonEmr/Models/DeleteManagedEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DeleteManagedEndpointError](src/AmazonEmr/Errors/DeleteManagedEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteManagedEndpointResponse, DeleteManagedEndpointError&gt;&gt; DeleteManagedEndpointAsResult(DeleteManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeManagedEndpointResponse&gt; DescribeManagedEndpoint(DescribeManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays detailed information about a managed endpoint. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.DescribeManagedEndpoint(new DescribeManagedEndpointRequest
    {
        Id = "some example string",
        VirtualClusterId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeManagedEndpointResponse
}
catch (ApiException<DescribeManagedEndpointError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Endpoints.DescribeManagedEndpointAsResult(new DescribeManagedEndpointRequest
{
    Id = "some example string",
    VirtualClusterId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeManagedEndpointResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeManagedEndpointRequest](src/AmazonEmr/Requests/Endpoints/DescribeManagedEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeManagedEndpointResponse](src/AmazonEmr/Models/DescribeManagedEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeManagedEndpointError](src/AmazonEmr/Errors/DescribeManagedEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeManagedEndpointResponse, DescribeManagedEndpointError&gt;&gt; DescribeManagedEndpointAsResult(DescribeManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSessionEndpointResponse&gt; GetSessionEndpoint(GetSessionEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the session endpoint URL and a time-limited authentication token for the specified session. Use the endpoint and token to connect a client to the session. Call this operation again when the authentication token expires to obtain a new token.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.GetSessionEndpoint(new GetSessionEndpointRequest
    {
        ApplicationId = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type GetSessionEndpointResponse
}
catch (ApiException<GetSessionEndpointError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Endpoints.GetSessionEndpointAsResult(new GetSessionEndpointRequest
{
    ApplicationId = "some example string",
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSessionEndpointResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionEndpointRequest](src/AmazonEmr/Requests/Endpoints/GetSessionEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSessionEndpointResponse](src/AmazonEmr/Models/GetSessionEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetSessionEndpointError](src/AmazonEmr/Errors/GetSessionEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSessionEndpointResponse, GetSessionEndpointError&gt;&gt; GetSessionEndpointAsResult(GetSessionEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListManagedEndpointsResponse&gt; ListManagedEndpoints(ListManagedEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists managed endpoints based on a set of parameters. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.ListManagedEndpoints(new ListManagedEndpointsRequest
    {
        VirtualClusterId = "some example string",
    });
    // TODO: Handle 'response' of type ListManagedEndpointsResponse
}
catch (ApiException<ListManagedEndpointsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Endpoints.ListManagedEndpointsAsResult(new ListManagedEndpointsRequest
{
    VirtualClusterId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListManagedEndpointsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListManagedEndpointsRequest](src/AmazonEmr/Requests/Endpoints/ListManagedEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListManagedEndpointsResponse](src/AmazonEmr/Models/ListManagedEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListManagedEndpointsError](src/AmazonEmr/Errors/ListManagedEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListManagedEndpointsResponse, ListManagedEndpointsError&gt;&gt; ListManagedEndpointsAsResult(ListManagedEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InstanceFleetApi

> Source: [InstanceFleetApi](src/AmazonEmr/Api/InstanceFleetApi.cs)

<details>
<summary><code>Task AddInstanceFleet(AddInstanceFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an instance fleet to a running cluster. The instance fleet configuration is available only in Amazon EMR releases 4.8.0 and later, excluding 5.0.x.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceFleetApi.AddInstanceFleet(new AddInstanceFleetRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrInstanceFleetApi.ElasticMapReduceAddInstanceFleet,
    });
}
catch (ApiException<AddInstanceFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceFleetApi.AddInstanceFleetAsResult(new AddInstanceFleetRequest
{
    XAmzTarget = XAmzTargetAmazonEmrInstanceFleetApi.ElasticMapReduceAddInstanceFleet,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddInstanceFleetRequest](src/AmazonEmr/Requests/InstanceFleetApi/AddInstanceFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[AddInstanceFleetError](src/AmazonEmr/Errors/AddInstanceFleetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddInstanceFleetError&gt;&gt; AddInstanceFleetAsResult(AddInstanceFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInstanceFleets(ListInstanceFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all available details about the instance fleets in a cluster. The instance fleet configuration is available only in Amazon EMR releases 4.8.0 and later, excluding 5.0.x versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceFleetApi.ListInstanceFleets(new ListInstanceFleetsRequest
    {
        XAmzTarget = XAmzTargetListInstanceFleets.ElasticMapReduceListInstanceFleets,
    });
}
catch (ApiException<ListInstanceFleetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceFleetApi.ListInstanceFleetsAsResult(new ListInstanceFleetsRequest
{
    XAmzTarget = XAmzTargetListInstanceFleets.ElasticMapReduceListInstanceFleets,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstanceFleetsRequest](src/AmazonEmr/Requests/InstanceFleetApi/ListInstanceFleetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListInstanceFleetsError](src/AmazonEmr/Errors/ListInstanceFleetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListInstanceFleetsError&gt;&gt; ListInstanceFleetsAsResult(ListInstanceFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyInstanceFleet(ModifyInstanceFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the target On-Demand and target Spot capacities for the instance fleet with the specified InstanceFleetID within the cluster specified using ClusterID. The call either succeeds or fails atomically. The instance fleet configuration is available only in Amazon EMR releases 4.8.0 and later, excluding 5.0.x versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceFleetApi.ModifyInstanceFleet(new ModifyInstanceFleetRequest
    {
        XAmzTarget = XAmzTargetModifyInstanceFleet.ElasticMapReduceModifyInstanceFleet,
    });
}
catch (ApiException<ModifyInstanceFleetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceFleetApi.ModifyInstanceFleetAsResult(new ModifyInstanceFleetRequest
{
    XAmzTarget = XAmzTargetModifyInstanceFleet.ElasticMapReduceModifyInstanceFleet,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyInstanceFleetRequest](src/AmazonEmr/Requests/InstanceFleetApi/ModifyInstanceFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ModifyInstanceFleetError](src/AmazonEmr/Errors/ModifyInstanceFleetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyInstanceFleetError&gt;&gt; ModifyInstanceFleetAsResult(ModifyInstanceFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InstanceGroupApi

> Source: [InstanceGroupApi](src/AmazonEmr/Api/InstanceGroupApi.cs)

<details>
<summary><code>Task AddInstanceGroups(AddInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more instance groups to a running cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceGroupApi.AddInstanceGroups(new AddInstanceGroupsRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrInstanceGroupApi.ElasticMapReduceAddInstanceGroups,
    });
}
catch (ApiException<AddInstanceGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceGroupApi.AddInstanceGroupsAsResult(new AddInstanceGroupsRequest
{
    XAmzTarget = XAmzTargetAmazonEmrInstanceGroupApi.ElasticMapReduceAddInstanceGroups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddInstanceGroupsRequest](src/AmazonEmr/Requests/InstanceGroupApi/AddInstanceGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[AddInstanceGroupsError](src/AmazonEmr/Errors/AddInstanceGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddInstanceGroupsError&gt;&gt; AddInstanceGroupsAsResult(AddInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInstanceGroups(ListInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides all available details about the instance groups in a cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceGroupApi.ListInstanceGroups(new ListInstanceGroupsRequest
    {
        XAmzTarget = XAmzTargetListInstanceGroups.ElasticMapReduceListInstanceGroups,
    });
}
catch (ApiException<ListInstanceGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceGroupApi.ListInstanceGroupsAsResult(new ListInstanceGroupsRequest
{
    XAmzTarget = XAmzTargetListInstanceGroups.ElasticMapReduceListInstanceGroups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstanceGroupsRequest](src/AmazonEmr/Requests/InstanceGroupApi/ListInstanceGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListInstanceGroupsError](src/AmazonEmr/Errors/ListInstanceGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListInstanceGroupsError&gt;&gt; ListInstanceGroupsAsResult(ListInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyInstanceGroups(ModifyInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

ModifyInstanceGroups modifies the number of nodes and configuration settings of an instance group. The input parameters include the new target instance count for the group and the instance group ID. The call will either succeed or fail atomically.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceGroupApi.ModifyInstanceGroups(new ModifyInstanceGroupsRequest
    {
        XAmzTarget = XAmzTargetModifyInstanceGroups.ElasticMapReduceModifyInstanceGroups,
    });
}
catch (ApiException<ModifyInstanceGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceGroupApi.ModifyInstanceGroupsAsResult(new ModifyInstanceGroupsRequest
{
    XAmzTarget = XAmzTargetModifyInstanceGroups.ElasticMapReduceModifyInstanceGroups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyInstanceGroupsRequest](src/AmazonEmr/Requests/InstanceGroupApi/ModifyInstanceGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ModifyInstanceGroupsError](src/AmazonEmr/Errors/ModifyInstanceGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyInstanceGroupsError&gt;&gt; ModifyInstanceGroupsAsResult(ModifyInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## JobTemplates

> Source: [JobTemplates](src/AmazonEmr/Api/JobTemplates.cs)

<details>
<summary><code>Task&lt;CreateJobTemplateResponse&gt; CreateJobTemplate(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a job template. Job template stores values of StartJobRun API request in a template and can be used to start a job run. Job template allows two use cases: avoid repeating recurring StartJobRun API request values, enforcing certain values in StartJobRun API request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.CreateJobTemplate(new CreateJobTemplateRequest());
    // TODO: Handle 'response' of type CreateJobTemplateResponse
}
catch (ApiException<CreateJobTemplateError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.JobTemplates.CreateJobTemplateAsResult(new CreateJobTemplateRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateJobTemplateResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateJobTemplateRequest](src/AmazonEmr/Requests/JobTemplates/CreateJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateJobTemplateResponse](src/AmazonEmr/Models/CreateJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CreateJobTemplateError](src/AmazonEmr/Errors/CreateJobTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateJobTemplateResponse, CreateJobTemplateError&gt;&gt; CreateJobTemplateAsResult(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteJobTemplateResponse&gt; DeleteJobTemplate(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a job template. Job template stores values of StartJobRun API request in a template and can be used to start a job run. Job template allows two use cases: avoid repeating recurring StartJobRun API request values, enforcing certain values in StartJobRun API request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.DeleteJobTemplate(new DeleteJobTemplateRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type DeleteJobTemplateResponse
}
catch (ApiException<DeleteJobTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.JobTemplates.DeleteJobTemplateAsResult(new DeleteJobTemplateRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteJobTemplateResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobTemplateRequest](src/AmazonEmr/Requests/JobTemplates/DeleteJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteJobTemplateResponse](src/AmazonEmr/Models/DeleteJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DeleteJobTemplateError](src/AmazonEmr/Errors/DeleteJobTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteJobTemplateResponse, DeleteJobTemplateError&gt;&gt; DeleteJobTemplateAsResult(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobTemplateResponse&gt; DescribeJobTemplate(DescribeJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays detailed information about a specified job template. Job template stores values of StartJobRun API request in a template and can be used to start a job run. Job template allows two use cases: avoid repeating recurring StartJobRun API request values, enforcing certain values in StartJobRun API request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.DescribeJobTemplate(new DescribeJobTemplateRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type DescribeJobTemplateResponse
}
catch (ApiException<DescribeJobTemplateError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.JobTemplates.DescribeJobTemplateAsResult(new DescribeJobTemplateRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeJobTemplateResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobTemplateRequest](src/AmazonEmr/Requests/JobTemplates/DescribeJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobTemplateResponse](src/AmazonEmr/Models/DescribeJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeJobTemplateError](src/AmazonEmr/Errors/DescribeJobTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeJobTemplateResponse, DescribeJobTemplateError&gt;&gt; DescribeJobTemplateAsResult(DescribeJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobTemplatesResponse&gt; ListJobTemplates(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists job templates based on a set of parameters. Job template stores values of StartJobRun API request in a template and can be used to start a job run. Job template allows two use cases: avoid repeating recurring StartJobRun API request values, enforcing certain values in StartJobRun API request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.ListJobTemplates(new ListJobTemplatesRequest());
    // TODO: Handle 'response' of type ListJobTemplatesResponse
}
catch (ApiException<ListJobTemplatesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.JobTemplates.ListJobTemplatesAsResult(new ListJobTemplatesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobTemplatesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobTemplatesRequest](src/AmazonEmr/Requests/JobTemplates/ListJobTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobTemplatesResponse](src/AmazonEmr/Models/ListJobTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListJobTemplatesError](src/AmazonEmr/Errors/ListJobTemplatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobTemplatesResponse, ListJobTemplatesError&gt;&gt; ListJobTemplatesAsResult(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobruns

> Source: [Jobruns](src/AmazonEmr/Api/Jobruns.cs)

<details>
<summary><code>Task&lt;CancelJobRunResponse&gt; CancelJobRun(CancelJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a job run. A job run is a unit of work, such as a Spark jar, PySpark script, or SparkSQL query, that you submit to Amazon EMR on EKS.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobruns.CancelJobRun(new CancelJobRunRequest
    {
        Id = "some example string",
        VirtualClusterId = "some example string",
    });
    // TODO: Handle 'response' of type CancelJobRunResponse
}
catch (ApiException<CancelJobRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobruns.CancelJobRunAsResult(new CancelJobRunRequest
{
    Id = "some example string",
    VirtualClusterId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CancelJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelJobRunRequest](src/AmazonEmr/Requests/Jobruns/CancelJobRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelJobRunResponse](src/AmazonEmr/Models/CancelJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CancelJobRunError](src/AmazonEmr/Errors/CancelJobRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CancelJobRunResponse, CancelJobRunError&gt;&gt; CancelJobRunAsResult(CancelJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EmrServerlessCancelJobRunResponse&gt; CancelJobRunAmazonEmrJobrunsApi(CancelJobRunAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a job run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobruns.CancelJobRunAmazonEmrJobrunsApi(new CancelJobRunAmazonEmrJobrunsApiRequest
    {
        ApplicationId = "some example string",
        JobRunId = "some example string",
    });
    // TODO: Handle 'response' of type EmrServerlessCancelJobRunResponse
}
catch (ApiException<CancelJobRunAmazonEmrJobrunsApiError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobruns.CancelJobRunAmazonEmrJobrunsApiAsResult(new CancelJobRunAmazonEmrJobrunsApiRequest
{
    ApplicationId = "some example string",
    JobRunId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type EmrServerlessCancelJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelJobRunAmazonEmrJobrunsApiRequest](src/AmazonEmr/Requests/Jobruns/CancelJobRunAmazonEmrJobrunsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EmrServerlessCancelJobRunResponse](src/AmazonEmr/Models/EmrServerlessCancelJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CancelJobRunAmazonEmrJobrunsApiError](src/AmazonEmr/Errors/CancelJobRunAmazonEmrJobrunsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;EmrServerlessCancelJobRunResponse, CancelJobRunAmazonEmrJobrunsApiError&gt;&gt; CancelJobRunAmazonEmrJobrunsApiAsResult(CancelJobRunAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobRunResponse&gt; DescribeJobRun(DescribeJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays detailed information about a job run. A job run is a unit of work, such as a Spark jar, PySpark script, or SparkSQL query, that you submit to Amazon EMR on EKS.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobruns.DescribeJobRun(new DescribeJobRunRequest
    {
        Id = "some example string",
        VirtualClusterId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeJobRunResponse
}
catch (ApiException<DescribeJobRunError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobruns.DescribeJobRunAsResult(new DescribeJobRunRequest
{
    Id = "some example string",
    VirtualClusterId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobRunRequest](src/AmazonEmr/Requests/Jobruns/DescribeJobRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobRunResponse](src/AmazonEmr/Models/DescribeJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeJobRunError](src/AmazonEmr/Errors/DescribeJobRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeJobRunResponse, DescribeJobRunError&gt;&gt; DescribeJobRunAsResult(DescribeJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobRunResponse&gt; GetJobRun(GetJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays detailed information about a job run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobruns.GetJobRun(new GetJobRunRequest
    {
        ApplicationId = "some example string",
        JobRunId = "some example string",
    });
    // TODO: Handle 'response' of type GetJobRunResponse
}
catch (ApiException<GetJobRunError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobruns.GetJobRunAsResult(new GetJobRunRequest
{
    ApplicationId = "some example string",
    JobRunId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobRunRequest](src/AmazonEmr/Requests/Jobruns/GetJobRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobRunResponse](src/AmazonEmr/Models/GetJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetJobRunError](src/AmazonEmr/Errors/GetJobRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetJobRunResponse, GetJobRunError&gt;&gt; GetJobRunAsResult(GetJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobRunsResponse&gt; ListJobRuns(ListJobRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists job runs based on a set of parameters. A job run is a unit of work, such as a Spark jar, PySpark script, or SparkSQL query, that you submit to Amazon EMR on EKS.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobruns.ListJobRuns(new ListJobRunsRequest
    {
        VirtualClusterId = "some example string",
    });
    // TODO: Handle 'response' of type ListJobRunsResponse
}
catch (ApiException<ListJobRunsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobruns.ListJobRunsAsResult(new ListJobRunsRequest
{
    VirtualClusterId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobRunsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobRunsRequest](src/AmazonEmr/Requests/Jobruns/ListJobRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobRunsResponse](src/AmazonEmr/Models/ListJobRunsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListJobRunsError](src/AmazonEmr/Errors/ListJobRunsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobRunsResponse, ListJobRunsError&gt;&gt; ListJobRunsAsResult(ListJobRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EmrServerlessListJobRunsResponse&gt; ListJobRunsAmazonEmrJobrunsApi(ListJobRunsAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists job runs based on a set of parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobruns.ListJobRunsAmazonEmrJobrunsApi(new ListJobRunsAmazonEmrJobrunsApiRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type EmrServerlessListJobRunsResponse
}
catch (ApiException<ListJobRunsAmazonEmrJobrunsApiError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobruns.ListJobRunsAmazonEmrJobrunsApiAsResult(new ListJobRunsAmazonEmrJobrunsApiRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type EmrServerlessListJobRunsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobRunsAmazonEmrJobrunsApiRequest](src/AmazonEmr/Requests/Jobruns/ListJobRunsAmazonEmrJobrunsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EmrServerlessListJobRunsResponse](src/AmazonEmr/Models/EmrServerlessListJobRunsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListJobRunsAmazonEmrJobrunsApiError](src/AmazonEmr/Errors/ListJobRunsAmazonEmrJobrunsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;EmrServerlessListJobRunsResponse, ListJobRunsAmazonEmrJobrunsApiError&gt;&gt; ListJobRunsAmazonEmrJobrunsApiAsResult(ListJobRunsAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartJobRunResponse&gt; StartJobRun(StartJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a job run. A job run is a unit of work, such as a Spark jar, PySpark script, or SparkSQL query, that you submit to Amazon EMR on EKS.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobruns.StartJobRun(new StartJobRunRequest
    {
        VirtualClusterId = "some example string",
    });
    // TODO: Handle 'response' of type StartJobRunResponse
}
catch (ApiException<StartJobRunError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobruns.StartJobRunAsResult(new StartJobRunRequest
{
    VirtualClusterId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartJobRunRequest](src/AmazonEmr/Requests/Jobruns/StartJobRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartJobRunResponse](src/AmazonEmr/Models/StartJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[StartJobRunError](src/AmazonEmr/Errors/StartJobRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartJobRunResponse, StartJobRunError&gt;&gt; StartJobRunAsResult(StartJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EmrServerlessStartJobRunResponse&gt; StartJobRunAmazonEmrJobrunsApi(StartJobRunAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a job run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobruns.StartJobRunAmazonEmrJobrunsApi(new StartJobRunAmazonEmrJobrunsApiRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type EmrServerlessStartJobRunResponse
}
catch (ApiException<StartJobRunAmazonEmrJobrunsApiError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobruns.StartJobRunAmazonEmrJobrunsApiAsResult(new StartJobRunAmazonEmrJobrunsApiRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type EmrServerlessStartJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartJobRunAmazonEmrJobrunsApiRequest](src/AmazonEmr/Requests/Jobruns/StartJobRunAmazonEmrJobrunsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EmrServerlessStartJobRunResponse](src/AmazonEmr/Models/EmrServerlessStartJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[StartJobRunAmazonEmrJobrunsApiError](src/AmazonEmr/Errors/StartJobRunAmazonEmrJobrunsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;EmrServerlessStartJobRunResponse, StartJobRunAmazonEmrJobrunsApiError&gt;&gt; StartJobRunAmazonEmrJobrunsApiAsResult(StartJobRunAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ManagedScalingPolicyApi

> Source: [ManagedScalingPolicyApi](src/AmazonEmr/Api/ManagedScalingPolicyApi.cs)

<details>
<summary><code>Task GetManagedScalingPolicy(GetManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches the attached managed scaling policy for an Amazon EMR cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ManagedScalingPolicyApi.GetManagedScalingPolicy(new GetManagedScalingPolicyRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrManagedScalingPolicyApi.ElasticMapReduceGetManagedScalingPolicy,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ManagedScalingPolicyApi.GetManagedScalingPolicyAsResult(new GetManagedScalingPolicyRequest
{
    XAmzTarget = XAmzTargetAmazonEmrManagedScalingPolicyApi.ElasticMapReduceGetManagedScalingPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetManagedScalingPolicyRequest](src/AmazonEmr/Requests/ManagedScalingPolicyApi/GetManagedScalingPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonEmr/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; GetManagedScalingPolicyAsResult(GetManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutManagedScalingPolicy(PutManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a managed scaling policy for an Amazon EMR cluster. The managed scaling policy defines the limits for resources, such as Amazon EC2 instances that can be added or terminated from a cluster. The policy only applies to the core and task nodes. The master node cannot be scaled after initial configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ManagedScalingPolicyApi.PutManagedScalingPolicy(new PutManagedScalingPolicyRequest
    {
        XAmzTarget = XAmzTargetPutManagedScalingPolicy.ElasticMapReducePutManagedScalingPolicy,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ManagedScalingPolicyApi.PutManagedScalingPolicyAsResult(new PutManagedScalingPolicyRequest
{
    XAmzTarget = XAmzTargetPutManagedScalingPolicy.ElasticMapReducePutManagedScalingPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutManagedScalingPolicyRequest](src/AmazonEmr/Requests/ManagedScalingPolicyApi/PutManagedScalingPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonEmr/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; PutManagedScalingPolicyAsResult(PutManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveManagedScalingPolicy(RemoveManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a managed scaling policy from a specified Amazon EMR cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ManagedScalingPolicyApi.RemoveManagedScalingPolicy(new RemoveManagedScalingPolicyRequest
    {
        XAmzTarget = XAmzTargetRemoveManagedScalingPolicy.ElasticMapReduceRemoveManagedScalingPolicy,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ManagedScalingPolicyApi.RemoveManagedScalingPolicyAsResult(
    new RemoveManagedScalingPolicyRequest
    {
        XAmzTarget = XAmzTargetRemoveManagedScalingPolicy.ElasticMapReduceRemoveManagedScalingPolicy,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveManagedScalingPolicyRequest](src/AmazonEmr/Requests/ManagedScalingPolicyApi/RemoveManagedScalingPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonEmr/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; RemoveManagedScalingPolicyAsResult(RemoveManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NotebookExecutionApi

> Source: [NotebookExecutionApi](src/AmazonEmr/Api/NotebookExecutionApi.cs)

<details>
<summary><code>Task DescribeNotebookExecution(DescribeNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details of a notebook execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotebookExecutionApi.DescribeNotebookExecution(new DescribeNotebookExecutionRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrNotebookExecutionApi.ElasticMapReduceDescribeNotebookExecution,
    });
}
catch (ApiException<DescribeNotebookExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotebookExecutionApi.DescribeNotebookExecutionAsResult(new DescribeNotebookExecutionRequest
{
    XAmzTarget = XAmzTargetAmazonEmrNotebookExecutionApi.ElasticMapReduceDescribeNotebookExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeNotebookExecutionRequest](src/AmazonEmr/Requests/NotebookExecutionApi/DescribeNotebookExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeNotebookExecutionError](src/AmazonEmr/Errors/DescribeNotebookExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeNotebookExecutionError&gt;&gt; DescribeNotebookExecutionAsResult(DescribeNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListNotebookExecutions(ListNotebookExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides summaries of all notebook executions. You can filter the list based on multiple criteria such as status, time range, and editor id. Returns a maximum of 50 notebook executions and a marker to track the paging of a longer notebook execution list across multiple ListNotebookExecutions calls.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotebookExecutionApi.ListNotebookExecutions(new ListNotebookExecutionsRequest
    {
        XAmzTarget = XAmzTargetListNotebookExecutions.ElasticMapReduceListNotebookExecutions,
    });
}
catch (ApiException<ListNotebookExecutionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotebookExecutionApi.ListNotebookExecutionsAsResult(new ListNotebookExecutionsRequest
{
    XAmzTarget = XAmzTargetListNotebookExecutions.ElasticMapReduceListNotebookExecutions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNotebookExecutionsRequest](src/AmazonEmr/Requests/NotebookExecutionApi/ListNotebookExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListNotebookExecutionsError](src/AmazonEmr/Errors/ListNotebookExecutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListNotebookExecutionsError&gt;&gt; ListNotebookExecutionsAsResult(ListNotebookExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartNotebookExecution(StartNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a notebook execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotebookExecutionApi.StartNotebookExecution(new StartNotebookExecutionRequest
    {
        XAmzTarget = XAmzTargetStartNotebookExecution.ElasticMapReduceStartNotebookExecution,
    });
}
catch (ApiException<StartNotebookExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotebookExecutionApi.StartNotebookExecutionAsResult(new StartNotebookExecutionRequest
{
    XAmzTarget = XAmzTargetStartNotebookExecution.ElasticMapReduceStartNotebookExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNotebookExecutionRequest](src/AmazonEmr/Requests/NotebookExecutionApi/StartNotebookExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[StartNotebookExecutionError](src/AmazonEmr/Errors/StartNotebookExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartNotebookExecutionError&gt;&gt; StartNotebookExecutionAsResult(StartNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopNotebookExecution(StopNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a notebook execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotebookExecutionApi.StopNotebookExecution(new StopNotebookExecutionRequest
    {
        XAmzTarget = XAmzTargetStopNotebookExecution.ElasticMapReduceStopNotebookExecution,
    });
}
catch (ApiException<StopNotebookExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotebookExecutionApi.StopNotebookExecutionAsResult(new StopNotebookExecutionRequest
{
    XAmzTarget = XAmzTargetStopNotebookExecution.ElasticMapReduceStopNotebookExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopNotebookExecutionRequest](src/AmazonEmr/Requests/NotebookExecutionApi/StopNotebookExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[StopNotebookExecutionError](src/AmazonEmr/Errors/StopNotebookExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopNotebookExecutionError&gt;&gt; StopNotebookExecutionAsResult(StopNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonEmr/Api/Operations.cs)

<details>
<summary><code>Task AddJobFlowSteps(AddJobFlowStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

AddJobFlowSteps adds new steps to a running cluster. A maximum of 256 steps are allowed in each job flow. If your cluster is long-running (such as a Hive data warehouse) or complex, you may require more than 256 steps to process your data. You can bypass the 256-step limitation in various ways, including using SSH to connect to the master node and submitting queries directly to the software running on the master node, such as Hive and Hadoop. A step specifies the location of a JAR file stored either on the master node of the cluster or in Amazon S3. Each step is performed by the main function of the main class of the JAR file. The main class can be specified either in the manifest of the JAR or by using the MainFunction parameter of the step. Amazon EMR executes each step in the order listed. For a step to be considered complete, the main function must exit with a zero exit code and all Hadoop jobs started while the step was running must have completed and run successfully. You can only add steps to a cluster that is in one of the following states: STARTING, BOOTSTRAPPING, RUNNING, or WAITING. The string values passed into HadoopJarStep object cannot exceed a total of 10240 charact

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AddJobFlowSteps(new AddJobFlowStepsRequest
    {
        XAmzTarget = XAmzTargetAddJobFlowSteps.ElasticMapReduceAddJobFlowSteps,
    });
}
catch (ApiException<AddJobFlowStepsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AddJobFlowStepsAsResult(new AddJobFlowStepsRequest
{
    XAmzTarget = XAmzTargetAddJobFlowSteps.ElasticMapReduceAddJobFlowSteps,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddJobFlowStepsRequest](src/AmazonEmr/Requests/Operations/AddJobFlowStepsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[AddJobFlowStepsError](src/AmazonEmr/Errors/AddJobFlowStepsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddJobFlowStepsError&gt;&gt; AddJobFlowStepsAsResult(AddJobFlowStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddTags(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to an Amazon EMR resource, such as a cluster or an Amazon EMR Studio. Tags make it easier to associate resources in various ways, such as grouping clusters to track your Amazon EMR resource allocation costs. For more information, see Tag Clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AddTags(new AddTagsRequest { XAmzTarget = XAmzTargetAddTags.ElasticMapReduceAddTags });
}
catch (ApiException<AddTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AddTagsAsResult(new AddTagsRequest
{
    XAmzTarget = XAmzTargetAddTags.ElasticMapReduceAddTags,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsRequest](src/AmazonEmr/Requests/Operations/AddTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[AddTagsError](src/AmazonEmr/Errors/AddTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddTagsError&gt;&gt; AddTagsAsResult(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePersistentAppUi(CreatePersistentAppUiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a persistent application user interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreatePersistentAppUi(new CreatePersistentAppUiRequest
    {
        XAmzTarget = XAmzTargetCreatePersistentAppUi.ElasticMapReduceCreatePersistentAppUi,
    });
}
catch (ApiException<CreatePersistentAppUiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreatePersistentAppUiAsResult(new CreatePersistentAppUiRequest
{
    XAmzTarget = XAmzTargetCreatePersistentAppUi.ElasticMapReduceCreatePersistentAppUi,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePersistentAppUiRequest](src/AmazonEmr/Requests/Operations/CreatePersistentAppUiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CreatePersistentAppUiError](src/AmazonEmr/Errors/CreatePersistentAppUiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePersistentAppUiError&gt;&gt; CreatePersistentAppUiAsResult(CreatePersistentAppUiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeJobFlows(DescribeJobFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API is no longer supported and will eventually be removed. We recommend you use ListClusters, DescribeCluster, ListSteps, ListInstanceGroups and ListBootstrapActions instead. DescribeJobFlows returns a list of job flows that match all of the supplied parameters. The parameters can include a list of job flow IDs, job flow states, and restrictions on job flow creation date and time. Regardless of supplied parameters, only job flows created within the last two months are returned. If no parameters are supplied, then job flows matching either of the following criteria are returned: Job flows created and completed in the last two weeks Job flows created within the last two months that are in one of the following states: RUNNING, WAITING, SHUTTING_DOWN, STARTING Amazon EMR can return a maximum of 512 job flow descriptions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeJobFlows(new DescribeJobFlowsRequest
    {
        XAmzTarget = XAmzTargetDescribeJobFlows.ElasticMapReduceDescribeJobFlows,
    });
}
catch (ApiException<DescribeJobFlowsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeJobFlowsAsResult(new DescribeJobFlowsRequest
{
    XAmzTarget = XAmzTargetDescribeJobFlows.ElasticMapReduceDescribeJobFlows,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobFlowsRequest](src/AmazonEmr/Requests/Operations/DescribeJobFlowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeJobFlowsError](src/AmazonEmr/Errors/DescribeJobFlowsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeJobFlowsError&gt;&gt; DescribeJobFlowsAsResult(DescribeJobFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePersistentAppUi(DescribePersistentAppUiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a persistent application user interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribePersistentAppUi(new DescribePersistentAppUiRequest
    {
        XAmzTarget = XAmzTargetDescribePersistentAppUi.ElasticMapReduceDescribePersistentAppUi,
    });
}
catch (ApiException<DescribePersistentAppUiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribePersistentAppUiAsResult(new DescribePersistentAppUiRequest
{
    XAmzTarget = XAmzTargetDescribePersistentAppUi.ElasticMapReduceDescribePersistentAppUi,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePersistentAppUiRequest](src/AmazonEmr/Requests/Operations/DescribePersistentAppUiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribePersistentAppUiError](src/AmazonEmr/Errors/DescribePersistentAppUiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribePersistentAppUiError&gt;&gt; DescribePersistentAppUiAsResult(DescribePersistentAppUiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReleaseLabel(DescribeReleaseLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides Amazon EMR release label details, such as the releases available the Region where the API request is run, and the available applications for a specific Amazon EMR release label. Can also list Amazon EMR releases that support a specified version of Spark.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeReleaseLabel(new DescribeReleaseLabelRequest
    {
        XAmzTarget = XAmzTargetDescribeReleaseLabel.ElasticMapReduceDescribeReleaseLabel,
    });
}
catch (ApiException<DescribeReleaseLabelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeReleaseLabelAsResult(new DescribeReleaseLabelRequest
{
    XAmzTarget = XAmzTargetDescribeReleaseLabel.ElasticMapReduceDescribeReleaseLabel,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReleaseLabelRequest](src/AmazonEmr/Requests/Operations/DescribeReleaseLabelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeReleaseLabelError](src/AmazonEmr/Errors/DescribeReleaseLabelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReleaseLabelError&gt;&gt; DescribeReleaseLabelAsResult(DescribeReleaseLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetBlockPublicAccessConfiguration(GetBlockPublicAccessConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the Amazon EMR block public access configuration for your Amazon Web Services account in the current Region. For more information see Configure Block Public Access for Amazon EMR in the Amazon EMR Management Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetBlockPublicAccessConfiguration(new GetBlockPublicAccessConfigurationRequest
    {
        XAmzTarget = XAmzTargetGetBlockPublicAccessConfiguration.ElasticMapReduceGetBlockPublicAccessConfiguration,
    });
}
catch (ApiException<GetBlockPublicAccessConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetBlockPublicAccessConfigurationAsResult(
    new GetBlockPublicAccessConfigurationRequest
    {
        XAmzTarget = XAmzTargetGetBlockPublicAccessConfiguration.ElasticMapReduceGetBlockPublicAccessConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBlockPublicAccessConfigurationRequest](src/AmazonEmr/Requests/Operations/GetBlockPublicAccessConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetBlockPublicAccessConfigurationError](src/AmazonEmr/Errors/GetBlockPublicAccessConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetBlockPublicAccessConfigurationError&gt;&gt; GetBlockPublicAccessConfigurationAsResult(GetBlockPublicAccessConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetClusterSessionCredentials(GetClusterSessionCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides temporary, HTTP basic credentials that are associated with a given runtime IAM role and used by a cluster with fine-grained access control activated. You can use these credentials to connect to cluster endpoints that support username and password authentication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetClusterSessionCredentials(new GetClusterSessionCredentialsRequest
    {
        XAmzTarget = XAmzTargetGetClusterSessionCredentials.ElasticMapReduceGetClusterSessionCredentials,
    });
}
catch (ApiException<GetClusterSessionCredentialsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetClusterSessionCredentialsAsResult(new GetClusterSessionCredentialsRequest
{
    XAmzTarget = XAmzTargetGetClusterSessionCredentials.ElasticMapReduceGetClusterSessionCredentials,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClusterSessionCredentialsRequest](src/AmazonEmr/Requests/Operations/GetClusterSessionCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetClusterSessionCredentialsError](src/AmazonEmr/Errors/GetClusterSessionCredentialsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetClusterSessionCredentialsError&gt;&gt; GetClusterSessionCredentialsAsResult(GetClusterSessionCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDashboardForJobRunResponse&gt; GetDashboardForJobRun(GetDashboardForJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and returns a URL that you can use to access the application UIs for a job run. For jobs in a running state, the application UI is a live user interface such as the Spark or Tez web UI. For completed jobs, the application UI is a persistent application user interface such as the Spark History Server or persistent Tez UI. The URL is valid for one hour after you generate it. To access the application UI after that hour elapses, you must invoke the API again to generate a new URL.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDashboardForJobRun(new GetDashboardForJobRunRequest
    {
        ApplicationId = "some example string",
        JobRunId = "some example string",
    });
    // TODO: Handle 'response' of type GetDashboardForJobRunResponse
}
catch (ApiException<GetDashboardForJobRunError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetDashboardForJobRunAsResult(new GetDashboardForJobRunRequest
{
    ApplicationId = "some example string",
    JobRunId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDashboardForJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDashboardForJobRunRequest](src/AmazonEmr/Requests/Operations/GetDashboardForJobRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDashboardForJobRunResponse](src/AmazonEmr/Models/GetDashboardForJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetDashboardForJobRunError](src/AmazonEmr/Errors/GetDashboardForJobRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDashboardForJobRunResponse, GetDashboardForJobRunError&gt;&gt; GetDashboardForJobRunAsResult(GetDashboardForJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetManagedEndpointSessionCredentialsResponse&gt; GetManagedEndpointSessionCredentials(GetManagedEndpointSessionCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generate a session token to connect to a managed endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetManagedEndpointSessionCredentials(
        new GetManagedEndpointSessionCredentialsRequest
        {
            EndpointIdentifier = "some example string",
            VirtualClusterIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type GetManagedEndpointSessionCredentialsResponse
}
catch (ApiException<GetManagedEndpointSessionCredentialsError> ex)
{
    if (ex.Error.TryGetRequestThrottledException(out var error))
    {
        // TODO: Handle 'error' of type RequestThrottledException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetManagedEndpointSessionCredentialsAsResult(
    new GetManagedEndpointSessionCredentialsRequest
    {
        EndpointIdentifier = "some example string",
        VirtualClusterIdentifier = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetManagedEndpointSessionCredentialsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRequestThrottledException(out var payload))
    {
        // TODO: Handle 'payload' of type RequestThrottledException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetManagedEndpointSessionCredentialsRequest](src/AmazonEmr/Requests/Operations/GetManagedEndpointSessionCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetManagedEndpointSessionCredentialsResponse](src/AmazonEmr/Models/GetManagedEndpointSessionCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetManagedEndpointSessionCredentialsError](src/AmazonEmr/Errors/GetManagedEndpointSessionCredentialsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetManagedEndpointSessionCredentialsResponse, GetManagedEndpointSessionCredentialsError&gt;&gt; GetManagedEndpointSessionCredentialsAsResult(GetManagedEndpointSessionCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetOnClusterAppUiPresignedUrl(GetOnClusterAppUiPresignedUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The presigned URL properties for the cluster's application user interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetOnClusterAppUiPresignedUrl(new GetOnClusterAppUiPresignedUrlRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrOperationsApi.ElasticMapReduceGetOnClusterAppUiPresignedUrl,
    });
}
catch (ApiException<GetOnClusterAppUiPresignedUrlError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetOnClusterAppUiPresignedUrlAsResult(new GetOnClusterAppUiPresignedUrlRequest
{
    XAmzTarget = XAmzTargetAmazonEmrOperationsApi.ElasticMapReduceGetOnClusterAppUiPresignedUrl,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOnClusterAppUiPresignedUrlRequest](src/AmazonEmr/Requests/Operations/GetOnClusterAppUiPresignedUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetOnClusterAppUiPresignedUrlError](src/AmazonEmr/Errors/GetOnClusterAppUiPresignedUrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetOnClusterAppUiPresignedUrlError&gt;&gt; GetOnClusterAppUiPresignedUrlAsResult(GetOnClusterAppUiPresignedUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPersistentAppUiPresignedUrl(GetPersistentAppUiPresignedUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The presigned URL properties for the cluster's application user interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetPersistentAppUiPresignedUrl(new GetPersistentAppUiPresignedUrlRequest
    {
        XAmzTarget = XAmzTargetGetPersistentAppUiPresignedUrl.ElasticMapReduceGetPersistentAppUiPresignedUrl,
    });
}
catch (ApiException<GetPersistentAppUiPresignedUrlError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetPersistentAppUiPresignedUrlAsResult(new GetPersistentAppUiPresignedUrlRequest
{
    XAmzTarget = XAmzTargetGetPersistentAppUiPresignedUrl.ElasticMapReduceGetPersistentAppUiPresignedUrl,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPersistentAppUiPresignedUrlRequest](src/AmazonEmr/Requests/Operations/GetPersistentAppUiPresignedUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetPersistentAppUiPresignedUrlError](src/AmazonEmr/Errors/GetPersistentAppUiPresignedUrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPersistentAppUiPresignedUrlError&gt;&gt; GetPersistentAppUiPresignedUrlAsResult(GetPersistentAppUiPresignedUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourceDashboardResponse&gt; GetResourceDashboard(GetResourceDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a URL that you can use to access the application UIs for a specified resource, such as a session. For resources in a running state, the application UI is a live user interface such as the Spark web UI. For terminated resources, the application UI is a persistent application user interface such as the Spark History Server. The URL is valid for one hour after you generate it. To access the application UI after that hour elapses, you must invoke the API again to generate a new URL.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetResourceDashboard(new GetResourceDashboardRequest
    {
        ApplicationId = "some example string",
        ResourceId = "some example string",
        ResourceType = "some example string",
    });
    // TODO: Handle 'response' of type GetResourceDashboardResponse
}
catch (ApiException<GetResourceDashboardError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetResourceDashboardAsResult(new GetResourceDashboardRequest
{
    ApplicationId = "some example string",
    ResourceId = "some example string",
    ResourceType = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetResourceDashboardResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceDashboardRequest](src/AmazonEmr/Requests/Operations/GetResourceDashboardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourceDashboardResponse](src/AmazonEmr/Models/GetResourceDashboardResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetResourceDashboardError](src/AmazonEmr/Errors/GetResourceDashboardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetResourceDashboardResponse, GetResourceDashboardError&gt;&gt; GetResourceDashboardAsResult(GetResourceDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSessionEndpoint2(GetSessionEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the Spark Connect endpoint URL and a time-limited authentication token for the specified session. Use the endpoint and token to connect a PySpark client to the session. Call this operation again when the token expires to obtain a new one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetSessionEndpoint2(new GetSessionEndpoint2Request
    {
        XAmzTarget = XAmzTargetGetSessionEndpoint.ElasticMapReduceGetSessionEndpoint,
    });
}
catch (ApiException<GetSessionEndpoint2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSessionEndpoint2AsResult(new GetSessionEndpoint2Request
{
    XAmzTarget = XAmzTargetGetSessionEndpoint.ElasticMapReduceGetSessionEndpoint,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionEndpoint2Request](src/AmazonEmr/Requests/Operations/GetSessionEndpoint2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetSessionEndpoint2Error](src/AmazonEmr/Errors/GetSessionEndpoint2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetSessionEndpoint2Error&gt;&gt; GetSessionEndpoint2AsResult(GetSessionEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSessionEndpointResponse&gt; GetSessionEndpointAmazonEmrOperationsApi(GetSessionEndpointAmazonEmrOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the session endpoint URL and a time-limited authentication token for the specified session. Use the endpoint and token to connect a client to the session. Call this operation again when the authentication token expires to obtain a new token.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSessionEndpointAmazonEmrOperationsApi(
        new GetSessionEndpointAmazonEmrOperationsApiRequest
        {
            ApplicationId = "some example string",
            SessionId = "some example string",
        });
    // TODO: Handle 'response' of type GetSessionEndpointResponse
}
catch (ApiException<GetSessionEndpointAmazonEmrOperationsApiError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSessionEndpointAmazonEmrOperationsApiAsResult(
    new GetSessionEndpointAmazonEmrOperationsApiRequest
    {
        ApplicationId = "some example string",
        SessionId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSessionEndpointResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionEndpointAmazonEmrOperationsApiRequest](src/AmazonEmr/Requests/Operations/GetSessionEndpointAmazonEmrOperationsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSessionEndpointResponse](src/AmazonEmr/Models/GetSessionEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetSessionEndpointAmazonEmrOperationsApiError](src/AmazonEmr/Errors/GetSessionEndpointAmazonEmrOperationsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSessionEndpointResponse, GetSessionEndpointAmazonEmrOperationsApiError&gt;&gt; GetSessionEndpointAmazonEmrOperationsApiAsResult(GetSessionEndpointAmazonEmrOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListBootstrapActions(ListBootstrapActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides information about the bootstrap actions associated with a cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListBootstrapActions(new ListBootstrapActionsRequest
    {
        XAmzTarget = XAmzTargetListBootstrapActions.ElasticMapReduceListBootstrapActions,
    });
}
catch (ApiException<ListBootstrapActionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListBootstrapActionsAsResult(new ListBootstrapActionsRequest
{
    XAmzTarget = XAmzTargetListBootstrapActions.ElasticMapReduceListBootstrapActions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBootstrapActionsRequest](src/AmazonEmr/Requests/Operations/ListBootstrapActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListBootstrapActionsError](src/AmazonEmr/Errors/ListBootstrapActionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListBootstrapActionsError&gt;&gt; ListBootstrapActionsAsResult(ListBootstrapActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInstances(ListInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides information for all active Amazon EC2 instances and Amazon EC2 instances terminated in the last 30 days, up to a maximum of 2,000. Amazon EC2 instances in any of the following states are considered active: AWAITING_FULFILLMENT, PROVISIONING, BOOTSTRAPPING, RUNNING.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListInstances(new ListInstancesRequest
    {
        XAmzTarget = XAmzTargetListInstances.ElasticMapReduceListInstances,
    });
}
catch (ApiException<ListInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListInstancesAsResult(new ListInstancesRequest
{
    XAmzTarget = XAmzTargetListInstances.ElasticMapReduceListInstances,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstancesRequest](src/AmazonEmr/Requests/Operations/ListInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListInstancesError](src/AmazonEmr/Errors/ListInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListInstancesError&gt;&gt; ListInstancesAsResult(ListInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobRunAttemptsResponse&gt; ListJobRunAttempts(ListJobRunAttemptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all attempt of a job run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListJobRunAttempts(new ListJobRunAttemptsRequest
    {
        ApplicationId = "some example string",
        JobRunId = "some example string",
    });
    // TODO: Handle 'response' of type ListJobRunAttemptsResponse
}
catch (ApiException<ListJobRunAttemptsError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListJobRunAttemptsAsResult(new ListJobRunAttemptsRequest
{
    ApplicationId = "some example string",
    JobRunId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobRunAttemptsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobRunAttemptsRequest](src/AmazonEmr/Requests/Operations/ListJobRunAttemptsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobRunAttemptsResponse](src/AmazonEmr/Models/ListJobRunAttemptsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListJobRunAttemptsError](src/AmazonEmr/Errors/ListJobRunAttemptsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobRunAttemptsResponse, ListJobRunAttemptsError&gt;&gt; ListJobRunAttemptsAsResult(ListJobRunAttemptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListReleaseLabels(ListReleaseLabelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves release labels of Amazon EMR services in the Region where the API is called.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListReleaseLabels(new ListReleaseLabelsRequest
    {
        XAmzTarget = XAmzTargetListReleaseLabels.ElasticMapReduceListReleaseLabels,
    });
}
catch (ApiException<ListReleaseLabelsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListReleaseLabelsAsResult(new ListReleaseLabelsRequest
{
    XAmzTarget = XAmzTargetListReleaseLabels.ElasticMapReduceListReleaseLabels,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReleaseLabelsRequest](src/AmazonEmr/Requests/Operations/ListReleaseLabelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListReleaseLabelsError](src/AmazonEmr/Errors/ListReleaseLabelsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListReleaseLabelsError&gt;&gt; ListReleaseLabelsAsResult(ListReleaseLabelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSupportedInstanceTypes(ListSupportedInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of the instance types that Amazon EMR supports. You can filter the list by Amazon Web Services Region and Amazon EMR release.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListSupportedInstanceTypes(new ListSupportedInstanceTypesRequest
    {
        XAmzTarget = XAmzTargetListSupportedInstanceTypes.ElasticMapReduceListSupportedInstanceTypes,
    });
}
catch (ApiException<ListSupportedInstanceTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListSupportedInstanceTypesAsResult(new ListSupportedInstanceTypesRequest
{
    XAmzTarget = XAmzTargetListSupportedInstanceTypes.ElasticMapReduceListSupportedInstanceTypes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSupportedInstanceTypesRequest](src/AmazonEmr/Requests/Operations/ListSupportedInstanceTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListSupportedInstanceTypesError](src/AmazonEmr/Errors/ListSupportedInstanceTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSupportedInstanceTypesError&gt;&gt; ListSupportedInstanceTypesAsResult(ListSupportedInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAutoScalingPolicy(PutAutoScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an automatic scaling policy for a core instance group or task instance group in an Amazon EMR cluster. The automatic scaling policy defines how an instance group dynamically adds and terminates Amazon EC2 instances in response to the value of a CloudWatch metric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutAutoScalingPolicy(new PutAutoScalingPolicyRequest
    {
        XAmzTarget = XAmzTargetPutAutoScalingPolicy.ElasticMapReducePutAutoScalingPolicy,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutAutoScalingPolicyAsResult(new PutAutoScalingPolicyRequest
{
    XAmzTarget = XAmzTargetPutAutoScalingPolicy.ElasticMapReducePutAutoScalingPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAutoScalingPolicyRequest](src/AmazonEmr/Requests/Operations/PutAutoScalingPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonEmr/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; PutAutoScalingPolicyAsResult(PutAutoScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutBlockPublicAccessConfiguration(PutBlockPublicAccessConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an Amazon EMR block public access configuration for your Amazon Web Services account in the current Region. For more information see Configure Block Public Access for Amazon EMR in the Amazon EMR Management Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutBlockPublicAccessConfiguration(new PutBlockPublicAccessConfigurationRequest
    {
        XAmzTarget = XAmzTargetPutBlockPublicAccessConfiguration.ElasticMapReducePutBlockPublicAccessConfiguration,
    });
}
catch (ApiException<PutBlockPublicAccessConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutBlockPublicAccessConfigurationAsResult(
    new PutBlockPublicAccessConfigurationRequest
    {
        XAmzTarget = XAmzTargetPutBlockPublicAccessConfiguration.ElasticMapReducePutBlockPublicAccessConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutBlockPublicAccessConfigurationRequest](src/AmazonEmr/Requests/Operations/PutBlockPublicAccessConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[PutBlockPublicAccessConfigurationError](src/AmazonEmr/Errors/PutBlockPublicAccessConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutBlockPublicAccessConfigurationError&gt;&gt; PutBlockPublicAccessConfigurationAsResult(PutBlockPublicAccessConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveAutoScalingPolicy(RemoveAutoScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an automatic scaling policy from a specified instance group within an Amazon EMR cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemoveAutoScalingPolicy(new RemoveAutoScalingPolicyRequest
    {
        XAmzTarget = XAmzTargetRemoveAutoScalingPolicy.ElasticMapReduceRemoveAutoScalingPolicy,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveAutoScalingPolicyAsResult(new RemoveAutoScalingPolicyRequest
{
    XAmzTarget = XAmzTargetRemoveAutoScalingPolicy.ElasticMapReduceRemoveAutoScalingPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveAutoScalingPolicyRequest](src/AmazonEmr/Requests/Operations/RemoveAutoScalingPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonEmr/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; RemoveAutoScalingPolicyAsResult(RemoveAutoScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTags(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from an Amazon EMR resource, such as a cluster or Amazon EMR Studio. Tags make it easier to associate resources in various ways, such as grouping clusters to track your Amazon EMR resource allocation costs. For more information, see Tag Clusters. The following example removes the stack tag with value Prod from a cluster:

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemoveTags(new RemoveTagsRequest
    {
        XAmzTarget = XAmzTargetRemoveTags.ElasticMapReduceRemoveTags,
    });
}
catch (ApiException<RemoveTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveTagsAsResult(new RemoveTagsRequest
{
    XAmzTarget = XAmzTargetRemoveTags.ElasticMapReduceRemoveTags,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsRequest](src/AmazonEmr/Requests/Operations/RemoveTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsError](src/AmazonEmr/Errors/RemoveTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveTagsError&gt;&gt; RemoveTagsAsResult(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RunJobFlow2(RunJobFlow2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

RunJobFlow creates and starts running a new cluster (job flow). The cluster runs the steps specified. After the steps complete, the cluster stops and the HDFS partition is lost. To prevent loss of data, configure the last step of the job flow to store results in Amazon S3. If the JobFlowInstancesConfig KeepJobFlowAliveWhenNoSteps parameter is set to TRUE, the cluster transitions to the WAITING state rather than shutting down after the steps have completed. For additional protection, you can set the JobFlowInstancesConfig TerminationProtected parameter to TRUE to lock the cluster and prevent it from being terminated by API call, user intervention, or in the event of a job flow error. A maximum of 256 steps are allowed in each job flow. If your cluster is long-running (such as a Hive data warehouse) or complex, you may require more than 256 steps to process your data. You can bypass the 256-step limitation in various ways, including using the SSH shell to connect to the master node and submitting queries directly to the software running on the master node, such as Hive and Hadoop. For long-running clusters, we recommend that you periodically store your results. The instance fleets co

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RunJobFlow2(new RunJobFlow2Request
    {
        XAmzTarget = XAmzTargetRunJobFlow.ElasticMapReduceRunJobFlow,
    });
}
catch (ApiException<RunJobFlow2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RunJobFlow2AsResult(new RunJobFlow2Request
{
    XAmzTarget = XAmzTargetRunJobFlow.ElasticMapReduceRunJobFlow,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RunJobFlow2Request](src/AmazonEmr/Requests/Operations/RunJobFlow2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RunJobFlow2Error](src/AmazonEmr/Errors/RunJobFlow2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RunJobFlow2Error&gt;&gt; RunJobFlow2AsResult(RunJobFlow2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetKeepJobFlowAliveWhenNoSteps(SetKeepJobFlowAliveWhenNoStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can use the SetKeepJobFlowAliveWhenNoSteps to configure a cluster (job flow) to terminate after the step execution, i.e., all your steps are executed. If you want a transient cluster that shuts down after the last of the current executing steps are completed, you can configure SetKeepJobFlowAliveWhenNoSteps to false. If you want a long running cluster, configure SetKeepJobFlowAliveWhenNoSteps to true. For more information, see Managing Cluster Termination in the Amazon EMR Management Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetKeepJobFlowAliveWhenNoSteps(new SetKeepJobFlowAliveWhenNoStepsRequest
    {
        XAmzTarget = XAmzTargetSetKeepJobFlowAliveWhenNoSteps.ElasticMapReduceSetKeepJobFlowAliveWhenNoSteps,
    });
}
catch (ApiException<SetKeepJobFlowAliveWhenNoStepsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetKeepJobFlowAliveWhenNoStepsAsResult(new SetKeepJobFlowAliveWhenNoStepsRequest
{
    XAmzTarget = XAmzTargetSetKeepJobFlowAliveWhenNoSteps.ElasticMapReduceSetKeepJobFlowAliveWhenNoSteps,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetKeepJobFlowAliveWhenNoStepsRequest](src/AmazonEmr/Requests/Operations/SetKeepJobFlowAliveWhenNoStepsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[SetKeepJobFlowAliveWhenNoStepsError](src/AmazonEmr/Errors/SetKeepJobFlowAliveWhenNoStepsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetKeepJobFlowAliveWhenNoStepsError&gt;&gt; SetKeepJobFlowAliveWhenNoStepsAsResult(SetKeepJobFlowAliveWhenNoStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetTerminationProtection(SetTerminationProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

SetTerminationProtection locks a cluster (job flow) so the Amazon EC2 instances in the cluster cannot be terminated by user intervention, an API call, or in the event of a job-flow error. The cluster still terminates upon successful completion of the job flow. Calling SetTerminationProtection on a cluster is similar to calling the Amazon EC2 DisableAPITermination API on all Amazon EC2 instances in a cluster. SetTerminationProtection is used to prevent accidental termination of a cluster and to ensure that in the event of an error, the instances persist so that you can recover any data stored in their ephemeral instance storage. To terminate a cluster that has been locked by setting SetTerminationProtection to true, you must first unlock the job flow by a subsequent call to SetTerminationProtection in which you set the value to false. For more information, see Managing Cluster Termination in the Amazon EMR Management Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetTerminationProtection(new SetTerminationProtectionRequest
    {
        XAmzTarget = XAmzTargetSetTerminationProtection.ElasticMapReduceSetTerminationProtection,
    });
}
catch (ApiException<SetTerminationProtectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetTerminationProtectionAsResult(new SetTerminationProtectionRequest
{
    XAmzTarget = XAmzTargetSetTerminationProtection.ElasticMapReduceSetTerminationProtection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetTerminationProtectionRequest](src/AmazonEmr/Requests/Operations/SetTerminationProtectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[SetTerminationProtectionError](src/AmazonEmr/Errors/SetTerminationProtectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetTerminationProtectionError&gt;&gt; SetTerminationProtectionAsResult(SetTerminationProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetUnhealthyNodeReplacement(SetUnhealthyNodeReplacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specify whether to enable unhealthy node replacement, which lets Amazon EMR gracefully replace core nodes on a cluster if any nodes become unhealthy. For example, a node becomes unhealthy if disk usage is above 90%. If unhealthy node replacement is on and TerminationProtected are off, Amazon EMR immediately terminates the unhealthy core nodes. To use unhealthy node replacement and retain unhealthy core nodes, use to turn on termination protection. In such cases, Amazon EMR adds the unhealthy nodes to a denylist, reducing job interruptions and failures. If unhealthy node replacement is on, Amazon EMR notifies YARN and other applications on the cluster to stop scheduling tasks with these nodes, moves the data, and then terminates the nodes. For more information, see graceful node replacement in the Amazon EMR Management Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetUnhealthyNodeReplacement(new SetUnhealthyNodeReplacementRequest
    {
        XAmzTarget = XAmzTargetSetUnhealthyNodeReplacement.ElasticMapReduceSetUnhealthyNodeReplacement,
    });
}
catch (ApiException<SetUnhealthyNodeReplacementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetUnhealthyNodeReplacementAsResult(new SetUnhealthyNodeReplacementRequest
{
    XAmzTarget = XAmzTargetSetUnhealthyNodeReplacement.ElasticMapReduceSetUnhealthyNodeReplacement,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetUnhealthyNodeReplacementRequest](src/AmazonEmr/Requests/Operations/SetUnhealthyNodeReplacementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[SetUnhealthyNodeReplacementError](src/AmazonEmr/Errors/SetUnhealthyNodeReplacementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetUnhealthyNodeReplacementError&gt;&gt; SetUnhealthyNodeReplacementAsResult(SetUnhealthyNodeReplacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetVisibleToAllUsers(SetVisibleToAllUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The SetVisibleToAllUsers parameter is no longer supported. Your cluster may be visible to all users in your account. To restrict cluster access using an IAM policy, see Identity and Access Management for Amazon EMR. Sets the Cluster$VisibleToAllUsers value for an Amazon EMR cluster. When true, IAM principals in the Amazon Web Services account can perform Amazon EMR cluster actions that their IAM policies allow. When false, only the IAM principal that created the cluster and the Amazon Web Services account root user can perform Amazon EMR actions on the cluster, regardless of IAM permissions policies attached to other IAM principals. This action works on running clusters. When you create a cluster, use the RunJobFlowInput$VisibleToAllUsers parameter. For more information, see Understanding the Amazon EMR Cluster VisibleToAllUsers Setting in the Amazon EMR Management Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetVisibleToAllUsers(new SetVisibleToAllUsersRequest
    {
        XAmzTarget = XAmzTargetSetVisibleToAllUsers.ElasticMapReduceSetVisibleToAllUsers,
    });
}
catch (ApiException<SetVisibleToAllUsersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetVisibleToAllUsersAsResult(new SetVisibleToAllUsersRequest
{
    XAmzTarget = XAmzTargetSetVisibleToAllUsers.ElasticMapReduceSetVisibleToAllUsers,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetVisibleToAllUsersRequest](src/AmazonEmr/Requests/Operations/SetVisibleToAllUsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[SetVisibleToAllUsersError](src/AmazonEmr/Errors/SetVisibleToAllUsersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetVisibleToAllUsersError&gt;&gt; SetVisibleToAllUsersAsResult(SetVisibleToAllUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartApplication(StartApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a specified application and initializes initial capacity if configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartApplication(new StartApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartApplicationError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartApplicationAsResult(new StartApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartApplicationRequest](src/AmazonEmr/Requests/Operations/StartApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[StartApplicationError](src/AmazonEmr/Errors/StartApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StartApplicationError&gt;&gt; StartApplicationAsResult(StartApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopApplication(StopApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a specified application and releases initial capacity if configured. All scheduled and running jobs must be completed or cancelled before stopping an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopApplication(new StopApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopApplicationError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopApplicationAsResult(new StopApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopApplicationRequest](src/AmazonEmr/Requests/Operations/StopApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[StopApplicationError](src/AmazonEmr/Errors/StopApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StopApplicationError&gt;&gt; StopApplicationAsResult(StopApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TerminateJobFlows(TerminateJobFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TerminateJobFlows shuts a list of clusters (job flows) down. When a job flow is shut down, any step not yet completed is canceled and the Amazon EC2 instances on which the cluster is running are stopped. Any log files not already saved are uploaded to Amazon S3 if a LogUri was specified when the cluster was created. The maximum number of clusters allowed is 10. The call to TerminateJobFlows is asynchronous. Depending on the configuration of the cluster, it may take up to 1-5 minutes for the cluster to completely terminate and release allocated resources, such as Amazon EC2 instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TerminateJobFlows(new TerminateJobFlowsRequest
    {
        XAmzTarget = XAmzTargetTerminateJobFlows.ElasticMapReduceTerminateJobFlows,
    });
}
catch (ApiException<TerminateJobFlowsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TerminateJobFlowsAsResult(new TerminateJobFlowsRequest
{
    XAmzTarget = XAmzTargetTerminateJobFlows.ElasticMapReduceTerminateJobFlows,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TerminateJobFlowsRequest](src/AmazonEmr/Requests/Operations/TerminateJobFlowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[TerminateJobFlowsError](src/AmazonEmr/Errors/TerminateJobFlowsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TerminateJobFlowsError&gt;&gt; TerminateJobFlowsAsResult(TerminateJobFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TerminateSession(TerminateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Terminates an active session. After you call this operation, the session enters the TERMINATING state and then transitions to TERMINATED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TerminateSession(new TerminateSessionRequest
    {
        XAmzTarget = XAmzTargetTerminateSession.ElasticMapReduceTerminateSession,
    });
}
catch (ApiException<TerminateSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TerminateSessionAsResult(new TerminateSessionRequest
{
    XAmzTarget = XAmzTargetTerminateSession.ElasticMapReduceTerminateSession,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TerminateSessionRequest](src/AmazonEmr/Requests/Operations/TerminateSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[TerminateSessionError](src/AmazonEmr/Errors/TerminateSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TerminateSessionError&gt;&gt; TerminateSessionAsResult(TerminateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecurityConfigurationApi

> Source: [SecurityConfigurationApi](src/AmazonEmr/Api/SecurityConfigurationApi.cs)

<details>
<summary><code>Task CreateSecurityConfiguration(CreateSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a security configuration, which is stored in the service and can be specified when a cluster is created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityConfigurationApi.CreateSecurityConfiguration(new CreateSecurityConfigurationRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrSecurityConfigurationApi.ElasticMapReduceCreateSecurityConfiguration,
    });
}
catch (ApiException<CreateSecurityConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SecurityConfigurationApi.CreateSecurityConfigurationAsResult(
    new CreateSecurityConfigurationRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrSecurityConfigurationApi.ElasticMapReduceCreateSecurityConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSecurityConfigurationRequest](src/AmazonEmr/Requests/SecurityConfigurationApi/CreateSecurityConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CreateSecurityConfigurationError](src/AmazonEmr/Errors/CreateSecurityConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateSecurityConfigurationError&gt;&gt; CreateSecurityConfigurationAsResult(CreateSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSecurityConfigurationResponse&gt; CreateSecurityConfigurationAmazonEmrSecurityConfigurationApi(CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a security configuration. Security configurations in Amazon EMR on EKS are templates for different security setups. You can use security configurations to configure the Lake Formation integration setup. You can also create a security configuration to re-use a security setup each time you create a virtual cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityConfigurationApi.CreateSecurityConfigurationAmazonEmrSecurityConfigurationApi(
        new CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest());
    // TODO: Handle 'response' of type CreateSecurityConfigurationResponse
}
catch (ApiException<CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SecurityConfigurationApi.CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiAsResult(
    new CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSecurityConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest](src/AmazonEmr/Requests/SecurityConfigurationApi/CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSecurityConfigurationResponse](src/AmazonEmr/Models/CreateSecurityConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError](src/AmazonEmr/Errors/CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSecurityConfigurationResponse, CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError&gt;&gt; CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiAsResult(CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSecurityConfiguration(DeleteSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a security configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityConfigurationApi.DeleteSecurityConfiguration(new DeleteSecurityConfigurationRequest
    {
        XAmzTarget = XAmzTargetDeleteSecurityConfiguration.ElasticMapReduceDeleteSecurityConfiguration,
    });
}
catch (ApiException<DeleteSecurityConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SecurityConfigurationApi.DeleteSecurityConfigurationAsResult(
    new DeleteSecurityConfigurationRequest
    {
        XAmzTarget = XAmzTargetDeleteSecurityConfiguration.ElasticMapReduceDeleteSecurityConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSecurityConfigurationRequest](src/AmazonEmr/Requests/SecurityConfigurationApi/DeleteSecurityConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DeleteSecurityConfigurationError](src/AmazonEmr/Errors/DeleteSecurityConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteSecurityConfigurationError&gt;&gt; DeleteSecurityConfigurationAsResult(DeleteSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteSecurityConfigurationResponse&gt; DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApi(DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a security configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityConfigurationApi.DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApi(
        new DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest { Id = "some example string" });
    // TODO: Handle 'response' of type DeleteSecurityConfigurationResponse
}
catch (ApiException<DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SecurityConfigurationApi.DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiAsResult(
    new DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteSecurityConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest](src/AmazonEmr/Requests/SecurityConfigurationApi/DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteSecurityConfigurationResponse](src/AmazonEmr/Models/DeleteSecurityConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiError](src/AmazonEmr/Errors/DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteSecurityConfigurationResponse, DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiError&gt;&gt; DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiAsResult(DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSecurityConfiguration(DescribeSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the details of a security configuration by returning the configuration JSON.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityConfigurationApi.DescribeSecurityConfiguration(new DescribeSecurityConfigurationRequest
    {
        XAmzTarget = XAmzTargetDescribeSecurityConfiguration.ElasticMapReduceDescribeSecurityConfiguration,
    });
}
catch (ApiException<DescribeSecurityConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SecurityConfigurationApi.DescribeSecurityConfigurationAsResult(
    new DescribeSecurityConfigurationRequest
    {
        XAmzTarget = XAmzTargetDescribeSecurityConfiguration.ElasticMapReduceDescribeSecurityConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSecurityConfigurationRequest](src/AmazonEmr/Requests/SecurityConfigurationApi/DescribeSecurityConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeSecurityConfigurationError](src/AmazonEmr/Errors/DescribeSecurityConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeSecurityConfigurationError&gt;&gt; DescribeSecurityConfigurationAsResult(DescribeSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeSecurityConfigurationResponse&gt; DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApi(DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays detailed information about a specified security configuration. Security configurations in Amazon EMR on EKS are templates for different security setups. You can use security configurations to configure the Lake Formation integration setup. You can also create a security configuration to re-use a security setup each time you create a virtual cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityConfigurationApi.DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApi(
        new DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest { Id = "some example string" });
    // TODO: Handle 'response' of type DescribeSecurityConfigurationResponse
}
catch (ApiException<DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SecurityConfigurationApi.DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiAsResult(
    new DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeSecurityConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest](src/AmazonEmr/Requests/SecurityConfigurationApi/DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeSecurityConfigurationResponse](src/AmazonEmr/Models/DescribeSecurityConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError](src/AmazonEmr/Errors/DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeSecurityConfigurationResponse, DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError&gt;&gt; DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiAsResult(DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSecurityConfigurations(ListSecurityConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the security configurations visible to this account, providing their creation dates and times, and their names. This call returns a maximum of 50 clusters per call, but returns a marker to track the paging of the cluster list across multiple ListSecurityConfigurations calls.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityConfigurationApi.ListSecurityConfigurations(new ListSecurityConfigurationsRequest
    {
        XAmzTarget = XAmzTargetListSecurityConfigurations.ElasticMapReduceListSecurityConfigurations,
    });
}
catch (ApiException<ListSecurityConfigurationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SecurityConfigurationApi.ListSecurityConfigurationsAsResult(
    new ListSecurityConfigurationsRequest
    {
        XAmzTarget = XAmzTargetListSecurityConfigurations.ElasticMapReduceListSecurityConfigurations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSecurityConfigurationsRequest](src/AmazonEmr/Requests/SecurityConfigurationApi/ListSecurityConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListSecurityConfigurationsError](src/AmazonEmr/Errors/ListSecurityConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSecurityConfigurationsError&gt;&gt; ListSecurityConfigurationsAsResult(ListSecurityConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSecurityConfigurationsResponse&gt; ListSecurityConfigurationsAmazonEmrSecurityConfigurationApi(ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists security configurations based on a set of parameters. Security configurations in Amazon EMR on EKS are templates for different security setups. You can use security configurations to configure the Lake Formation integration setup. You can also create a security configuration to re-use a security setup each time you create a virtual cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityConfigurationApi.ListSecurityConfigurationsAmazonEmrSecurityConfigurationApi(
        new ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest());
    // TODO: Handle 'response' of type ListSecurityConfigurationsResponse
}
catch (ApiException<ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SecurityConfigurationApi.ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiAsResult(
    new ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSecurityConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest](src/AmazonEmr/Requests/SecurityConfigurationApi/ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSecurityConfigurationsResponse](src/AmazonEmr/Models/ListSecurityConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiError](src/AmazonEmr/Errors/ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSecurityConfigurationsResponse, ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiError&gt;&gt; ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiAsResult(ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SessionApi

> Source: [SessionApi](src/AmazonEmr/Api/SessionApi.cs)

<details>
<summary><code>Task GetSession(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SessionApi.GetSession(new GetSessionRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrSessionApi.ElasticMapReduceGetSession,
    });
}
catch (ApiException<GetSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SessionApi.GetSessionAsResult(new GetSessionRequest
{
    XAmzTarget = XAmzTargetAmazonEmrSessionApi.ElasticMapReduceGetSession,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionRequest](src/AmazonEmr/Requests/SessionApi/GetSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetSessionError](src/AmazonEmr/Errors/GetSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetSessionError&gt;&gt; GetSessionAsResult(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSessionResponse&gt; GetSessionAmazonEmrSessionApi(GetSessionAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays detailed information about a session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SessionApi.GetSessionAmazonEmrSessionApi(new GetSessionAmazonEmrSessionApiRequest
    {
        ApplicationId = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type GetSessionResponse
}
catch (ApiException<GetSessionAmazonEmrSessionApiError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SessionApi.GetSessionAmazonEmrSessionApiAsResult(new GetSessionAmazonEmrSessionApiRequest
{
    ApplicationId = "some example string",
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionAmazonEmrSessionApiRequest](src/AmazonEmr/Requests/SessionApi/GetSessionAmazonEmrSessionApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSessionResponse](src/AmazonEmr/Models/GetSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetSessionAmazonEmrSessionApiError](src/AmazonEmr/Errors/GetSessionAmazonEmrSessionApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSessionResponse, GetSessionAmazonEmrSessionApiError&gt;&gt; GetSessionAmazonEmrSessionApiAsResult(GetSessionAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSessions(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the sessions on a cluster. You can filter the results by session state. Newer sessions are returned first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SessionApi.ListSessions(new ListSessionsRequest
    {
        XAmzTarget = XAmzTargetListSessions.ElasticMapReduceListSessions,
    });
}
catch (ApiException<ListSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SessionApi.ListSessionsAsResult(new ListSessionsRequest
{
    XAmzTarget = XAmzTargetListSessions.ElasticMapReduceListSessions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSessionsRequest](src/AmazonEmr/Requests/SessionApi/ListSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListSessionsError](src/AmazonEmr/Errors/ListSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSessionsError&gt;&gt; ListSessionsAsResult(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSessionsResponse&gt; ListSessionsAmazonEmrSessionApi(ListSessionsAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists sessions for the specified application. You can filter sessions by state and creation time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SessionApi.ListSessionsAmazonEmrSessionApi(new ListSessionsAmazonEmrSessionApiRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type ListSessionsResponse
}
catch (ApiException<ListSessionsAmazonEmrSessionApiError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SessionApi.ListSessionsAmazonEmrSessionApiAsResult(new ListSessionsAmazonEmrSessionApiRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSessionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSessionsAmazonEmrSessionApiRequest](src/AmazonEmr/Requests/SessionApi/ListSessionsAmazonEmrSessionApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSessionsResponse](src/AmazonEmr/Models/ListSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListSessionsAmazonEmrSessionApiError](src/AmazonEmr/Errors/ListSessionsAmazonEmrSessionApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSessionsResponse, ListSessionsAmazonEmrSessionApiError&gt;&gt; ListSessionsAmazonEmrSessionApiAsResult(ListSessionsAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartSession(StartSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and starts a new Spark Connect session on the specified cluster. The cluster must be in the RUNNING or WAITING state and have sessions enabled. This operation is supported in Amazon EMR Spark 8.0.0 and later.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SessionApi.StartSession(new StartSessionRequest
    {
        XAmzTarget = XAmzTargetStartSession.ElasticMapReduceStartSession,
    });
}
catch (ApiException<StartSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SessionApi.StartSessionAsResult(new StartSessionRequest
{
    XAmzTarget = XAmzTargetStartSession.ElasticMapReduceStartSession,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartSessionRequest](src/AmazonEmr/Requests/SessionApi/StartSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[StartSessionError](src/AmazonEmr/Errors/StartSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartSessionError&gt;&gt; StartSessionAsResult(StartSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartSessionResponse&gt; StartSessionAmazonEmrSessionApi(StartSessionAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and starts a new session on the specified application. The application must be in the STARTED state or have AutoStart enabled, and have interactive sessions enabled. This operation is supported for EMR release 7.13.0 and later.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SessionApi.StartSessionAmazonEmrSessionApi(new StartSessionAmazonEmrSessionApiRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type StartSessionResponse
}
catch (ApiException<StartSessionAmazonEmrSessionApiError> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SessionApi.StartSessionAmazonEmrSessionApiAsResult(new StartSessionAmazonEmrSessionApiRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartSessionAmazonEmrSessionApiRequest](src/AmazonEmr/Requests/SessionApi/StartSessionAmazonEmrSessionApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartSessionResponse](src/AmazonEmr/Models/StartSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[StartSessionAmazonEmrSessionApiError](src/AmazonEmr/Errors/StartSessionAmazonEmrSessionApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartSessionResponse, StartSessionAmazonEmrSessionApiError&gt;&gt; StartSessionAmazonEmrSessionApiAsResult(StartSessionAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TerminateSessionResponse&gt; TerminateSession2(TerminateSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Terminates the specified session. After you terminate a session, it enters the TERMINATING state and then the TERMINATED state. You can still access the Spark History Server for a terminated session through the GetResourceDashboard operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SessionApi.TerminateSession2(new TerminateSession2Request
    {
        ApplicationId = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type TerminateSessionResponse
}
catch (ApiException<TerminateSession2Error> ex)
{
    if (ex.Error.TryGetEmrServerlessValidationException(out var error))
    {
        // TODO: Handle 'error' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SessionApi.TerminateSession2AsResult(new TerminateSession2Request
{
    ApplicationId = "some example string",
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TerminateSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEmrServerlessValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type EmrServerlessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TerminateSession2Request](src/AmazonEmr/Requests/SessionApi/TerminateSession2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TerminateSessionResponse](src/AmazonEmr/Models/TerminateSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[TerminateSession2Error](src/AmazonEmr/Errors/TerminateSession2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TerminateSessionResponse, TerminateSession2Error&gt;&gt; TerminateSession2AsResult(TerminateSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StepApi

> Source: [StepApi](src/AmazonEmr/Api/StepApi.cs)

<details>
<summary><code>Task CancelSteps(CancelStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a pending step or steps in a running cluster. Available only in Amazon EMR versions 4.8.0 and later, excluding version 5.0.0. A maximum of 256 steps are allowed in each CancelSteps request. CancelSteps is idempotent but asynchronous; it does not guarantee that a step will be canceled, even if the request is successfully submitted. When you use Amazon EMR releases 5.28.0 and later, you can cancel steps that are in a PENDING or RUNNING state. In earlier versions of Amazon EMR, you can only cancel steps that are in a PENDING state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StepApi.CancelSteps(new CancelStepsRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrStepApi.ElasticMapReduceCancelSteps,
    });
}
catch (ApiException<CancelStepsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StepApi.CancelStepsAsResult(new CancelStepsRequest
{
    XAmzTarget = XAmzTargetAmazonEmrStepApi.ElasticMapReduceCancelSteps,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelStepsRequest](src/AmazonEmr/Requests/StepApi/CancelStepsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CancelStepsError](src/AmazonEmr/Errors/CancelStepsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CancelStepsError&gt;&gt; CancelStepsAsResult(CancelStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStep(DescribeStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides more detail about the cluster step.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StepApi.DescribeStep(new DescribeStepRequest
    {
        XAmzTarget = XAmzTargetDescribeStep.ElasticMapReduceDescribeStep,
    });
}
catch (ApiException<DescribeStepError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StepApi.DescribeStepAsResult(new DescribeStepRequest
{
    XAmzTarget = XAmzTargetDescribeStep.ElasticMapReduceDescribeStep,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStepRequest](src/AmazonEmr/Requests/StepApi/DescribeStepRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeStepError](src/AmazonEmr/Errors/DescribeStepError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeStepError&gt;&gt; DescribeStepAsResult(DescribeStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSteps(ListStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a list of steps for the cluster in reverse order unless you specify stepIds with the request or filter by StepStates. You can specify a maximum of 10 stepIDs. The CLI automatically paginates results to return a list greater than 50 steps. To return more than 50 steps using the CLI, specify a Marker, which is a pagination token that indicates the next set of steps to retrieve.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StepApi.ListSteps(new ListStepsRequest { XAmzTarget = XAmzTargetListSteps.ElasticMapReduceListSteps });
}
catch (ApiException<ListStepsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StepApi.ListStepsAsResult(new ListStepsRequest
{
    XAmzTarget = XAmzTargetListSteps.ElasticMapReduceListSteps,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStepsRequest](src/AmazonEmr/Requests/StepApi/ListStepsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListStepsError](src/AmazonEmr/Errors/ListStepsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListStepsError&gt;&gt; ListStepsAsResult(ListStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StudioApi

> Source: [StudioApi](src/AmazonEmr/Api/StudioApi.cs)

<details>
<summary><code>Task CreateStudio(CreateStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon EMR Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioApi.CreateStudio(new CreateStudioRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrStudioApi.ElasticMapReduceCreateStudio,
    });
}
catch (ApiException<CreateStudioError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioApi.CreateStudioAsResult(new CreateStudioRequest
{
    XAmzTarget = XAmzTargetAmazonEmrStudioApi.ElasticMapReduceCreateStudio,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStudioRequest](src/AmazonEmr/Requests/StudioApi/CreateStudioRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CreateStudioError](src/AmazonEmr/Errors/CreateStudioError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateStudioError&gt;&gt; CreateStudioAsResult(CreateStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStudio(DeleteStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an Amazon EMR Studio from the Studio metadata store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioApi.DeleteStudio(new DeleteStudioRequest
    {
        XAmzTarget = XAmzTargetDeleteStudio.ElasticMapReduceDeleteStudio,
    });
}
catch (ApiException<DeleteStudioError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioApi.DeleteStudioAsResult(new DeleteStudioRequest
{
    XAmzTarget = XAmzTargetDeleteStudio.ElasticMapReduceDeleteStudio,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStudioRequest](src/AmazonEmr/Requests/StudioApi/DeleteStudioRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DeleteStudioError](src/AmazonEmr/Errors/DeleteStudioError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteStudioError&gt;&gt; DeleteStudioAsResult(DeleteStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStudio(DescribeStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details for the specified Amazon EMR Studio including ID, Name, VPC, Studio access URL, and so on.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioApi.DescribeStudio(new DescribeStudioRequest
    {
        XAmzTarget = XAmzTargetDescribeStudio.ElasticMapReduceDescribeStudio,
    });
}
catch (ApiException<DescribeStudioError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioApi.DescribeStudioAsResult(new DescribeStudioRequest
{
    XAmzTarget = XAmzTargetDescribeStudio.ElasticMapReduceDescribeStudio,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStudioRequest](src/AmazonEmr/Requests/StudioApi/DescribeStudioRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeStudioError](src/AmazonEmr/Errors/DescribeStudioError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeStudioError&gt;&gt; DescribeStudioAsResult(DescribeStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStudios(ListStudiosRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all Amazon EMR Studios associated with the Amazon Web Services account. The list includes details such as ID, Studio Access URL, and creation time for each Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioApi.ListStudios(new ListStudiosRequest
    {
        XAmzTarget = XAmzTargetListStudios.ElasticMapReduceListStudios,
    });
}
catch (ApiException<ListStudiosError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioApi.ListStudiosAsResult(new ListStudiosRequest
{
    XAmzTarget = XAmzTargetListStudios.ElasticMapReduceListStudios,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStudiosRequest](src/AmazonEmr/Requests/StudioApi/ListStudiosRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListStudiosError](src/AmazonEmr/Errors/ListStudiosError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListStudiosError&gt;&gt; ListStudiosAsResult(ListStudiosRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateStudio(UpdateStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an Amazon EMR Studio configuration, including attributes such as name, description, and subnets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioApi.UpdateStudio(new UpdateStudioRequest
    {
        XAmzTarget = XAmzTargetUpdateStudio.ElasticMapReduceUpdateStudio,
    });
}
catch (ApiException<UpdateStudioError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioApi.UpdateStudioAsResult(new UpdateStudioRequest
{
    XAmzTarget = XAmzTargetUpdateStudio.ElasticMapReduceUpdateStudio,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStudioRequest](src/AmazonEmr/Requests/StudioApi/UpdateStudioRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[UpdateStudioError](src/AmazonEmr/Errors/UpdateStudioError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateStudioError&gt;&gt; UpdateStudioAsResult(UpdateStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StudioSessionMapping

> Source: [StudioSessionMapping](src/AmazonEmr/Api/StudioSessionMapping.cs)

<details>
<summary><code>Task CreateStudioSessionMapping(CreateStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Maps a user or group to the Amazon EMR Studio specified by StudioId, and applies a session policy to refine Studio permissions for that user or group. Use CreateStudioSessionMapping to assign users to a Studio when you use IAM Identity Center authentication. For instructions on how to assign users to a Studio when you use IAM authentication, see Assign a user or group to your EMR Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioSessionMapping.CreateStudioSessionMapping(new CreateStudioSessionMappingRequest
    {
        XAmzTarget = XAmzTargetAmazonEmrStudioSessionMappingApi.ElasticMapReduceCreateStudioSessionMapping,
    });
}
catch (ApiException<CreateStudioSessionMappingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioSessionMapping.CreateStudioSessionMappingAsResult(new CreateStudioSessionMappingRequest
{
    XAmzTarget = XAmzTargetAmazonEmrStudioSessionMappingApi.ElasticMapReduceCreateStudioSessionMapping,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStudioSessionMappingRequest](src/AmazonEmr/Requests/StudioSessionMapping/CreateStudioSessionMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CreateStudioSessionMappingError](src/AmazonEmr/Errors/CreateStudioSessionMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateStudioSessionMappingError&gt;&gt; CreateStudioSessionMappingAsResult(CreateStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStudioSessionMapping(DeleteStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a user or group from an Amazon EMR Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioSessionMapping.DeleteStudioSessionMapping(new DeleteStudioSessionMappingRequest
    {
        XAmzTarget = XAmzTargetDeleteStudioSessionMapping.ElasticMapReduceDeleteStudioSessionMapping,
    });
}
catch (ApiException<DeleteStudioSessionMappingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioSessionMapping.DeleteStudioSessionMappingAsResult(new DeleteStudioSessionMappingRequest
{
    XAmzTarget = XAmzTargetDeleteStudioSessionMapping.ElasticMapReduceDeleteStudioSessionMapping,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStudioSessionMappingRequest](src/AmazonEmr/Requests/StudioSessionMapping/DeleteStudioSessionMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DeleteStudioSessionMappingError](src/AmazonEmr/Errors/DeleteStudioSessionMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteStudioSessionMappingError&gt;&gt; DeleteStudioSessionMappingAsResult(DeleteStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetStudioSessionMapping(GetStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches mapping details for the specified Amazon EMR Studio and identity (user or group).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioSessionMapping.GetStudioSessionMapping(new GetStudioSessionMappingRequest
    {
        XAmzTarget = XAmzTargetGetStudioSessionMapping.ElasticMapReduceGetStudioSessionMapping,
    });
}
catch (ApiException<GetStudioSessionMappingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioSessionMapping.GetStudioSessionMappingAsResult(new GetStudioSessionMappingRequest
{
    XAmzTarget = XAmzTargetGetStudioSessionMapping.ElasticMapReduceGetStudioSessionMapping,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStudioSessionMappingRequest](src/AmazonEmr/Requests/StudioSessionMapping/GetStudioSessionMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[GetStudioSessionMappingError](src/AmazonEmr/Errors/GetStudioSessionMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetStudioSessionMappingError&gt;&gt; GetStudioSessionMappingAsResult(GetStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStudioSessionMappings(ListStudioSessionMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all user or group session mappings for the Amazon EMR Studio specified by StudioId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioSessionMapping.ListStudioSessionMappings(new ListStudioSessionMappingsRequest
    {
        XAmzTarget = XAmzTargetListStudioSessionMappings.ElasticMapReduceListStudioSessionMappings,
    });
}
catch (ApiException<ListStudioSessionMappingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioSessionMapping.ListStudioSessionMappingsAsResult(new ListStudioSessionMappingsRequest
{
    XAmzTarget = XAmzTargetListStudioSessionMappings.ElasticMapReduceListStudioSessionMappings,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStudioSessionMappingsRequest](src/AmazonEmr/Requests/StudioSessionMapping/ListStudioSessionMappingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListStudioSessionMappingsError](src/AmazonEmr/Errors/ListStudioSessionMappingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListStudioSessionMappingsError&gt;&gt; ListStudioSessionMappingsAsResult(ListStudioSessionMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateStudioSessionMapping(UpdateStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the session policy attached to the user or group for the specified Amazon EMR Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StudioSessionMapping.UpdateStudioSessionMapping(new UpdateStudioSessionMappingRequest
    {
        XAmzTarget = XAmzTargetUpdateStudioSessionMapping.ElasticMapReduceUpdateStudioSessionMapping,
    });
}
catch (ApiException<UpdateStudioSessionMappingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StudioSessionMapping.UpdateStudioSessionMappingAsResult(new UpdateStudioSessionMappingRequest
{
    XAmzTarget = XAmzTargetUpdateStudioSessionMapping.ElasticMapReduceUpdateStudioSessionMapping,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStudioSessionMappingRequest](src/AmazonEmr/Requests/StudioSessionMapping/UpdateStudioSessionMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[UpdateStudioSessionMappingError](src/AmazonEmr/Errors/UpdateStudioSessionMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateStudioSessionMappingError&gt;&gt; UpdateStudioSessionMappingAsResult(UpdateStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonEmr/Api/Tags.cs)

<details>
<summary><code>Task AddTags2(AddTags2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to an Amazon EMR resource, such as a cluster or an Amazon EMR Studio. Tags make it easier to associate resources in various ways, such as grouping clusters to track your Amazon EMR resource allocation costs. For more information, see Tag Clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.AddTags2(new AddTags2Request { XAmzTarget = XAmzTargetAddTags.ElasticMapReduceAddTags });
}
catch (ApiException<AddTags2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.AddTags2AsResult(new AddTags2Request
{
    XAmzTarget = XAmzTargetAddTags.ElasticMapReduceAddTags,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTags2Request](src/AmazonEmr/Requests/Tags/AddTags2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[AddTags2Error](src/AmazonEmr/Errors/AddTags2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddTags2Error&gt;&gt; AddTags2AsResult(AddTags2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags assigned to the resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonEmr/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonEmr/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonEmr/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTags2(RemoveTags2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from an Amazon EMR resource, such as a cluster or Amazon EMR Studio. Tags make it easier to associate resources in various ways, such as grouping clusters to track your Amazon EMR resource allocation costs. For more information, see Tag Clusters. The following example removes the stack tag with value Prod from a cluster:

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.RemoveTags2(new RemoveTags2Request
    {
        XAmzTarget = XAmzTargetRemoveTags.ElasticMapReduceRemoveTags,
    });
}
catch (ApiException<RemoveTags2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.RemoveTags2AsResult(new RemoveTags2Request
{
    XAmzTarget = XAmzTargetRemoveTags.ElasticMapReduceRemoveTags,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTags2Request](src/AmazonEmr/Requests/Tags/RemoveTags2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[RemoveTags2Error](src/AmazonEmr/Errors/RemoveTags2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveTags2Error&gt;&gt; RemoveTags2AsResult(RemoveTags2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns tags to resources. A tag is a label that you assign to an Amazon Web Services resource. Each tag consists of a key and an optional value, both of which you define. Tags enable you to categorize your Amazon Web Services resources by attributes such as purpose, owner, or environment. When you have many resources of the same type, you can quickly identify a specific resource based on the tags you've assigned to it. For example, you can define a set of tags for your Amazon EMR on EKS clusters to help you track each cluster's owner and stack level. We recommend that you devise a consistent set of tag keys for each resource type. You can then search and filter the resources based on the tags that you add.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonEmr/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonEmr/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonEmr/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonEmr/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VirtualClusters

> Source: [VirtualClusters](src/AmazonEmr/Api/VirtualClusters.cs)

<details>
<summary><code>Task&lt;CreateVirtualClusterResponse&gt; CreateVirtualCluster(CreateVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a virtual cluster. Virtual cluster is a managed entity on Amazon EMR on EKS. You can create, update, describe, list and delete virtual clusters. They do not consume any additional resource in your system. A single virtual cluster maps to a single Kubernetes namespace. Given this relationship, you can model virtual clusters the same way you model Kubernetes namespaces to meet your requirements.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VirtualClusters.CreateVirtualCluster(new CreateVirtualClusterRequest());
    // TODO: Handle 'response' of type CreateVirtualClusterResponse
}
catch (ApiException<CreateVirtualClusterError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VirtualClusters.CreateVirtualClusterAsResult(new CreateVirtualClusterRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateVirtualClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVirtualClusterRequest](src/AmazonEmr/Requests/VirtualClusters/CreateVirtualClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateVirtualClusterResponse](src/AmazonEmr/Models/CreateVirtualClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[CreateVirtualClusterError](src/AmazonEmr/Errors/CreateVirtualClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateVirtualClusterResponse, CreateVirtualClusterError&gt;&gt; CreateVirtualClusterAsResult(CreateVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteVirtualClusterResponse&gt; DeleteVirtualCluster(DeleteVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a virtual cluster. Virtual cluster is a managed entity on Amazon EMR on EKS. You can create, update, describe, list and delete virtual clusters. They do not consume any additional resource in your system. A single virtual cluster maps to a single Kubernetes namespace. Given this relationship, you can model virtual clusters the same way you model Kubernetes namespaces to meet your requirements.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VirtualClusters.DeleteVirtualCluster(new DeleteVirtualClusterRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type DeleteVirtualClusterResponse
}
catch (ApiException<DeleteVirtualClusterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VirtualClusters.DeleteVirtualClusterAsResult(new DeleteVirtualClusterRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteVirtualClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVirtualClusterRequest](src/AmazonEmr/Requests/VirtualClusters/DeleteVirtualClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteVirtualClusterResponse](src/AmazonEmr/Models/DeleteVirtualClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DeleteVirtualClusterError](src/AmazonEmr/Errors/DeleteVirtualClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteVirtualClusterResponse, DeleteVirtualClusterError&gt;&gt; DeleteVirtualClusterAsResult(DeleteVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeVirtualClusterResponse&gt; DescribeVirtualCluster(DescribeVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays detailed information about a specified virtual cluster. Virtual cluster is a managed entity on Amazon EMR on EKS. You can create, update, describe, list and delete virtual clusters. They do not consume any additional resource in your system. A single virtual cluster maps to a single Kubernetes namespace. Given this relationship, you can model virtual clusters the same way you model Kubernetes namespaces to meet your requirements.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VirtualClusters.DescribeVirtualCluster(new DescribeVirtualClusterRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type DescribeVirtualClusterResponse
}
catch (ApiException<DescribeVirtualClusterError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VirtualClusters.DescribeVirtualClusterAsResult(new DescribeVirtualClusterRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeVirtualClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeVirtualClusterRequest](src/AmazonEmr/Requests/VirtualClusters/DescribeVirtualClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeVirtualClusterResponse](src/AmazonEmr/Models/DescribeVirtualClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[DescribeVirtualClusterError](src/AmazonEmr/Errors/DescribeVirtualClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeVirtualClusterResponse, DescribeVirtualClusterError&gt;&gt; DescribeVirtualClusterAsResult(DescribeVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVirtualClustersResponse&gt; ListVirtualClusters(ListVirtualClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about the specified virtual cluster. Virtual cluster is a managed entity on Amazon EMR on EKS. You can create, update, describe, list and delete virtual clusters. They do not consume any additional resource in your system. A single virtual cluster maps to a single Kubernetes namespace. Given this relationship, you can model virtual clusters the same way you model Kubernetes namespaces to meet your requirements.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VirtualClusters.ListVirtualClusters(new ListVirtualClustersRequest());
    // TODO: Handle 'response' of type ListVirtualClustersResponse
}
catch (ApiException<ListVirtualClustersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VirtualClusters.ListVirtualClustersAsResult(new ListVirtualClustersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListVirtualClustersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVirtualClustersRequest](src/AmazonEmr/Requests/VirtualClusters/ListVirtualClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVirtualClustersResponse](src/AmazonEmr/Models/ListVirtualClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[ListVirtualClustersError](src/AmazonEmr/Errors/ListVirtualClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListVirtualClustersResponse, ListVirtualClustersError&gt;&gt; ListVirtualClustersAsResult(ListVirtualClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateVirtualClusterResponse&gt; UpdateVirtualCluster(UpdateVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a virtual cluster. Virtual cluster is a managed entity on Amazon EMR on EKS. You can create, update, describe, list and delete virtual clusters. They do not consume any additional resource in your system. A single virtual cluster maps to a single Kubernetes namespace. Given this relationship, you can model virtual clusters the same way you model Kubernetes namespaces to meet your requirements.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VirtualClusters.UpdateVirtualCluster(new UpdateVirtualClusterRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type UpdateVirtualClusterResponse
}
catch (ApiException<UpdateVirtualClusterError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VirtualClusters.UpdateVirtualClusterAsResult(new UpdateVirtualClusterRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateVirtualClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVirtualClusterRequest](src/AmazonEmr/Requests/VirtualClusters/UpdateVirtualClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateVirtualClusterResponse](src/AmazonEmr/Models/UpdateVirtualClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEmr/Core/Exceptions/ApiException.cs)&lt;[UpdateVirtualClusterError](src/AmazonEmr/Errors/UpdateVirtualClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateVirtualClusterResponse, UpdateVirtualClusterError&gt;&gt; UpdateVirtualClusterAsResult(UpdateVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

