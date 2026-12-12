using System;

namespace InsurCare.Models
{
    /// <summary>Клієнт страхової компанії.</summary>
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Region { get; set; }
        public string Vin { get; set; }
        public string Phone { get; set; }
    }

    /// <summary>Страховий поліс.</summary>
    public class Policy
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Type { get; set; }
        public decimal BaseRate { get; set; }
        public decimal Coefficient { get; set; }
        public decimal Premium { get; set; }
        public decimal Franchise { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
    }

    /// <summary>Страховий випадок (клейм).</summary>
    public class Claim
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        public int ClientId { get; set; }
        public DateTime AccidentDate { get; set; }
        public string Description { get; set; }
        public string Conclusion { get; set; }   // RichTextBox
        public string Status { get; set; }
        public decimal PayoutAmount { get; set; }
    }

    /// <summary>Запис журналу виплат.</summary>
    public class Payout
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public int ClientId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PayoutDate { get; set; }
        public string Type { get; set; }
    }

    /// <summary>Параметри розрахунку тарифу (вхідні дані калькулятора).</summary>
    public class TariffInput
    {
        public string Type { get; set; } = "KASKO";
        public decimal BaseRate { get; set; }
        public int Age { get; set; }
        public int DrivingExperience { get; set; }
        public string Region { get; set; } = "Київська";
        public decimal Franchise { get; set; }
    }

    /// <summary>Результат розрахунку тарифу.</summary>
    public class TariffResult
    {
        public decimal BaseRate { get; set; }
        public decimal AgeFactor { get; set; }
        public decimal ExperienceFactor { get; set; }
        public decimal RegionFactor { get; set; }
        public decimal FranchiseFactor { get; set; }
        public decimal TotalCoefficient { get; set; }
        public decimal Premium { get; set; }
        public bool FraudSurchargeApplied { get; set; }
    }
}
