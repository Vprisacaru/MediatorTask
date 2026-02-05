using System;
using System.Collections.Generic;
using System.Text;

namespace MediatorTask
{
    public class HandlerAlreadyRegisteredException : Exception
    {
        public HandlerAlreadyRegisteredException() { }

        public HandlerAlreadyRegisteredException(string message) : base(message) { }

        public HandlerAlreadyRegisteredException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
