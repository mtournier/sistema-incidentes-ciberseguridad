# Sistema de Gestión de Incidentes de Ciberseguridad

Aplicación para registrar y gestionar incidentes de ciberseguridad (phishing y ransomware) sobre los activos informáticos de una organización, calculando la severidad de cada incidente y controlando el acceso por roles.

Proyecto académico de **Programación 2** (Universidad ORT, 2026). Desarrollado en equipo por **Matías Tournier** y **Joaquín Saavedra**.

## Stack

- C# / .NET 10
- ASP.NET Core MVC
- Bootstrap
- Programación Orientada a Objetos y arquitectura por capas

## Arquitectura

Solución dividida en tres proyectos:

- **Dominio** — biblioteca de clases con el modelo y la lógica de negocio.
- **AplicacionWeb** — interfaz web en ASP.NET Core MVC (controllers + views).
- **AplicacionDeConsola** — punto de entrada de consola para pruebas del dominio.

## Conceptos de POO aplicados

- **Herencia:** clase abstracta `Incidente` con subclases `Phishing` y `Ramsomware`.
- **Polimorfismo:** cálculo de severidad y validaciones específicas por tipo de incidente.
- **Interfaces:** `IValidable` (validación) e `IComparable` (ordenamiento).
- **Encapsulamiento:** propiedades con getters/setters y validaciones.
- **Enums:** `Estado` (ABIERTO, EN_ANALISIS, CONTENIDO, CERRADO), `Rol` (ANONIMO, OPERADOR, ADMIN), `TipoActivo` (PC, SERVER, MOVIL).

## Entidades principales

`Persona`, `Cuenta`, `Usuario`, `Activo`, `Incidente` (→ `Phishing`, `Ramsomware`) y la clase orquestadora `Sistema`.

## Funcionalidades

- Registro y login de usuarios con control de acceso por rol.
- Alta y listado de personas, cuentas y activos.
- Registro de incidentes y su asociación al activo afectado.
- Ordenamiento de incidentes por severidad (decreciente).
- Detección de activos que carecen de backup.

## Cómo ejecutarlo

Requiere el **SDK de .NET 10**.

```bash
# Aplicación web
dotnet run --project AplicacionWeb

# Aplicación de consola
dotnet run --project P2Obligatorio1
```

## Estructura

```
Dominio/           # Modelo, herencia, interfaces y enums
AplicacionWeb/     # ASP.NET Core MVC (Controllers, Views, wwwroot)
P2Obligatorio1/    # Aplicación de consola
P2Obligatorio1.slnx
```
