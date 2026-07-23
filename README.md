## Requisitos previos
Antes de ejecutar o testear el proyecto debe tener instalado lo siguiente:

- .NET SDK 8
- Visual Studio (Opcional)

Puede verificar las versiones de .NET instaladas en su computadora con el siguiente comando:
```bash
dotnet --list-sdks
```
Debe aparecer una versión `8.0.x`.

## Cómo ejecutar el proyecto
1. Abra una terminal en la carpeta raíz de la solución (`PruebaTecnicaBancoLafise`).
2. Restaure las dependencias:

```bash
dotnet restore PruebaTecnicaBancoLafise.sln
```

3. Ejecute la API:

```bash
dotnet run --project PruebaTecnicaBancoLafise/PruebaTecnicaBancoLafise.csproj
```

También puede abrir la solución `PruebaTecnicaBancoLafise.sln` en Visual Studio y ejecutarla.

4. Una vez iniciada la aplicación, ya puede consumir los endpoints en la URL indicada por la consola (pueden ser `https://localhost:7060` o `http://localhost:5128`; en caso contrario, revise los valores que entregue la consola para estar seguros) o puede ejecutar los endpoints utilizando la collecion de postman la cual se encuentra en el repositorio con el nombre ```Prueba Tecnica Lafise.postman_collection.json```. Caso contrario puede saltarse a las pruebas.

## Cómo ejecutar las pruebas
Ejecute el siguiente comando desde la carpeta raiz de la solución:
```bash
dotnet test PruebaTecnicaBancoLafise.Tests/PruebaTecnicaBancoLafise.Tests.csproj
```

Debera ver como resultado lo siguiente (La duracion puede variar):
```bash
Correctas! - Con error:     0, Superado:    10, Omitido:     0, Total:    10, Duración: 463 ms - PruebaTecnicaBancoLafise.Tests.dll (net8.0)
```

### Documentación
En el ambiente de desarrollo, al iniciar la API se abrira la interfaz de la documentación o puede navegar mediante la sigueinte URL:
```text
https://localhost:7060/scalar
```
o, si utiliza el perfil HTTP:
```text
http://localhost:5128/scalar
```
Desde la documentación usted podra ejecutar los endpoints, aunque tambien puede hacerlo desde la collecion de postman que se encuentra en el repositorio del proyecto con el nombre ```Prueba Tecnica Lafise.postman_collection.json```.

## Endpoints disponibles

| Método | Ruta | Descripción |
|--------|------|-------------|
| `POST` | `/api/clients` | Crear perfil del cliente |
| `POST` | `/api/accounts` | Crear cuenta bancaria |
| `GET` | `/api/accounts/{accountNumber}/balance` | Consultar saldo |
| `POST` | `/api/transactions/deposits` | Registrar deposito |
| `POST` | `/api/transactions/withdrawals` | Registrar retiro |
| `GET` | `/api/transactions/{accountNumber}` | Historial de transacciones |

### Ejemplos de solicitud
Tambien puede usar la collecion de POSTMAN adjunta en el repositorio para ejecutar las pruebas.

**Crear cliente**

```json
POST /api/clients
{
  "identidad": "0803200000084",
  "nombre": "Brayan Alvarez",
  "fechaNacimiento": "2000-01-07",
  "sexo": "Masculino",
  "ingresos": 25000
}
```

**Crear cuenta**

```json
POST /api/accounts
{
  "clienteId": 1,
  "numeroCuenta": "4839201573849201",
  "saldoInicial": 1000
}
```

**Deposito**

```json
POST /api/transactions/deposits
{
  "numeroCuenta": "4839201573849201",
  "monto": 500
}
```

**Retiro**

```json
POST /api/transactions/withdrawals
{
  "numeroCuenta": "4839201573849201",
  "monto": 200
}
```