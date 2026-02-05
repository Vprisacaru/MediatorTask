using System;
using System.Collections.Generic;
using System.Text;

namespace MediatorTask
{
    public class Mediator
    {
        private Dictionary<Type, Delegate> handlers = new Dictionary<Type, Delegate>();

        public void Register<TCommand, T, TResult>(IHandler<TCommand, T, TResult> handler)
            where TCommand : ICommand<T, TResult>
        {
            var commandType = typeof(TCommand);

            if (handlers.ContainsKey(commandType))
                {
                throw new HandlerAlreadyRegisteredException();
                }
            Func<T, TResult> func = handler.Handle;

            handlers[commandType] = func;
        }
        public TResult Send<T, TResult>(ICommand<T, TResult> command, T param)
        {
            var type = command.GetType();
            if (!handlers.ContainsKey(type))
            {
                throw new HandlerNotRegisteredException();
            }
            Func<T, TResult> func = (Func<T, TResult>)handlers[type];

            return func(param);
        }
    }
}
