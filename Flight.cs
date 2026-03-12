using System;
using System.Collections.Generic;

namespace AirlineSystem
{
    public enum FlightStatus
    {
        Registration,
        Boarding,
        InAir,
        Completed
    }

    public class Flight
    {
        public string FlightNumber { get; set; }
        public string DestinationCity { get; set; }
        public DateTime DepartureTime { get; set; }
        public int MaxSeats { get; set; }
        public FlightStatus Status { get; private set; }
        public List<Passenger> RegisteredPassengers { get; set; }

        public Flight(string flightNumber, string destinationCity, DateTime departureTime, int maxSeats)
        {
            FlightNumber = flightNumber;
            DestinationCity = destinationCity;
            DepartureTime = departureTime;
            MaxSeats = maxSeats;
            Status = FlightStatus.Registration;
            RegisteredPassengers = new List<Passenger>();
        }

        public bool RegisterPassenger(Passenger passenger)
        {
            if (RegisteredPassengers.Count < MaxSeats)
            {
                RegisteredPassengers.Add(passenger);
                return true;
            }

            return false;
        }

        public void ChangeStatus(FlightStatus newStatus)
        {
            Status = newStatus;
        }

        public override string ToString()
        {
            return $"Flight: {FlightNumber}, Destination: {DestinationCity}, Departure: {DepartureTime}, Seats: {RegisteredPassengers.Count}/{MaxSeats}, Status: {Status}";
        }
    }
}