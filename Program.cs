using System;
using System.Collections.Generic;
using System.Threading;

//
// Final Project – Observer Pattern Proof of Concept
//
// 1.Structure/Algorithm/Pattern Chosen:
//   -Observer Design Pattern
// 2.What this project aims to demonstrate or solve:
//      This project demonstrates how multiple parts of a system can subscribe
//      to updates from a single data source. Whenever the source data changes,
//      all observers are automatically notified. This is commonly used in apps
//      that monitor live data like weather, sensors, stock prices, health data,
//      or UI dashboards.
//
// 3.When This Design Would Fail to Meet Expectations:
//  - If the system you have thousands of observers, the system may become slow.
//  - If observers rely on each other, it can become confusing to manage update order.
//  - If the subject generates too many updates too quickly, observers may become overwhelmed.
//
// 4.When This Design Would Exceed Expectations:
//  - When you need a flexible, event-driven system where many parts of the code must react 
//    to changes without tight coupling.
//  - When different components need the same data but should stay independent.
//  - When the system needs to add or remove observers easily.


namespace ObserverPatternDemo
{
    // Observer Interface
    public interface IObserver
    {
        void Update(float temperature, float humidity, float pressure);
    }
    // Subject Interface
    public interface ISubject
    {
        void Register(IObserver observer);
        void Unregister(IObserver observer);
        void NotifyObservers();
    }
    // Concrete Subject
    public class WeatherData : ISubject
    {
        private List<IObserver> observers = new List<IObserver>();
        private float temperature;
        private float humidity;
        private float pressure;
        public void Register(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Unregister(IObserver observer)
        {
            observers.Remove(observer);
        }
        public void NotifyObservers()
        {
            foreach (var observer in observers)
            {
                observer.Update(temperature,humidity, pressure);

            }
        }
        // Simulates new sensor data
        public void SetMeasurements(float temp, float hum, float pres)
        {
            temperature = temp;
            humidity = hum;
            pressure = pres;

            NotifyObservers();
        }

    }
    // Observers
    public class LoggerObserver : IObserver
    {
        public void Update(float temperature, float humidity, float pressure)
        {
            Console.WriteLine("[Logger] Recorded Weather Data → " +
                              $"Temp: {temperature}, Humidity: {humidity}, Pressure: {pressure}");
        }
    }

    public class HealthMonitorObserver : IObserver
    {
        public void Update(float temperature, float humidity, float pressure)
        {
            Console.WriteLine("[Health Monitor] Checking conditions...");

            if (temperature > 95)
                Console.WriteLine("⚠ High temperature alert!");

            if (humidity > 80)
                Console.WriteLine("⚠ Humidity may affect breathing!");

            Console.WriteLine($"HealthMonitor received: Temp={temperature}, Hum={humidity}, Pres={pressure}");
        }
    }
    public class UIObserver : IObserver
    {
        public void Update(float temperature, float humidity, float pressure)
        {
            Console.WriteLine("[UI] Display Update:");
            Console.WriteLine($"   • Temperature: {temperature}°F");
            Console.WriteLine($"   • Humidity: {humidity}%");
            Console.WriteLine($"   • Pressure: {pressure} hPa\n");
        }
    }

    // Fix for CS0103 and CS1002 errors

    // The issue with CS0103 is that the variable 'weatherStation' is not recognized in the current context.
    // The issue with CS1002 is a syntax error caused by incorrect usage of the 'var' keyword with an explicit type declaration.

    class Program
    {
        static void Main(string[] args)
        {
            // Corrected declaration of the 'weatherStation' variable
            WeatherData weatherStation = new WeatherData();

            // Create observers
            LoggerObserver logger = new LoggerObserver();
            HealthMonitorObserver healthMonitor = new HealthMonitorObserver();
            UIObserver uiDisplay = new UIObserver();

            // Register observers to the weather station
            weatherStation.Register(logger);
            weatherStation.Register(healthMonitor);
            weatherStation.Register(uiDisplay);

            // Simulate new weather data
            weatherStation.SetMeasurements(88f, 60f, 1012f);
            weatherStation.SetMeasurements(102f, 85f, 1007f);
            weatherStation.SetMeasurements(75f, 40f, 1020f);

            Console.ReadLine();
            Console.WriteLine("Observer Pattern Demo Started.");
            Console.WriteLine("Simulating HTTP response updates...\n");
        }
    }
}

