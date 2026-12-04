using System.Security.AccessControl;
using System.IO;
using System.Net.Sockets;
namespace Resource_Management
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var resource = new DisposableResource())
            {
                // Use the resource
                // The Dispose method will be automatically called when this block is exited.
            }

            using (var reader = new StreamReader("example.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
            // The StreamReader will be automatically closed and resources released.

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Execute SQL commands
            }
            // The SqlConnection will be automatically closed and resources released.
        }

        using (var client = new TcpClient("example.com", 80))
{
    using (var stream = client.GetStream())
    {
        // Read and write to the network stream
    }
}
// Both TcpClient and NetworkStream will be automatically closed and resources released.

using (ResourceType resource = new ResourceType())
{
    // Code that uses the resource
    // The resource will be automatically disposed when the block is exited
}

    }
}
