using IoTMonitoringBackend.Models;

namespace IoTMonitoringBackend.Services;

public interface ISensorService
{
    IEnumerable<Sensor> GetAllSensors();
    SensorData? GetLatestData(int sensorId);
    double? GetAverageTemperature(int sensorId, DateTime from, DateTime to);
}
