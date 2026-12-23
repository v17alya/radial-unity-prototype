using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace RadialPrototype.App.Boot
{
    /// <summary>
    /// Builds the GPU pipelines the game draws with while the launch screen still covers it, so the first loss, swallow
    /// or end screen doesn't stall on a pipeline compile. A development build started with <c>-trace-pipelines</c>
    /// records them instead and saves the collection to the app's files after <see cref="TraceSeconds"/>.
    /// </summary>
    public static class PipelineWarmUp
    {
        private const float TraceSeconds = 60f;
        private const string TraceArgument = "-trace-pipelines";
        private const string TraceFile = "pipelines.graphicsstate";

        public static void Run(GraphicsStateCollection collection, MonoBehaviour host)
        {
            if (Debug.isDebugBuild && System.Environment.CommandLine.Contains(TraceArgument, System.StringComparison.Ordinal))
            {
                var trace = new GraphicsStateCollection();
                trace.BeginTrace();
                host.StartCoroutine(SaveTrace(trace));
                return;
            }

            // A collection holds one graphics API's pipelines: the Vulkan one means nothing to WebGL.
            if (collection != null && collection.graphicsDeviceType == SystemInfo.graphicsDeviceType)
            {
                collection.WarmUp();
            }
        }

        private static System.Collections.IEnumerator SaveTrace(GraphicsStateCollection trace)
        {
            yield return new WaitForSecondsRealtime(TraceSeconds);
            trace.EndTrace();
            string path = System.IO.Path.Combine(Application.persistentDataPath, TraceFile);
            bool isSaved = trace.SaveToFile(path);
            Debug.Log("Pipelines traced: " + trace.totalGraphicsStateCount + " states, saved " + isSaved + " to " + path);
        }
    }
}
