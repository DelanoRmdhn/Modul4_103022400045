using System;

class MesinKopi
{
    public enum State
    {
        OFF,
        STANDBY,
        BREWING,
        MAINTENANCE
    }

    public State state;

    public MesinKopi()
    {
        state = State.OFF;
    }

    public void ChangeState(State newState)
    {
        if (state == State.OFF && newState == State.STANDBY)
        {
            Console.WriteLine("OFF -> STANDBY");
            Console.WriteLine("Mesin Off berubah menjadi Standby\n");
            state = newState;
        }
        else if (state == State.STANDBY && newState == State.BREWING)
        {
            Console.WriteLine("STANDBY -> BREWING");
            Console.WriteLine("Mesin Standby berubah menjadi Brewing\n");
            state = newState;
        }
        else if (state == State.BREWING && newState == State.STANDBY)
        {
            Console.WriteLine("BREWING -> STANDBY");
            Console.WriteLine("Mesin Brewing berubah menjadi Standby\n");
            state = newState;
        }
        else if (state == State.STANDBY && newState == State.MAINTENANCE)
        {
            Console.WriteLine("STANDBY -> MAINTENANCE");
            Console.WriteLine("Mesin Standby berubah menjadi Maintenance\n");
            state = newState;
        }
        else if (state == State.MAINTENANCE && newState == State.STANDBY)
        {
            Console.WriteLine("MAINTENANCE -> STANDBY");
            Console.WriteLine("Mesin Maintenance berubah menjadi Standby\n");
            state = newState;
        }
        else if (state == State.STANDBY && newState == State.OFF)
        {
            Console.WriteLine("STANDBY -> OFF");
            Console.WriteLine("Mesin Standby berubah menjadi Off\n");
            state = newState;
        }
    }
}