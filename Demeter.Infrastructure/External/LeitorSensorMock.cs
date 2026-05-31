using Demeter.Domain.Interfaces;

namespace Demeter.Infrastructure.External;

public class LeitorSensorMock : ILeitorSensorExterno
{
    public double ObterUmidade()
    {
        return 35;
    }
}
