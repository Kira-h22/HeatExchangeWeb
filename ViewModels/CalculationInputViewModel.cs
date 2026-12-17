using System.ComponentModel.DataAnnotations;

namespace HeatExchangeWeb.ViewModels;

public class CalculationInputViewModel
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "Контрольный расчёт";

    [Range(0.1, 100)]
    public double LayerHeight { get; set; } = 3;

    [Range(0.001, 10)]
    public double ParticleDiameter { get; set; } = 0.02;

    [Range(-273, 2000)]
    public double MaterialInitialTemperature { get; set; } = 600;

    [Range(-273, 2000)]
    public double GasInitialTemperature { get; set; } = 0;

    [Range(0.001, 100)]
    public double GasVelocity { get; set; } = 0.78;

    [Range(0.001, 100)]
    public double GasHeatCapacity { get; set; } = 1.31;

    [Range(0.001, 100000)]
    public double MaterialMassFlow { get; set; } = 1.72;

    [Range(0.001, 100)]
    public double MaterialHeatCapacity { get; set; } = 1.49;

    [Range(0.001, 1000000)]
    public double VolumetricHeatTransferCoefficient { get; set; } = 2460;

    [Range(0.01, 100)]
    public double ApparatusDiameter { get; set; } = 2;
}