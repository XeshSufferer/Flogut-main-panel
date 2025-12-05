# API Документация - Управляющий сервер

## Авторизация

Все запросы к API требуют Bearer токен в заголовке:
```
Authorization: Bearer <your-secret-key>
```

## Управление конфигурациями доменов

### `GET /api/domain-configs`
Получить все конфигурации доменов.

**Ответ:** `200 OK`
```json
[
  {
    "domain": "example.com",
    "backendUrl": "http://backend.example.com",
    "defenseType": "none",
    "cacheTTL": 0,
    "rateLimit": 100,
    "rateLimitBan": 60
  }
]
```

### `GET /api/domain-configs/{domain}`
Получить конфигурацию конкретного домена.

**Ответ:** `200 OK` или `404 Not Found`

### `POST /api/domain-configs`
Создать или обновить конфигурацию домена.

**Тело запроса:**
```json
{
  "domain": "example.com",
  "backendUrl": "http://backend.example.com",
  "defenseType": "none",
  "cacheTTL": 300,
  "rateLimit": 100,
  "rateLimitBan": 60
}
```

**Ответ:** `200 OK`

### `DELETE /api/domain-configs/{domain}`
Удалить конфигурацию домена.

**Ответ:** `200 OK` или `404 Not Found`

---

## Управление прокси-нодами

### `GET /api/proxy-nodes`
Получить список всех прокси-нод.

**Query параметры:**
- `region` (опционально) - фильтр по региону
- `isAlive` (опционально) - фильтр по статусу (true/false)

**Пример:** `GET /api/proxy-nodes?region=russia&isAlive=true`

**Ответ:** `200 OK`
```json
[
  {
    "id": "node-id-123",
    "ip": "192.168.1.1",
    "region": "russia",
    "isAlive": true,
    "configsCount": 5
  }
]
```

### `GET /api/proxy-nodes/{nodeId}`
Получить информацию о конкретной ноде.

**Ответ:** `200 OK` или `404 Not Found`
```json
{
  "id": "node-id-123",
  "ip": "192.168.1.1",
  "region": "russia",
  "isAlive": true,
  "configs": [
    {
      "domain": "example.com",
      "proxyIp": "192.168.1.1",
      "proxyPort": 80
    }
  ]
}
```

### `DELETE /api/proxy-nodes/{nodeId}`
Удалить прокси-ноду.

**Ответ:** `200 OK` или `404 Not Found`

### `PATCH /api/proxy-nodes/{nodeId}/status`
Обновить статус ноды (alive/dead).

**Тело запроса:**
```json
{
  "isAlive": true
}
```

**Ответ:** `200 OK`

---

## Управление конфигами нод

### `POST /api/proxy-nodes/{nodeId}/configs`
Назначить конфиг домена ноде.

**Тело запроса:**
```json
{
  "domain": "example.com",
  "backendUrl": "http://backend.example.com",
  "defenseType": "none",
  "cacheTTL": 300,
  "rateLimit": 100,
  "rateLimitBan": 60
}
```

**Ответ:** `200 OK` или `400 Bad Request`

### `GET /api/proxy-nodes/{nodeId}/configs`
Получить все конфиги ноды.

**Ответ:** `200 OK` или `404 Not Found`
```json
[
  {
    "domain": "example.com",
    "backendUrl": "http://backend.example.com",
    "defenseType": "none",
    "cacheTTL": 300,
    "rateLimit": 100,
    "rateLimitBan": 60
  }
]
```

### `DELETE /api/proxy-nodes/{nodeId}/configs/{domain}`
Удалить конфиг домена у ноды.

**Ответ:** `200 OK` или `404 Not Found`

### `POST /api/proxy-nodes/{nodeId}/configs/batch`
Массовое назначение конфигов одной ноде.

**Тело запроса:**
```json
[
  {
    "domain": "example.com",
    "backendUrl": "http://backend.example.com",
    "defenseType": "none",
    "cacheTTL": 300,
    "rateLimit": 100,
    "rateLimitBan": 60
  },
  {
    "domain": "another.com",
    "backendUrl": "http://backend.another.com",
    "defenseType": "none",
    "cacheTTL": 300,
    "rateLimit": 50,
    "rateLimitBan": 30
  }
]
```

**Ответ:** `200 OK`
```json
{
  "message": "Processed 2 configs, 2 successful",
  "results": [
    {
      "domain": "example.com",
      "success": true,
      "error": null
    }
  ]
}
```

### `POST /api/proxy-nodes/configs/assign-multiple`
Назначить конфиг нескольким нодам одновременно.

**Тело запроса:**
```json
{
  "nodeIds": ["node-id-1", "node-id-2", "node-id-3"],
  "config": {
    "domain": "example.com",
    "backendUrl": "http://backend.example.com",
    "defenseType": "none",
    "cacheTTL": 300,
    "rateLimit": 100,
    "rateLimitBan": 60
  }
}
```

**Ответ:** `200 OK` или `400 Bad Request`

---

## Регистрация нод (Legacy)

### `POST /api/proxy-nodes/register`
Регистрация новой прокси-ноды (для обратной совместимости с прокси-нодами).

**Тело запроса:**
```json
{
  "ip": "192.168.1.1",
  "region": "russia"
}
```

**Ответ:** `200 OK`
```json
{
  "id": "node-id-123"
}
```

---

## Примеры использования

### Создание конфига домена и назначение его нодам

```bash
# 1. Создать конфиг домена
curl -X POST http://localhost:8080/api/domain-configs \
  -H "Authorization: Bearer supersecretpass123" \
  -H "Content-Type: application/json" \
  -d '{
    "domain": "example.com",
    "backendUrl": "http://backend.example.com",
    "defenseType": "none",
    "cacheTTL": 300,
    "rateLimit": 100,
    "rateLimitBan": 60
  }'

# 2. Назначить конфиг нескольким нодам
curl -X POST http://localhost:8080/api/proxy-nodes/configs/assign-multiple \
  -H "Authorization: Bearer supersecretpass123" \
  -H "Content-Type: application/json" \
  -d '{
    "nodeIds": ["node-id-1", "node-id-2"],
    "config": {
      "domain": "example.com",
      "backendUrl": "http://backend.example.com",
      "defenseType": "none",
      "cacheTTL": 300,
      "rateLimit": 100,
      "rateLimitBan": 60
    }
  }'
```

### Получение списка нод с фильтрацией

```bash
# Все ноды в регионе "russia"
curl -X GET "http://localhost:8080/api/proxy-nodes?region=russia" \
  -H "Authorization: Bearer supersecretpass123"

# Только активные ноды
curl -X GET "http://localhost:8080/api/proxy-nodes?isAlive=true" \
  -H "Authorization: Bearer supersecretpass123"
```

