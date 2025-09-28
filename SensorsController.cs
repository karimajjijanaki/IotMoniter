using IoTMonitoringBackend.Models;
using IoTMonitoringBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace IoTMonitoringBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SensorsController : ControllerBase
{
    private readonly ISensorService _sensorService;

    public SensorsController(ISensorService sensorService)
    {
        _sensorService = sensorService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Sensor>> GetSensors()
    {
        return Ok(_sensorService.GetAllSensors());
    }

    [HttpGet("{id}/latest")]
    public ActionResult<SensorData> GetLatestData(int id)
    {
        var data = _sensorService.GetLatestData(id);
        if (data == null)
        {
            return NotFound();
        }
        return Ok(data);
    }

    [HttpGet("{id}/average")]
    public ActionResult<double> GetAverageTemperature(int id, [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var average = _sensorService.GetAverageTemperature(id, from, to);
        if (average == null)
        {
            return NotFound();
        }
        return Ok(average);
    }
}
