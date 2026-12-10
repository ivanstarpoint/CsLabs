using NUnit.Framework;

namespace MonitorTests
{
    public class Tests
    {
        [Test]
        public void RenderGraph_HasTwentyColumns()
        {
            int[] measurements = { 0, 50, 100 };

            string graph = global::Monitor.RenderGraph(measurements);

            Assert.That(graph.Length, Is.EqualTo(20));
        }

        [Test]
        public void RenderGraph_EmptyArray_ReturnsTwentyDots()
        {
            int[] measurements = { };

            string graph = global::Monitor.RenderGraph(measurements);

            Assert.That(graph, Is.EqualTo(new string('.', 20)));
        }

        [Test]
        public void RenderGraph_UsesHashForValuesFromFiftyAndDotForLowerValues()
        {
            int[] measurements = { 0, 49, 50, 100 };

            string graph = global::Monitor.RenderGraph(measurements);

            Assert.That(graph, Is.EqualTo(new string('.', 18) + "##"));
        }

        [Test]
        public void RenderGraph_MoreThanTwentyMeasurements_UsesLastTwenty()
        {
            int[] measurements = new int[25];

            for (int i = 5; i < 25; i++)
            {
                measurements[i] = 100;
            }

            string graph = global::Monitor.RenderGraph(measurements);

            Assert.That(graph, Is.EqualTo(new string('#', 20)));
        }
    }
}