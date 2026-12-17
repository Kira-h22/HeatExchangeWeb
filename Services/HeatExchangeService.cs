namespace HeatExchangeWeb.Services;

public class HeatExchangePoint
{
    public double Height { get; set; }
    public double RelativeHeight { get; set; }
    public double MaterialTemperature { get; set; }
    public double GasTemperature { get; set; }
    public double TemperatureDifference { get; set; }
}

public class HeatExchangeService
{
    public List<HeatExchangePoint> Calculate(
        double layerHeight,
        double materialInitialTemperature,
        double gasInitialTemperature,
        double gasVelocity,
        double gasHeatCapacity,
        double materialMassFlow,
        double materialHeatCapacity,
        double volumetricHeatTransferCoefficient,
        double apparatusDiameter)
    {
        if (layerHeight <= 0 ||
            gasVelocity <= 0 ||
            gasHeatCapacity <= 0 ||
            materialMassFlow <= 0 ||
            materialHeatCapacity <= 0 ||
            volumetricHeatTransferCoefficient <= 0 ||
            apparatusDiameter <= 0)
        {
            throw new ArgumentException(
                "Все параметры, кроме температур, должны быть положительными.");
        }

        // Площадь поперечного сечения аппарата, м²
        double area = Math.PI * Math.Pow(apparatusDiameter, 2) / 4.0;

        // Теплоёмкости потоков, Вт/К
        // Перевод из кДж в Дж выполняется умножением на 1000.
        double gasWaterEquivalent =
            gasVelocity * area * gasHeatCapacity * 1000.0;

        double materialWaterEquivalent =
            materialMassFlow * materialHeatCapacity * 1000.0;

        // Отношение теплоёмкостей потоков
        double m = materialWaterEquivalent / gasWaterEquivalent;

        // Полная относительная высота слоя
        double totalRelativeHeight =
            volumetricHeatTransferCoefficient *
            area *
            layerHeight /
            gasWaterEquivalent;

        double temperatureDifference =
            gasInitialTemperature - materialInitialTemperature;

        double denominator;

        bool isEqualCapacity = Math.Abs(m - 1.0) < 1e-8;

        if (!isEqualCapacity)
        {
            denominator =
                1.0 -
                m * Math.Exp((m - 1.0) * totalRelativeHeight / m);

            if (Math.Abs(denominator) < 1e-12)
            {
                throw new InvalidOperationException(
                    "Не удалось вычислить решение для заданных параметров.");
            }
        }
        else
        {
            denominator = 1.0 + totalRelativeHeight;
        }

        var points = new List<HeatExchangePoint>();

        const double step = 0.5;

        // Расчёт от верхней границы слоя к нижней
        for (double y = 0.0; y < layerHeight; y += step)
        {
            AddPoint(y);
        }

        // Добавляем последнюю точку, если высота не кратна 0,5 м
        if (points.Count == 0 ||
            Math.Abs(points[^1].Height - layerHeight) > 1e-9)
        {
            AddPoint(layerHeight);
        }

        return points;

        void AddPoint(double y)
        {
            double relativeHeight =
                volumetricHeatTransferCoefficient *
                area *
                y /
                gasWaterEquivalent;

            double vartheta;
            double theta;

            if (isEqualCapacity)
            {
                // Предельный случай при m = 1
                vartheta = relativeHeight / denominator;
                theta = (1.0 + relativeHeight) / denominator;
            }
            else
            {
                double exponent =
                    Math.Exp((m - 1.0) * relativeHeight / m);

                vartheta = (1.0 - exponent) /
                           (1.0 -
                            m * Math.Exp(
                                (m - 1.0) * totalRelativeHeight / m));

                theta = (1.0 - m * exponent) /
                        (1.0 -
                         m * Math.Exp(
                             (m - 1.0) * totalRelativeHeight /


m));
            }

            double materialTemperature =
                materialInitialTemperature +
                temperatureDifference * vartheta;

            double gasTemperature =
                materialInitialTemperature +
                temperatureDifference * theta;

            points.Add(new HeatExchangePoint
            {
                Height = y,
                RelativeHeight = relativeHeight,
                MaterialTemperature = materialTemperature,
                GasTemperature = gasTemperature,
                TemperatureDifference =
                    Math.Abs(materialTemperature - gasTemperature)
            });
        }
    }
}