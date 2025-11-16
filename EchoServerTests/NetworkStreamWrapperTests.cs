using EchoServer;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace EchoServerTests
{
    [TestFixture]
    public class NetworkStreamWrapperTests
    {
        [Test]
        public void Dispose_ShouldNotThrow_WhenCalledMultipleTimes()
        {
            // Arrange
            var wrapper = new NetworkStreamWrapper(null!);

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                wrapper.Dispose();
                wrapper.Dispose();
                wrapper.Dispose();
            });
        }
    }
}
