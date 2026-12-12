using System;
using InsurCare.Models;

namespace InsurCare.Services
{
    /// <summary>
    /// Калькулятор тарифів: базовий тариф × коефіцієнти (вік, стаж, регіон, франшиза).
    /// </summary>
    public static class TariffCalculator
    {
        // Базові тарифи за типами страхування (умовні одиниці — грн)
        public static readonly string[] InsuranceTypes = { "KASKO", "OSCPV", "MEDICAL" };

        public static decimal GetBaseRate(string type)
        {
            switch (type)
            {
                case "KASKO": return 12000m;
                case "OSCPV": return 3500m;
                case "MEDICAL": return 4200m;
                default: return 0m;
            }
        }

        /// <summary>Коефіцієнт віку: до 25 — підвищення, 25–60 — база, понад 60 — підвищення.</summary>
        public static decimal AgeFactor(int age)
        {
            if (age < 25) return 1.20m;
            if (age <= 60) return 1.00m;
            return 1.10m;
        }

        /// <summary>Коефіцієнт стажу водіння: чим більше років — тим нижчий коефіцієнт.</summary>
        public static decimal ExperienceFactor(int years)
        {
            if (years < 2) return 1.25m;
            if (years < 5) return 1.10m;
            if (years < 10) return 1.00m;
            return 0.90m;
        }

        /// <summary>Регіональний коефіцієнт (за місцем реєстрації автомобіля).</summary>
        public static decimal RegionFactor(string region)
        {
            switch (region)
            {
                case "Київська": return 1.15m;
                case "Харківська":
                case "Одеська":
                case "Дніпропетровська": return 1.08m;
                case "Львівська": return 1.00m;
                default: return 0.95m;
            }
        }

        /// <summary>Коефіцієнт франшизи: наявність франшизи знижує премію.</summary>
        public static decimal FranchiseFactor(decimal franchise)
        {
            if (franchise <= 0) return 1.00m;
            if (franchise < 1000) return 0.97m;
            if (franchise < 3000) return 0.92m;
            return 0.85m;
        }

        /// <summary>
        /// Повний розрахунок. Якщо застосовано антифрод-надбавку 200 %,
        /// підсумковий коефіцієнт множиться на 3 (база + 200 %).
        /// </summary>
        public static TariffResult Calculate(TariffInput input, bool fraudSurcharge = false)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (input.Age < 18 || input.Age > 100)
                throw new ArgumentOutOfRangeException(nameof(input.Age), "Вік має бути від 18 до 100 років");
            if (input.DrivingExperience < 0)
                throw new ArgumentOutOfRangeException(nameof(input.DrivingExperience), "Стаж не може бути від'ємним");

            decimal baseRate = input.BaseRate > 0 ? input.BaseRate : GetBaseRate(input.Type);
            decimal a = AgeFactor(input.Age);
            decimal e = ExperienceFactor(input.DrivingExperience);
            decimal r = RegionFactor(input.Region);
            decimal f = FranchiseFactor(input.Franchise);
            decimal k = a * e * r * f;
            if (fraudSurcharge) k *= 3m;   // підвищення тарифу на 200 %

            return new TariffResult
            {
                BaseRate = baseRate,
                AgeFactor = a,
                ExperienceFactor = e,
                RegionFactor = r,
                FranchiseFactor = f,
                TotalCoefficient = k,
                Premium = Math.Round(baseRate * k, 2),
                FraudSurchargeApplied = fraudSurcharge
            };
        }
    }
}
