# Guía de entrega – Avance 2 (Sesión 30)

## Antes de la clase
1. `git push origin main` y esperar el check verde en la pestaña **Actions**.
2. Todos los integrantes hacen al menos un commit (`git config user.name/email` propios).
3. Capturas rotuladas (qué se ve + ejecución/commit): Actions en verde, resumen de cobertura
   (líneas y ramas), una prueba con mock (se ven `Setup` y `Verify`).
4. Entregar UN documento (Word o PDF) por Moodle con el orden pedido.

## Qué mostrar en vivo
- `dotnet test GameGear.Tests` → todas en verde.
- `GameGear.Tests/Servicios/ServicioInventarioTests.cs` → `Setup` (stub) y `Verify` (mock).
- `coveragereport/index.html` o el resumen de Actions.
- `git log --oneline` → ciclos ROJO / VERDE / REFACTOR.

## Dónde está cada cosa de la rúbrica
| Rúbrica | Dónde |
|---|---|
| Pruebas unitarias xUnit (6) | `GameGear.Tests/Reglas`, `Servicios`, `Seguridad`, `Busqueda` |
| Mocks con Moq (4) | `GameGear.Tests/Servicios/ServicioInventarioTests.cs` |
| TDD (5) | Commits "TDD ciclo 1/2 - ROJO / VERDE / REFACTOR" |
| Pipeline y cobertura (3) | `.github/workflows/main.yml`, `coverlet.runsettings` |

## Preguntas típicas (para la pregunta individual)
- **Stub vs mock:** el stub solo devuelve datos preparados (`Setup...Returns`, p. ej. `IGestorProductos`);
  el mock además se usa para comprobar interacciones (`Verify`, p. ej. `INotificador`).
- **¿Por qué aislar `INotificador`?** Es una dependencia externa (correo/SMS): en una prueba no se debe
  enviar nada real, y así la prueba es rápida y repetible.
- **Cobertura de líneas vs ramas:** líneas = % de líneas ejecutadas; ramas = % de caminos de cada
  `if`/`?:` recorridos (verdadero y falso).
- **Rojo / verde / refactor:** la prueba falla → el mínimo código la pasa → se limpia el código sin cambiar
  el comportamiento y las pruebas siguen en verde.
- **Ciclo 1:** `CalcularCostoEnvio` (delivery S/ 12, gratis desde S/ 200, recojo gratis).
- **Ciclo 2:** `ServicioInventario.NotificarStockBajo` (alerta de stock bajo o de agotado).
