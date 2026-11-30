using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{
    internal struct Shipment
    {
        private string TrackingCodeField;
        private string DescriptionField;
        private double WeightField;
        private decimal DeliveryFeeField;
        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.TrackingCode = trackingCode;
            this.Description = description;
            this.Weight = weight;
            this.DeliveryFee = deliveryFee;
            this.Destination = destination;
        }
        public Shipment(string trackingCode)
        {

            this.TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
        }
        public string TrackingCode
        {
            get { return TrackingCodeField; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    TrackingCodeField = value;
            }
        }
        public string Description
        {
            get { return DescriptionField; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    DescriptionField = value;
            }
        }
        public double Weight
        {
            get { return WeightField; }
            set
            {
                if (value > 0)
                    WeightField = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return DeliveryFeeField; }
            private set
            {
                if (value > 0)
                    DeliveryFeeField = value;
            }
        }
        public DeliveryAddress Destination { get; set; }
        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
            public void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
        }
    }
    }


    
