# Скриншоты Postman

## Финальный проект — трекер тренировок (WorkoutTracker.Api)

| Файл | Запрос | Что показывает |
|---|---|---|
| `final1.png` | GET `/api/programs` | список тренировочных программ, 200 OK |
| `final2.png` | POST `/api/programs` | создание программы, 201 Created |
| `final3.png` | GET `/api/exercises?onlyActive=true` | список активных упражнений, 200 OK |
| `final4.png` | POST `/api/activities` | создание активности, 201 Created |
| `final5.png` | GET `/api/activities?date=2026-07-23` | активности за день, 200 OK |
| `final6.png` | GET `/api/activities?year=2026&month=7` | активности за месяц, 200 OK |
| `final7.png` | GET `/api/activities/summary?date=2026-07-23` | сводка за день и цвет стикера (green), 200 OK |
| `final8.png` | POST `/api/activities` (minutes=2000) | срабатывание суточного лимита 1440, 400 Bad Request |
| `swagger.png` | Swagger UI | автодокументация всех трёх контроллеров |

## HTTP-задание

| Файл | Запрос | Что показывает |
|---|---|---|
| `http1.png` | GET курсы валют ЦБ РФ на 14.01.2025 | XML с курсами, 200 OK |
| `http2.png` | POST создание пользователя (dummy.restapiexample.com) | 200 OK |
| `http3.png` | GET список пользователей (dummy.restapiexample.com) | 200 OK |
