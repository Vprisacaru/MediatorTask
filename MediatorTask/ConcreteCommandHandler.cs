namespace MediatorTask
{
    public class ConcreteCommandHandler : IHandler<ConcreteCommand, string, int>
    {
        public int Handle(string param)
        {
            return param.Length;
        }

    }
}