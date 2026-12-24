var tcpServer = new Server(7777, 4);
await tcpServer.StartAsync(CancellationToken.None);
