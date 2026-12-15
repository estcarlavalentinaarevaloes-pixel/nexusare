# NEXUS — Misión 02: Rastro Anómalo (comunicación TCP/IP)

Proyecto de consola C# / .NET 8 que conserva la lógica de la Misión 02 y añade comunicación por red local mediante TCP.

## Modos
- **NEXUS A (servidor):** escucha conexiones entrantes en el puerto 5050 (o el puerto elegido) y procesa los comandos recibidos usando `SistemaMision02`.
- **NEXUS B (cliente):** se conecta a la dirección IP de NEXUS A y envía comandos; recibe las respuestas de IRIS.

## Ejecutar
1. Abrir la carpeta `NEXUS_Red_IP` en Visual Studio o ejecutar `dotnet run`.
2. En la primera consola seleccionar `1` para iniciar NEXUS A.
3. En una segunda consola ejecutar el mismo programa y seleccionar `2` para NEXUS B.
4. Si ambos procesos están en el mismo equipo, usar `127.0.0.1`. Si están en equipos distintos, escribir la IPv4 del equipo servidor obtenida con `ipconfig`. Ambos equipos deben estar en la misma red y el firewall debe permitir el puerto TCP elegido.
5. Probar comandos: `ESTADO`, `ESCANEAR` (tres veces), `REGISTROS`, `ANALIZAR`, `RECUPERAR`, `AYUDA`.
6. Escribir `DESCONECTAR` para cerrar la sesión.

## Importante sobre las IP
`127.0.0.1` es la dirección de loopback: sirve para probar cliente y servidor en el mismo computador. No conecta dos computadores diferentes. Para una prueba entre dos equipos, se necesita que el compañero ejecute NEXUS A y que NEXUS B se conecte a su IPv4, o viceversa.

## Alcance de esta entrega
El código implementa el servidor TCP, el cliente TCP, el intercambio de comandos y respuestas, una sesión con múltiples operaciones y el cierre mediante `DESCONECTAR`. La conexión real entre dos computadoras depende de disponer de un segundo equipo, una red compartida y permisos de firewall. No se afirma que esa prueba física se haya realizado.
