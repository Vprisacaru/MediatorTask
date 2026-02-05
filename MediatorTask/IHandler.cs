using System;
using System.Collections.Generic;
using System.Text;

namespace MediatorTask
{
    public interface IHandler<TCommand,TParam,TResult>
        where TCommand : ICommand<TParam,TResult>
    {
        TResult Handle(TParam param);
        
    }
}
