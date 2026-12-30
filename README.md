# HW-T05-07-12-2026

ClientsCRM (.NET 10, `HttpListener`, EF Core + PostgreSQL, Redis) у Docker Compose.

## Запуск
~~~bash
docker compose up -d --build
docker compose logs -f api
~~~

## Ендпойнти
- `GET http://localhost:5000/api/analytics` — аналітика по клієнтах (кешується в Redis, ключ `analytics`, TTL 5 хв).
- `GET http://localhost:5000/api/clients?phone=380500000000` — пошук клієнта за телефоном (кешується в Redis, ключ `client:phone:<phone>`, TTL 10 хв).

## Перевірка кешу
~~~powershell
Invoke-RestMethod "http://localhost:5000/api/clients?phone=380500000000"
docker exec -it clientscrm-redis redis-cli --scan --pattern "client:phone:*"
docker exec -it clientscrm-redis redis-cli TTL "client:phone:380500000000"
~~~

![Перевірка API та Redis](docs/proof-cache-and-api.png)

## Коротко про можливості Redis
- Типи даних: Strings, Hashes, Lists, Sets, Sorted Sets (ZSET).
- TTL та політики витіснення (LRU/LFU).
- Персистентність: RDB (знімки) та AOF (журнал запису).
- Pub/Sub, Streams, транзакції та Lua-скрипти.
