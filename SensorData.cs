namespace IoTMonitoringBackend.Models;

public class SensorData
{
    public int Id { get; set; }
    public int SensorId { get; set; }
    public double Temperature { get; set; }
    public DateTime Timestamp { get; set; }
}
