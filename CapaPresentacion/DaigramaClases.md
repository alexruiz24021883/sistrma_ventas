``` mermaid

deploymentDiagram
    node "PC Estación de Trabajo (Cliente)" {
        artifact "SistemaVentas.exe" <<C# .NET Framework 4.7.2>>
    }

    node "Servidor de Datos" {
        database "DB_SISTEMA_VENTA" <<SQL Server 2019>>
    }

    "PC Estación de Trabajo (Cliente)" -- "Cadena de Conexión (ADO.NET)" : "TCP/IP"

```