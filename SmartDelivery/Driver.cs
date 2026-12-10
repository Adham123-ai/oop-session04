using System;

namespace SmartDelivery
{
    #region Class Relationships - Driver (Aggregation)

    // Driver exists independently of DeliveryCenter (it is created outside and only referenced).
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    #endregion
}
