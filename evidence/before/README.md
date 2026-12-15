# Baseline API Example & Evidence (Before `Goal.Icon`)

> **Execution Status:** **Not live-executed** (awaiting MongoDB Atlas cluster & local connection string). The request and expected response below are derived directly from `test_api_before.md`, `GoalController.cs`, and `CommBank-Server/Data/Goals.json`.

## Postman Request

- **Method:** `GET`
- **URL:** `http://localhost:5203/api/Goal/62a3f587102e921da1253d32`
- **Headers:**
  - `Accept: application/json`

## Expected Response (Pre-Modification `Goal` Model)

- **Expected HTTP Status:** `200 OK`
- **Expected Response Body (without `icon` property):**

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
  "userId": "62a29c15f4605c4c9fa7f306"
}
```
