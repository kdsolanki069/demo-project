# Module API Endpoint Details

Base URL for local development:

```text
http://localhost:5182
```

Run the API:

```powershell
dotnet run --project Module.Api
```

Swagger UI:

```text
http://localhost:5182/swagger
```

All error responses use `ProblemDetails`.

## 1. Get All Orders

Returns the seeded dummy order list plus any orders added while the API is running.

```text
GET /api/orders
```

```powershell
curl.exe -X GET "http://localhost:5182/api/orders" `
  -H "Accept: application/json"
```

## 2. Get Order By Id

Returns one order by id.

```text
GET /api/orders/{id}
```

```powershell
curl.exe -X GET "http://localhost:5182/api/orders/1001" `
  -H "Accept: application/json"
```

## 3. Create Order

Adds a new order into the in-memory repository list. Duplicate prevention checks the customer name and full shipping address. Duplicate requests return `409 Conflict`.

```text
POST /api/orders
```

```powershell
curl.exe -X POST "http://localhost:5182/api/orders" `
  -H "Content-Type: application/json" `
  -H "Accept: application/json" `
  -d "{\"customerName\":\"New Customer\",\"details\":{\"priority\":3,\"shippingAddress\":{\"line1\":\"10 Test Street\",\"city\":\"Mumbai\",\"country\":\"India\"}},\"domainMetadata\":{\"correlationId\":\"created-demo\",\"value\":{\"externalId\":202,\"label\":\"catalog-demo\"}}}"
```

## 4. Replace Order

Replaces the full order data for an existing order.

```text
PUT /api/orders/{id}
```

```powershell
curl.exe -X PUT "http://localhost:5182/api/orders/1001" `
  -H "Content-Type: application/json" `
  -H "Accept: application/json" `
  -d "{\"customerName\":\"Updated Customer\",\"status\":\"Shipped\",\"details\":{\"priority\":4,\"shippingAddress\":{\"line1\":\"20 Updated Road\",\"city\":\"Delhi\",\"country\":\"India\"}},\"domainMetadata\":{\"correlationId\":\"updated-demo\",\"value\":{\"externalId\":303,\"label\":\"updated-catalog\"}}}"
```

## 5. Patch Order

Updates selected fields on an existing order.

```text
PATCH /api/orders/{id}
```

```powershell
curl.exe -X PATCH "http://localhost:5182/api/orders/1001" `
  -H "Content-Type: application/json" `
  -H "Accept: application/json" `
  -d "{\"status\":\"Packed\"}"
```

## 6. Delete Order

Deletes an existing order from the in-memory repository list and returns a confirmation message.

```text
DELETE /api/orders/{id}
```

```powershell
curl.exe -X DELETE "http://localhost:5182/api/orders/1001" `
  -H "Accept: application/json"
```

Success response:

```json
{
  "orderId": 1001,
  "message": "Order '1001' deleted successfully.",
  "deleted": true
}
```


## 7. Get All Orders Minimal API

Returns the same repository-backed dummy order list through a Minimal API endpoint.

```text
GET /api/minimal/orders
```

```powershell
curl.exe -X GET "http://localhost:5182/api/minimal/orders" `
  -H "Accept: application/json"
```
