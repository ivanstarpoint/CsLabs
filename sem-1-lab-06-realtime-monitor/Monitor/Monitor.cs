using System;

public class Monitor
{
    private const int HistorySize = 20;

    private readonly int[] _cpuHistory = new int[HistorySize];
    private readonly int[] _ramHistory = new int[HistorySize];
    private readonly int[] _temperatureHistory = new int[HistorySize];

    private int _measurementCount;

    public void AddMeasurement(double cpu, double ram, double temperature)
    {
        AddValue(_cpuHistory, (int)Math.Round(cpu));
        AddValue(_ramHistory, (int)Math.Round(ram));
        AddValue(_temperatureHistory, (int)Math.Round(temperature));

        if (_measurementCount < HistorySize)
        {
            _measurementCount++;
        }
    }

    private void AddValue(int[] history, int value)
    {
        if (_measurementCount < HistorySize)
        {
            history[_measurementCount] = value;
        }
        else
        {
            Array.Copy(history, 1, history, 0, HistorySize - 1);
            history[HistorySize - 1] = value;
        }
    }

    public string GetCpuGraph()
    {
        return RenderGraph(GetHistory(_cpuHistory));
    }

    public string GetRamGraph()
    {
        return RenderGraph(GetHistory(_ramHistory));
    }

    public string GetTemperatureGraph()
    {
        return RenderGraph(GetHistory(_temperatureHistory));
    }

    private int[] GetHistory(int[] history)
    {
        int[] result = new int[_measurementCount];

        Array.Copy(history, result, _measurementCount);

        return result;
    }

    public static string RenderGraph(int[] measurements)
    {
        const int graphWidth = 20;
        const int filledThreshold = 50;

        char[] graph = new char[graphWidth];

        for (int i = 0; i < graphWidth; i++)
        {
            graph[i] = '.';
        }

        int measurementCount = Math.Min(measurements.Length, graphWidth);
        int startIndex = measurements.Length - measurementCount;
        int graphStart = graphWidth - measurementCount;

        for (int i = 0; i < measurementCount; i++)
        {
            int value = measurements[startIndex + i];

            if (value >= filledThreshold)
            {
                graph[graphStart + i] = '#';
            }
        }

        return new string(graph);
    }
}