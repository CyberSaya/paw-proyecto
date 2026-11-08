# PAW – Programación Avanzada Web

Juan Diego Oporta Barrantes – Universidad Fidélitas

Repositorio del proyecto del curso. Cada tarea se entrega como una serie de commits descriptivos y se marca con un tag (`tarea2`, `tarea3`, ...). Para ver lo entregado en una tarea: **Tags** → elegir la tarea.

## Avance por tarea

| Tarea | Descripción | Tag |
|---|---|---|
| Tarea #2 | Tipo de cambio cargado desde `site.js` (no desde el controller), con caché en localStorage (TTL 1 hora) y widget flotante en la esquina superior derecha. | `tarea2` |
| Tarea #3 | Proyecto `PAW.MinimalAPI` con CRUD de Tasks mediante Minimal API, usando inyección de dependencias (DI/IoC) en lugar del DbContext; pantalla de Tasks en `PAW.Web` con el tipo de cambio. | `tarea3` |
| Tarea #4 | Pruebas unitarias con MSTest: proyecto `PAW.Tasks` (clase `Sync`) y `PAW.Tasks.Tests` con 15 pruebas (Arrange-Act-Assert, captura de consola con `Console.SetOut`). 15/15 aprobadas. | `tarea4` |

## Entregas anteriores

- **Semana 4 (entidades y UserRole):** se hizo sobre una versión anterior de la base del profesor, en el repositorio [paw-tarea-entidades-semana4](https://github.com/CyberSaya/paw-tarea-entidades-semana4).

## Cómo ejecutar

1. Ajustar la cadena de conexión en `PAW.DataAccess/MSSQL/ProductDbContext.cs`.
2. Abrir `PAW.sln` en Visual Studio.
3. Configure Startup Projects → Multiple startup projects → **PAW.API** y **PAW.Web** en Start.
4. Ejecutar con el perfil **https**.
