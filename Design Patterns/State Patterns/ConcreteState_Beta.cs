using System;

namespace Design_Patterns.Design_Patterns;

public class ConcreteState_Beta : State
{
    public override void Connect()
    {
        Console.WriteLine("Age 100 De");
    }

    public override void ExchangeCode()
    {
        Console.WriteLine("Ebar Pode ne");
    }

    public override void Execute()
    {
        Console.WriteLine("Ebar bero");
    }
}
