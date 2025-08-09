# Exchange Rate Comparer

Aplicación de consola en C# (.NET 8) que consulta múltiples APIs de tipo de cambio, compara las ofertas y devuelve la mejor tasa de conversión.

## Características
- Consulta 3 APIs reales: [ExchangeRate.host](https://exchangerate.host), [Frankfurter.app](https://www.frankfurter.app/), [CurrencyFreaks](https://currencyfreaks.com)
- Arquitectura limpia con inyección de dependencias.
- Manejo de errores y tolerancia a fallos.
- Pruebas unitarias con xUnit y Moq.
- Configuración de API key en `appsettings.json`.

## Requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Cuenta gratuita en [CurrencyFreaks](https://currencyfreaks.com) para obtener tu API key.

## Configuración
1. Clona este repositorio.
2. En Api3Privider coloca tu API Key.

   var url = $"Tu_API_Key={request.TargetCurrency}&base={request.SourceCurrency}";
