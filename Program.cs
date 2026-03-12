using System;

namespace AirlineSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Airline airline = new Airline();

            Flight f1 = new Flight("PS101", "Warsaw", DateTime.Now.AddHours(3), 2);
            Flight f2 = new Flight("PS202", "Kyiv", DateTime.Now.AddHours(5), 3);

            airline.AddFlight(f1);
            airline.AddFlight(f2);

            Passenger p1 = new Passenger(1, "Danylo", "AA123456", ServiceClass.Economy);
            Passenger p2 = new Passenger(2, "Olena", "BB654321", ServiceClass.Business);

            airline.RegisterPassenger(p1);
            airline.RegisterPassenger(p2);

            airline.AddPassengerToFlight("AA123456", "PS101");
            airline.AddPassengerToFlight("BB654321", "PS101");

            airline.AddPassengerToBoardingQueue("AA123456");
            airline.AddPassengerToBoardingQueue("BB654321");

            airline.BoardNextPassenger();

            airline.ChangeFlightStatus("PS101", FlightStatus.Boarding);
            airline.ChangeFlightStatus("PS101", FlightStatus.InAir);

            airline.ShowPassenger("AA123456");
            airline.ShowFlightsByDestination("Warsaw");
            airline.ShowAllFlights();
            airline.ShowBoardingQueue();

            airline.CompleteFlight("PS101");
            airline.ShowCompletedFlightsHistory();
        }
    }
}