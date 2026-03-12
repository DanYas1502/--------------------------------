using System;
using System.Collections.Generic;
using System.Linq;

namespace AirlineSystem
{
    public class Airline
    {
        private List<Flight> flights = new List<Flight>();
        private Dictionary<string, Passenger> passengersByPassport = new Dictionary<string, Passenger>();
        private Queue<Passenger> boardingQueue = new Queue<Passenger>();
        private Stack<Flight> completedFlights = new Stack<Flight>();

        public void AddFlight(Flight flight)
        {
            flights.Add(flight);
            Console.WriteLine($"Flight added: {flight.FlightNumber}");
        }

        public void RegisterPassenger(Passenger passenger)
        {
            passengersByPassport[passenger.PassportNumber] = passenger;
            Console.WriteLine($"Passenger registered: {passenger.Name}");
        }

        public void AddPassengerToFlight(string passportNumber, string flightNumber)
        {
            Passenger passenger = FindPassenger(passportNumber);
            Flight flight = flights.FirstOrDefault(f => f.FlightNumber == flightNumber);

            if (passenger == null || flight == null)
            {
                Console.WriteLine("Passenger or flight not found");
                return;
            }

            if (flight.RegisterPassenger(passenger))
                Console.WriteLine($"Passenger {passenger.Name} added to flight {flightNumber}");
            else
                Console.WriteLine("No available seats");
        }

        public void AddPassengerToBoardingQueue(string passportNumber)
        {
            Passenger passenger = FindPassenger(passportNumber);

            if (passenger != null)
            {
                boardingQueue.Enqueue(passenger);
                Console.WriteLine($"Passenger {passenger.Name} added to boarding queue");
            }
            else
            {
                Console.WriteLine("Passenger not found");
            }
        }

        public void BoardNextPassenger()
        {
            if (boardingQueue.Count > 0)
            {
                Passenger passenger = boardingQueue.Dequeue();
                Console.WriteLine($"Boarded passenger: {passenger.Name}");
            }
            else
            {
                Console.WriteLine("Boarding queue is empty");
            }
        }

        public void ChangeFlightStatus(string flightNumber, FlightStatus newStatus)
        {
            Flight flight = flights.FirstOrDefault(f => f.FlightNumber == flightNumber);

            if (flight != null)
            {
                flight.ChangeStatus(newStatus);
                Console.WriteLine($"Flight {flightNumber} status changed to {newStatus}");
            }
            else
            {
                Console.WriteLine("Flight not found");
            }
        }

        public void CompleteFlight(string flightNumber)
        {
            Flight flight = flights.FirstOrDefault(f => f.FlightNumber == flightNumber);

            if (flight != null)
            {
                flight.ChangeStatus(FlightStatus.Completed);
                completedFlights.Push(flight);
                flights.Remove(flight);
                Console.WriteLine($"Flight {flightNumber} moved to history");
            }
            else
            {
                Console.WriteLine("Flight not found");
            }
        }

        public Passenger FindPassenger(string passportNumber)
        {
            passengersByPassport.TryGetValue(passportNumber, out Passenger passenger);
            return passenger;
        }

        public void ShowPassenger(string passportNumber)
        {
            Passenger passenger = FindPassenger(passportNumber);

            if (passenger != null)
                Console.WriteLine(passenger);
            else
                Console.WriteLine("Passenger not found");
        }

        public void ShowFlightsByStatus(FlightStatus status)
        {
            Console.WriteLine($"\nFlights with status {status}:");
            foreach (var flight in flights.Where(f => f.Status == status))
            {
                Console.WriteLine(flight);
            }
        }

        public void ShowFlightsByDestination(string city)
        {
            Console.WriteLine($"\nFlights to {city}:");
            foreach (var flight in flights.Where(f => f.DestinationCity.Equals(city, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine(flight);
            }
        }

        public void ShowAllFlights()
        {
            Console.WriteLine("\nAll flights:");
            foreach (var flight in flights)
            {
                Console.WriteLine(flight);
            }
        }

        public void ShowBoardingQueue()
        {
            Console.WriteLine("\nBoarding queue:");
            foreach (var passenger in boardingQueue)
            {
                Console.WriteLine(passenger);
            }
        }

        public void ShowCompletedFlightsHistory()
        {
            Console.WriteLine("\nCompleted flights history:");
            foreach (var flight in completedFlights)
            {
                Console.WriteLine(flight);
            }
        }
    }
}