using System;
using System.Collections.Generic;
using System.Text;
using MediatorTask;
using NUnit.Framework;


namespace MediatorTask
{
    [TestFixture]
    public class MediatorTests
    {
        [Test]
        public void Register_SameCommandTwice_ThrowsHandlerAlreadyRegisteredException()
        {
            var mediator = new Mediator();
            var handler = new ConcreteCommandHandler();

            mediator.Register<ConcreteCommand, string, int>(handler);

            Assert.Throws<HandlerAlreadyRegisteredException>(() =>
                mediator.Register<ConcreteCommand, string, int>(handler));

        }
        [Test]
        public void Send_CommandWithoutHandler_ThrowsHandlerNotRegisteredException()
        {
            var mediator = new Mediator();
            var command = new ConcreteCommand();

            Assert.Throws<HandlerNotRegisteredException>(() =>
                mediator.Send(command, "test"));
        }
        [Test]
        public void Register_CommandHandler_SuccessfullyRegisters()
        {
            var mediator = new Mediator();
            var handler = new ConcreteCommandHandler();

            Assert.DoesNotThrow(() =>
                mediator.Register<ConcreteCommand, string, int>(handler));
        }
        [Test]
        public void Send_RegisteredCommand_ExecutesHandlerSuccessfully()
        {
            var mediator = new Mediator();
            var handler = new ConcreteCommandHandler();
            var command = new ConcreteCommand();

            mediator.Register<ConcreteCommand, string, int>(handler);

            var result = mediator.Send(command, "Johnny");

            Assert.That(result, Is.EqualTo(6));  
        }
    }
}