using System;

namespace AlarmSystemApp
{
    // Author: coherence Tasimba Mlambo (st10448252)

    // Task 1: Create a delegate called AlarmHandler
    public delegate void AlarmHandler();

    // Task 2: Create a class called Alarm
    public class Alarm
    {
        // Declare an event called OnAlarmTriggered
        public event AlarmHandler OnAlarmTriggered;

        // Create a method TriggerAlarm()
        public void TriggerAlarm()
        {
            Console.WriteLine("Alarm is triggered!");
            // Call the event using Invoke()
            OnAlarmTriggered?.Invoke();
        }
    }

    class Program
    {
        // Task 3: In your Program class, create a method called RespondToAlarm()
        public static void RespondToAlarm()
        {
            Console.WriteLine("Warning! Take action immediately!");
        }

        static void Main(string[] args)
        {
            // Task 4: In Main()
            // Create an object of Alarm
            Alarm myAlarm = new Alarm();

            // Subscribe RespondToAlarm() to the event
            myAlarm.OnAlarmTriggered += RespondToAlarm;

            // Call TriggerAlarm()
            myAlarm.TriggerAlarm();
        }
    }
}
