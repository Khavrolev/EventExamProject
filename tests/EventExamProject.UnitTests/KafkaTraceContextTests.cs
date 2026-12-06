using System.Diagnostics;
using Contracts;
using Xunit;

namespace EventExamProject.UnitTests;

public class KafkaTraceContextTests
{
    [Fact]
    public void InjectAndExtract_PreservesTraceIdAndSpanId()
    {
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == KafkaTraceContext.ActivitySourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded
        };
        ActivitySource.AddActivityListener(listener);

        using var parent = KafkaTraceContext.ActivitySource.StartActivity("test.producer", ActivityKind.Producer);
        Assert.NotNull(parent);

        var headers = new Dictionary<string, string>();
        KafkaTraceContext.Inject(parent, (k, v) => headers[k] = v);

        var extracted = KafkaTraceContext.Extract(key => headers.TryGetValue(key, out var val) ? val : null);

        Assert.Equal(parent.TraceId, extracted.TraceId);
        Assert.Equal(parent.SpanId, extracted.SpanId);
        Assert.True(extracted.IsRemote);
    }

    [Fact]
    public void TryParse_WithNullOrInvalidHeader_ReturnsDefaultContext()
    {
        Assert.Equal(default, KafkaTraceContext.TryParse(null));
        Assert.Equal(default, KafkaTraceContext.TryParse("invalid-traceparent"));
    }
}
