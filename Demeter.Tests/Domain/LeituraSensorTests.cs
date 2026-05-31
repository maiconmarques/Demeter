using Demeter.Domain.Entities;
using Xunit;

namespace Demeter.Tests.Domain;

public class LeituraSensorTests
{
    [Fact]
    public void DeveCriarLeituraSensorCorretamente()
    {
        var sensorId = Guid.NewGuid();

        var leitura = new LeituraSensor(
            sensorId,
            45.5);

        Assert.NotEqual(Guid.Empty, leitura.Id);
        Assert.Equal(sensorId, leitura.SensorId);
        Assert.Equal(45.5, leitura.Valor);
        Assert.True(leitura.DataLeitura <= DateTime.UtcNow);
    }
}