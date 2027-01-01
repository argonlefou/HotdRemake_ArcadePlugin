using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using BepInEx.Logging;

namespace HotdRemake_ArcadePlugin_202207
{
    internal sealed class SindenRecoilTcpClient : System.IDisposable
    {
        private const string ServerAddress = "127.0.0.1";
        private const int TimeoutMilliseconds = 1000;

        private readonly ManualLogSource _logger;
        private readonly Queue<string> _commands = new Queue<string>();
        private readonly object _sync = new object();
        private readonly Thread _worker;
        private readonly int _port;
        private bool _stopping;

        public SindenRecoilTcpClient(ManualLogSource logger, int port)
        {
            _logger = logger;
            _port = port;
            _worker = new Thread(ProcessCommands);
            _worker.IsBackground = true;
            _worker.Name = "Sinden recoil TCP client";
            _worker.Start();
        }

        public void SetTriggerRecoilEnabled(int playerIndex, bool enabled)
        {
            if (playerIndex < 0 || playerIndex > 1)
                throw new System.ArgumentOutOfRangeException("playerIndex");

            string command = (playerIndex + 1).ToString() + "K" + (enabled ? "1" : "0");
            lock (_sync)
            {
                if (_stopping)
                    return;

                _commands.Enqueue(command);
                Monitor.Pulse(_sync);
            }
        }

        public void Dispose()
        {
            lock (_sync)
            {
                if (_stopping)
                    return;

                _stopping = true;
                Monitor.PulseAll(_sync);
            }

            // Give the final re-enable command time to finish before the game exits.
            _worker.Join(TimeoutMilliseconds * 2);
        }

        private void ProcessCommands()
        {
            while (true)
            {
                string command;
                lock (_sync)
                {
                    while (_commands.Count == 0 && !_stopping)
                        Monitor.Wait(_sync);

                    if (_commands.Count == 0 && _stopping)
                        return;

                    command = _commands.Dequeue();
                }

                SendCommand(command);
            }
        }

        private void SendCommand(string command)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {
                    client.SendTimeout = TimeoutMilliseconds;
                    client.Connect(ServerAddress, _port);

                    // Sinden replies "1" or "0" (lightgun found or not) to this query,
                    // which proves it has read the command preceding it.
                    string query = command[0] == '1' ? "Q11" : "QB1";
                    byte[] data = Encoding.ASCII.GetBytes(command + "\n" + query + "\n");
                    using (NetworkStream stream = client.GetStream())
                    {
                        stream.Write(data, 0, data.Length);

                        // Sinden crashes on a reset connection, which closing with unread
                        // data causes. So end our side, then read until Sinden closes.
                        client.Client.Shutdown(SocketShutdown.Send);
                        if (!client.Client.Poll(TimeoutMilliseconds * 1000, SelectMode.SelectRead))
                        {
                            // Keep waiting: abandoning the connection can also reset it later.
                            _logger.LogWarning("Sinden has not responded to " + command
                                + ". It handles one client at a time; check that nothing else is connected,"
                                + " such as the Sinden test message box.");
                        }

                        int reply = stream.ReadByte();
                        int next = reply;
                        while (next != -1)
                            next = stream.ReadByte();

                        if (reply == '1')
                            _logger.LogMessage("Sinden recoil TCP command confirmed: " + command);
                        else if (reply == '0')
                            _logger.LogWarning("Sinden has no lightgun for player " + command[0] + " (" + command + ")");
                        else
                            _logger.LogWarning("Sinden closed the connection without confirming " + command);
                    }
                }
            }
            catch (SocketException ex)
            {
                _logger.LogWarning("Sinden recoil TCP command failed (" + command + "): " + ex.Message);
            }
            catch (IOException ex)
            {
                _logger.LogWarning("Sinden recoil TCP command not confirmed (" + command + "): " + ex.Message);
            }
            catch (System.ObjectDisposedException ex)
            {
                _logger.LogWarning("Sinden recoil TCP command failed (" + command + "): " + ex.Message);
            }
        }
    }
}
