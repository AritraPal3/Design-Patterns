using System;

namespace Design_Patterns.Design_Patterns;

public abstract class State
{
    public abstract void Connect();
    public abstract void ExchangeCode();
    public abstract void Execute();
}
