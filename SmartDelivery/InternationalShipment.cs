using System;

namespace SmartDelivery
{
    #region 3/4/5 - InternationalShipment (abstract members + ITrackable + IInsurable 12% + virtual GenerateCustomsReport)

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be empty.", nameof(DestinationCountry));
                _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(CustomsFee), "Customs fee cannot be negative.");
                _customsFee = value;
            }
        }

        public override string ShipmentType => "International Shipment";

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
                                     string destinationCountry, decimal customsFee,
                                     string street = "Unknown", string city = "Unknown")
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

        public decimal CalculateInsurance() => EstimatedCost * 0.12m;

        // Virtual: can be overridden by child classes (kept from Assignment 03).
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs report for {TrackingCode} -> {DestinationCountry} (Customs Fee: {CustomsFee} EGP)");
        }
    }

    #endregion
}
