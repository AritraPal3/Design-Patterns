using System;

namespace Design_Patterns.Design_Patterns;

public class ConcreteState_Alpha : State
{
    public override void Connect()
    {
        Console.WriteLine("Age 200 De");
    }

    public override void ExchangeCode()
    {
        Console.WriteLine("Ebar mukhe ne");
    }

    public override void Execute()
    {
        Console.WriteLine("Ebar hath dho");
    }
}
