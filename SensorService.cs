using IoTMonitoringBackend.Models;

namespace IoTMonitoringBackend.Services;

public class SensorService : ISensorService
{
    private readonly List<Sensor> _sensors;
    private readonly List<SensorData> _sensorData;

    public SensorService()
    {
        // Initialize with sample data
        _sensors = new List<Sensor>
        {
            new Sensor { Id = 1, Name = "Sensor 1", Location = "Factory Floor 1" },
            new Sensor { Id = 2, Name = "Sensor 2", Location = "Factory Floor 2" },
            new Sensor { Id = 3, Name = "Sensor 3", Location = "Warehouse" }
        };

        _sensorData = new List<SensorData>
        {
            new SensorData { Id = 1, SensorId = 1, Temperature = 25.5, Timestamp = DateTime.Now.AddHours(-1) },
            new SensorData { Id = 2, SensorId = 1, Temperature = 26.0, Timestamp = DateTime.Now.AddHours(-2) },
            new SensorData { Id = 3, SensorId = 2, Temperature = 24.8, Timestamp = DateTime.Now.AddHours(-1) },
            new SensorData { Id = 4, SensorId = 2, Temperature = 25.2, Timestamp = DateTime.Now.AddHours(-3) },
            new SensorData { Id = 5, SensorId = 3, Temperature = 23.9, Timestamp = DateTime.Now.AddHours(-1) }
        };
    }

    public IEnumerable<Sensor> GetAllSensors()
    {
        return _sensors;
    }

    public SensorData? GetLatestData(int sensorId)
    {
        return _sensorData.Where(d => d.SensorId == sensorId)
                          .OrderByDescending(d => d.Timestamp)
                          .FirstOrDefault();
    }

    public double? GetAverageTemperature(int sensorId, DateTime from, DateTime to)
    {
        var data = _sensorData.Where(d => d.SensorId == sensorId && d.Timestamp >= from && d.Timestamp <= to);
        if (!data.Any()) return null;
        return data.Average(d => d.Temperature);
    }
}
