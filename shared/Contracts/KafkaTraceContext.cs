using System.Diagnostics;

namespace Contracts;

public static class KafkaTraceContext
{
    public const string ActivitySourceName = "EventExamProject.Messaging";
    public const string TraceParentHeader = "traceparent";
    public const string TraceStateHeader = "tracestate";

    public static readonly ActivitySource ActivitySource = new(ActivitySourceName);

    public static void Inject(Activity? activity, Action<string, string> setHeader)
    {
        if (activity is null || string.IsNullOrWhiteSpace(activity.Id))
        {
            return;
        }

        setHeader(TraceParentHeader, activity.Id);

        if (!string.IsNullOrWhiteSpace(activity.TraceStateString))
        {
            setHeader(TraceStateHeader, activity.TraceStateString);
        }
    }

    public static ActivityContext Extract(Func<string, string?> getHeader)
    {
        var traceParent = getHeader(TraceParentHeader);
        var traceState = getHeader(TraceStateHeader);

        return TryParse(traceParent, traceState);
    }

    public static ActivityContext TryParse(string? traceParent, string? traceState = null)
    {
        if (!string.IsNullOrWhiteSpace(traceParent) &&
            ActivityContext.TryParse(traceParent, traceState, isRemote: true, out var context))
        {
            return context;
        }

        return default;
    }
}
