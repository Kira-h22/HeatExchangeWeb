using HeatExchangeWeb.Models;
using HeatExchangeWeb.Services;

namespace HeatExchangeWeb.ViewModels;

public class CalculationResultViewModel
{
    public Calculation Calculation { get; set; } = null!;

    public List<HeatExchangePoint> Points { get; set; } = new();
}