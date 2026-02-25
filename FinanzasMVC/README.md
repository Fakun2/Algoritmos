# Trabajo Práctico Final 2025 - FinanzasMVC

Aplicación ASP.NET Core MVC para registrar **gastos**, **ingresos** y **categorías**.

## Requisitos

- .NET 8 SDK
- Entity Framework Core CLI

Instalar herramienta de EF si no está instalada:

```bash
dotnet tool install --global dotnet-ef
```

## Configuración de base de datos

La aplicación usa SQLite local con esta conexión (`appsettings.json`):

```json
"FinanzasConexion": "Data Source=finanzas.db"
```

## Crear migraciones EF Core

Desde la carpeta del proyecto:

```bash
cd FinanzasMVC
dotnet restore
dotnet ef migrations add InicialCreate
dotnet ef database update
```

> También hay un inicializador de datos (`Data/InicializadorDatos.cs`) que carga categorías, un ingreso y un gasto de ejemplo.

## Ejecutar proyecto

```bash
cd FinanzasMVC
dotnet run
```

Abrir en navegador la URL indicada por consola.

## Comandos para subir a GitHub

```bash
git init
git add .
git commit -m "Primer commit - TP Final Finanzas MVC"
git branch -M main
git remote add origin <URL_REPO>
git push -u origin main
```
