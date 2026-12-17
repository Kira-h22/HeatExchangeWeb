using System.ComponentModel.DataAnnotations;

namespace HeatExchangeWeb.Models;

public class Calculation
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "Новый расчёт";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Пользователь, которому принадлежит расчёт
    public string? UserId { get; set; }

    // Исходные данные
    public double LayerHeight { get; set; }

    public double ParticleDiameter { get; set; }

    public double MaterialInitialTemperature { get; set; }

    public double GasInitialTemperature { get; set; }

    public double GasVelocity { get; set; }

    public double GasHeatCapacity { get; set; }

    public double MaterialMassFlow { get; set; }

    public double MaterialHeatCapacity { get; set; }

    public double VolumetricHeatTransferCoefficient { get; set; }

    public double ApparatusDiameter { get; set; }

    // Результаты расчёта в формате JSON
    public string ResultsJson { get; set; } = "{}";
}