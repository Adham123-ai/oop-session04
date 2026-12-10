using System;

namespace SmartDelivery
{
    #region 1/2 - Shipment (abstract class + validation + abstract members + UpdateWeight overloading)

    public abstract class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.", nameof(TrackingCode));
                _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.", nameof(Description));
                _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            private set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Weight), "Weight must be greater than zero.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(DeliveryFee), "Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        // Composition: the shipment creates and owns its destination address.
        public DeliveryAddress Destination { get; }

        // Abstract members: every shipment type must provide its own implementation.
        public abstract string ShipmentType { get; }
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
                           string street = "Unknown", string city = "Unknown")
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(street, city);
        }

        // Overload 1: updates the weight.
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        // Overload 2: updates the weight after adding the extra packing weight.
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (extraPackingWeight < 0)
                throw new ArgumentOutOfRangeException(nameof(extraPackingWeight), "Extra packing weight cannot be negative.");

            Weight = newWeight + extraPackingWeight;
        }

        // Prints the fields shared by all shipments (without estimated cost).
        protected void PrintBaseFields()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }
    }

    #endregion
}
