using System.Collections.Generic;
using System.Security.Claims;
using System.Text.Json;
using HeatExchangeWeb.Data;
using HeatExchangeWeb.Models;
using HeatExchangeWeb.Services;
using HeatExchangeWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeatExchangeWeb.Controllers;

[Authorize]
public class CalculationController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly HeatExchangeService _heatExchangeService;

    public CalculationController(
        ApplicationDbContext context,
        HeatExchangeService heatExchangeService)
    {
        _context = context;
        _heatExchangeService = heatExchangeService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Форма исходных данных
    [HttpGet]
    public IActionResult Index()
    {
        return View(new CalculationInputViewModel());
    }

    // Выполнение и сохранение расчёта
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Calculate(
        CalculationInputViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Index", model);

        try
        {
            var points = _heatExchangeService.Calculate(
                model.LayerHeight,
                model.MaterialInitialTemperature,
                model.GasInitialTemperature,
                model.GasVelocity,
                model.GasHeatCapacity,
                model.MaterialMassFlow,
                model.MaterialHeatCapacity,
                model.VolumetricHeatTransferCoefficient,
                model.ApparatusDiameter
            );

            var calculation = new Calculation
            {
                Name = model.Name,
                CreatedAt = DateTime.UtcNow,
                UserId = CurrentUserId,

                LayerHeight = model.LayerHeight,
                ParticleDiameter = model.ParticleDiameter,
                MaterialInitialTemperature =
                    model.MaterialInitialTemperature,
                GasInitialTemperature = model.GasInitialTemperature,
                GasVelocity = model.GasVelocity,
                GasHeatCapacity = model.GasHeatCapacity,
                MaterialMassFlow = model.MaterialMassFlow,
                MaterialHeatCapacity = model.MaterialHeatCapacity,
                VolumetricHeatTransferCoefficient =
                    model.VolumetricHeatTransferCoefficient,
                ApparatusDiameter = model.ApparatusDiameter,

                ResultsJson = JsonSerializer.Serialize(points)
            };

            _context.Calculations.Add(calculation);
            await _context.SaveChangesAsync();

            return View("Result", new CalculationResultViewModel
            {
                Calculation = calculation,
                Points = points
            });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(
                string.Empty,
                "Ошибка расчёта: " + ex.Message);

            return View("Index", model);
        }
    }

    // История расчётов текущего пользователя
    [HttpGet]
    public async Task<IActionResult> History()
    {
        var calculations = await _context.Calculations
            .Where(x => x.UserId == CurrentUserId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return View(calculations);
    }

    // Просмотр сохранённого результата
    [HttpGet]
    public async Task<IActionResult> Result(int id)
    {
        var calculation = await _context.Calculations
            .FirstOrDefaultAsync(x =>
                x.Id == id && x.UserId == CurrentUserId);

        if (calculation == null)
            return NotFound();

        var points =
       JsonSerializer.Deserialize<List<HeatExchangePoint>>(
           calculation.ResultsJson) ?? new List<HeatExchangePoint>();

        return View(new CalculationResultViewModel
        {


            Calculation = calculation,
            Points = points
        });
    }

    // Удаление расчёта
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var calculation = await _context.Calculations
            .FirstOrDefaultAsync(x =>
                x.Id == id && x.UserId == CurrentUserId);

        if (calculation != null)
        {
            _context.Calculations.Remove(calculation);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(History));
    }
}