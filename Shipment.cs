using System;
using System.Collections.Generic;
using System.Text;

namespace CodeForce
{
    internal class Shipment
    {
        private string trackingCode;
        private string description;
        private int weight;
        private int deliveryFee;
        private DeliveryAddress destination;

        public string TrackingCode 
        { 
            get 
            { 
                return trackingCode; 
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    trackingCode = value;
                }

            }
        }
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    description = value;
                }

            }
        }
        public int Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value >0)
                {
                    weight = value;
                }


            }
        }
        public int DeliveryFee
        {
             get
            {
                return deliveryFee;
            }
           private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }


            }
        }
        public int EstimatedCost
        {
            get { return deliveryFee+ (weight*5); }
        }
        public DeliveryAddress Destination { get; set; }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
        }
        public Shipment(string trackingCode, string description, int weight, int deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }




    }
}
