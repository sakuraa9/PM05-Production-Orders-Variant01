# Производственные заказы ПМ.05

Учебный проект варианта 01. Предметная область — автоматизация анализа продаж товаров и услуг. Реализован участок производственных заказов на C#/.NET 10 и MySQL 8.

## Первоначальный запуск

Установите .NET SDK 10 и Docker Desktop с Linux containers. В PowerShell из корня проекта задайте локальные секреты. Команды создают случайные значения для учебного стенда. Сохраните их безопасно для повторного запуска и не добавляйте в Git.

```powershell
$env:PP05_ROOT_PASSWORD = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
$env:PP05_APP_PASSWORD = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
$env:PP05_ROLE_PASSWORD = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
$env:PP05_ADMIN_PASSWORD = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
$env:PP05_STUDENT_PASSWORD = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
$env:PP05_SERVER_DB = "Server=127.0.0.1;Port=33405;User ID=root;Password=$env:PP05_ROOT_PASSWORD;Allow User Variables=true"
$env:PP05_ADMIN_DB = "Server=127.0.0.1;Port=33405;Database=pp05_v01;User ID=root;Password=$env:PP05_ROOT_PASSWORD;Allow User Variables=true"
$env:PP05_DB = "Server=127.0.0.1;Port=33405;Database=pp05_v01;User ID=pp05_app;Password=$env:PP05_APP_PASSWORD;Allow User Variables=true"
docker compose up -d --wait
dotnet restore
dotnet run -- --init
dotnet run
```

Откройте http://127.0.0.1:5055. Учебные логины `admin` и `student` используют значения `PP05_ADMIN_PASSWORD` и `PP05_STUDENT_PASSWORD`, заданные при инициализации. При повторном запуске используйте те же секреты, запустите контейнер и приложение без `--init`.

## Проверки

В отдельном терминале с теми же переменными окружения выполните

```powershell
dotnet run --project tests/Verifier.csproj
dotnet run -- --import
dotnet run -- --query checks.sql
```

Для остановки используйте `docker compose stop`. Проверки создают временные записи и удаляют их после выполнения.

## Расчёт и файлы

Стоимость строки равна количеству изделий, умноженному на сумму стоимости материалов и операций на одно изделие. Нормы агрегируются отдельно по изделию. Итог округляется до копеек. Для V01-01 при количестве 2 итог составляет 14786,50 руб., при количестве 3 — 22179,74 руб.

- `schema.sql` и `objects.sql` — структура и объекты MySQL.
- `dataset.json`, `customers.json` — учебные данные. Единицы материалов указаны в данных, ставки операций выражены в рублях за час.
- `ER.pdf` — схема сущностей и ключей.
- `tests/` — проверочный проект.
- `logs/` — сохранённые результаты проверок. Отчёт и презентация передаются отдельно.
В репозитории customers.json содержит вымышленные учебные данные. Исходные контактные данные исключены из публикации.
