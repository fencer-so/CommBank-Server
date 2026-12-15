# Post-Modification API Example & Evidence (After `Goal.Icon`)

> **Execution Status:** **Not live-executed** (awaiting MongoDB Atlas cluster & local connection string). Offline unit tests in `CommBank.Tests/GoalIconTests.cs` verify `Goal.Icon` binding, camelCase `"icon"` JSON serialization, BSON round-trip, and `GoalController` `Update`/`Get` behavior via an in-memory service.

## Step 1 — Postman PUT Request (Set Icon)

- **Method:** `PUT`
- **URL:** `http://localhost:5203/api/Goal/62a3f587102e921da1253d32`
- **Headers:**
  - `Content-Type: application/json`

### Request Body (Official `test_api_after.md` Minimal Payload)

```json
{
  "icon": "🤺"
}
```

> **Implementation Note:** Because `GoalController.Update` (`PUT /api/Goal/{id}`) performs full-document replacement via `ReplaceOneAsync`, sending only `{"icon": "🤺"}` sets omitted fields (`name`, `targetAmount`, `balance`, etc.) to their defaults. To preserve all existing `Goal` fields when calling `PUT`, include the full document alongside `"icon"`:

```json
{
  "id": "62a3f587102e921da1253d32",
  "name": "House Down Payment",
  "targetAmount": 100000,
  "targetDate": "2025-01-08T05:00:00Z",
  "balance": 73501.82,
  "created": "2022-06-11T01:53:10.857Z",
  "transactionIds": null,
  "tagIds": null,
  "userId": "62a29c15f4605c4c9fa7f306",
  "icon": "🤺"
}
```

- **Expected HTTP Status:** `204 No Content`

## Step 2 — Postman GET Request (Verify Icon in Response)

- **Method:** `GET`
- **URL:** `http://localhost:5203/api/Goal/62a3f587102e921da1253d32`
- **Headers:**
  - `Accept: application/json`

### Expected Response (Full-Document `PUT` Preserving Existing Properties)

- **Expected HTTP Status:** `200 OK`

```json
{
  "id": "62a3f587102e921da1253d32",
  "name": "House Down Payment",
  "targetAmount": 100000,
  "targetDate": "2025-01-08T05:00:00Z",
  "balance": 73501.82,
  "created": "2022-06-11T01:53:10.857Z",
  "transactionIds": null,
  "tagIds": null,
  "userId": "62a29c15f4605c4c9fa7f306",
  "icon": "🤺"
}
```

### Expected Response for Existing Unmodified Seeded Goals (e.g., `62a3f5e0102e921da1253d33`)

- **Expected HTTP Status:** `200 OK`

```json
{
  "id": "62a3f5e0102e921da1253d33",
  "name": "Tesla Model Y",
  "targetAmount": 60000,
  "targetDate": "2022-09-01T04:00:00Z",
  "balance": 43840.02,
  "created": "2022-06-11T01:54:40.95Z",
  "transactionIds": null,
  "tagIds": null,
  "userId": "62a29c15f4605c4c9fa7f306",
  "icon": null
}
```
