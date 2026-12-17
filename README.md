# Учёт работников (Employee Accounting)

Система учёта сотрудников компании, реализованная на платформе .NET 10.
Проект выполнен в два этапа: от двухзвенного десктопного приложения с прямым подключением к PostgreSQL до трёхзвенной клиент-серверной архитектуры с ASP.NET Core Web API, Entity Framework Core, генерацией Word-документов через Aspose.Words, контейнеризацией в Docker и настроенным CI/CD.

## Функциональность

- Просмотр списка сотрудников с фильтрацией по ФИО, периоду даты рождения, отделу, должности и статусу (включая уволенных).
- Создание, просмотр, редактирование, увольнение (мягкое скрытие) и полное удаление карточек сотрудников.
- Хранение фотографии сотрудника (с проверкой формата и ограничения размера до 10 МБ).
- Серверная валидация данных (обязательные поля, формат телефона, неотрицательный оклад, корректность дат).
- Автоматическое применение миграций EF Core и первичное заполнение справочников (отделы, должности, города) и шаблона документа при старте сервера.
- Формирование карточки сотрудника в формате `.docx` с помощью Aspose.Words на основе шаблона с Content Controls, хранящегося в базе данных.
- Работа клиента и сервера по защищённому протоколу HTTPS (самоподписанный сертификат с проверкой отпечатка) и авторизация запросов по API-токену.

## Архитектура и структура решения

Во втором этапе приложение разделено на три независимых звена: десктопный клиент (WinForms), веб-сервер (ASP.NET Core Web API на Kestrel) и СУБД (PostgreSQL). Клиент не имеет доступа к базе данных напрямую и общается только с API по HTTPS.

Состав решения `EmployeeAccounting.slnx`:
- `EmployeeAccounting.Domain` — доменные сущности (`Employee`, `Department`, `Post`, `City`, `DocumentTemplate`).
- `EmployeeAccounting.Application` — бизнес-логика, валидация, сервисы и интерфейсы репозиториев.
- `EmployeeAccounting.Infrastructure` — работа с PostgreSQL через Entity Framework Core (`AppDbContext`, конфигурации Fluent API, миграции, репозитории, инициализатор БД) и генератор документов на базе Aspose.Words.
- `EmployeeAccounting.Api` — серверная часть на ASP.NET Core Web API (контроллеры, DTO, middleware авторизации и обработки ошибок, Swagger, эндпоинт `/health`).
- `EmployeeAccounting` — клиентское приложение Windows Forms (`HttpClient`, работа с REST API и самоподписанным SSL-сертификатом).
- `scripts/generate-cert.sh` — скрипт генерации самоподписанного SSL-сертификата (`.pfx` для Kestrel и `.crt` для клиента) с выводом SHA-256 отпечатка.
- `Dockerfile` и `docker-compose.yml` — сборка и развёртывание серверной части и PostgreSQL в изолированной Docker-сети.

## Технологический стек

- C#, .NET 10
- ASP.NET Core Web API (Kestrel), Swagger / OpenAPI
- Entity Framework Core 10, Npgsql, PostgreSQL 17
- Windows Forms (клиент под Windows)
- Aspose.Words, SkiaSharp (генерация `.docx` на Linux-контейнере)
- Docker, Docker Compose
- GitHub Actions (CI/CD)

## Ветвление и GitFlow

Разработка велась по модели GitFlow: новая функциональность разрабатывалась в отдельных feature-ветках от `Develop`, после чего вливалась обратно в `Develop`.

- `result_first_part` — завершённый **1-й этап** (двухзвенная архитектура: WinForms + прямой доступ к PostgreSQL через Npgsql, асинхронные операции `async/await`).
- `Develop` — основная ветка разработки с готовым **2-м этапом** (трёхзвенная архитектура: EF Core, ASP.NET Core Web API, перевод WinForms на REST API, Aspose.Words, Docker и CI/CD).
- `main` — релизная ветка (после слияния `Develop` в `main` автоматически запускается CD-пайплайн).

Основные feature-ветки второго этапа:
- `ef_core_feature` — перевод слоя доступа к данным на Entity Framework Core и миграции.
- `feature/aspnet-web-api` — реализация серверной части на ASP.NET Core Web API (Kestrel).
- `feature/winforms-rest-client` — перевод клиента WinForms на работу по REST API поверх HTTPS.
- `feature_1` — генерация карточки сотрудника в `.docx` через Aspose.Words и хранение шаблона в БД.
- `feature/docker` — контейнеризация (`Dockerfile`, `docker-compose.yml`, скрипт сертификата, `/health`).
- `feature/ci-cd` — настройка пайплайна GitHub Actions.

## Запуск готовой виртуальной машины (VMware Workstation, x86_64)

Для проверки подготовлен готовый образ `EmployeeAccounting-Server-x64.ova` (Ubuntu Server 24.04 `x86_64`, Docker Compose, наполненная тестовыми сотрудниками БД):

1. Импортировать `.ova` в VMware Workstation (`File -> Open`) и запустить виртуальную машину.
2. На экране консоли ВМ (до входа) автоматически отобразятся полученный по DHCP IP-адрес (`VM IPv4`), данные входа и отпечаток сертификата.
3. Параметры готовой ВМ:
   - Вход в ОС / SSH: `project` / `aboba`
   - База данных: `employee_accounting`, пользователь `postgres`, пароль `aboba`
   - API-токен (`API_TOKEN`): `aboba`
   - Пароль сертификата (`CERT_PASSWORD`): `aboba`
   - Порты API: `5000` (HTTP, редирект 307 на HTTPS) и `5001` (HTTPS)
   - SHA-256 отпечаток сертификата: `C8:FC:B3:40:4D:51:E2:D1:86:7E:76:9A:6F:D2:59:77:48:6E:24:91:FB:46:09:4E:4C:D8:D4:A3:15:39:7A:D8`

## Запуск серверной части с нуля (Ubuntu / Linux с Docker)

База данных PostgreSQL запускается внутри закрытой Docker-сети `backend` без проброса порта `5432` наружу — доступ к ней имеет только контейнер API.

1. Клонировать репозиторий и перейти в каталог проекта:
   ```bash
   git clone -b main https://github.com/youdancelikethejunysky/Employee-accounting-C-project.git
   cd Employee-accounting-C-project
   ```

2. Создать файл `.env` на основе `.env.example` (файл `.env` добавлен в `.gitignore` и не хранится в репозитории):
   ```env
   POSTGRES_DB=employee_accounting
   POSTGRES_USER=postgres
   POSTGRES_PASSWORD=aboba
   API_TOKEN=aboba
   CERT_PASSWORD=aboba
   API_HTTP_PORT=5000
   API_HTTPS_PORT=5001
   ```

3. Сгенерировать самоподписанный SSL-сертификат для IP-адреса сервера (пароль сертификата должен совпадать с `CERT_PASSWORD` из `.env`):
   ```bash
   chmod +x scripts/generate-cert.sh
   ./scripts/generate-cert.sh <IP_СЕРВЕРА> aboba
   ```
   Скрипт создаст `./certs/server.pfx` и `./certs/server.crt`, а также выведет в консоль `SHA-256 Thumbprint` сертификата для настройки клиента.

4. Открыть порты в файрволе (если включён `ufw`):
   ```bash
   sudo ufw allow 5000/tcp
   sudo ufw allow 5001/tcp
   ```

5. Собрать и запустить контейнеры:
   ```bash
   docker compose up -d --build
   ```

6. Проверить статус контейнеров и работоспособность API:
   ```bash
   docker compose ps
   curl -sk https://<IP_СЕРВЕРА>:5001/health
   ```
   Ожидаемый ответ: `{"status":"ok"}`. При первом запуске API автоматически применит миграции EF Core и заполнит справочники и шаблон документа.

## Запуск клиентской части (Windows 11)

Требуется установленный .NET 10 SDK (или .NET 10 Windows Desktop Runtime для собранного `.exe`).

1. В папке `EmployeeAccounting` создать файл `appsettings.json` на основе `appsettings.example.json`:
   ```json
   {
     "Api": {
       "BaseUrl": "https://<IP_СЕРВЕРА>:5001",
       "Token": "aboba",
       "CertificatePath": "",
       "CertificateThumbprint": "C8:FC:B3:40:4D:51:E2:D1:86:7E:76:9A:6F:D2:59:77:48:6E:24:91:FB:46:09:4E:4C:D8:D4:A3:15:39:7A:D8",
       "AllowSelfSignedCertificate": false
     }
   }
   ```
   Для проверки самоподписанного сертификата можно указать его SHA-256 отпечаток в `CertificateThumbprint`, либо путь к файлу `server.crt` в `CertificatePath` (для локальной отладки можно выставить `AllowSelfSignedCertificate: true`).

2. Запустить клиент из PowerShell:
   ```powershell
   cd EmployeeAccounting
   dotnet run
   ```

3. Либо собрать отдельный исполняемый файл:
   ```powershell
   dotnet publish EmployeeAccounting/EmployeeAccounting.csproj -c Release -o ./publish
   ```
   После сборки запускать `EmployeeAccounting.exe` из папки `publish`.

## Основные эндпоинты REST API

Все запросы к `/api/*` требуют передачи токена в заголовке `Authorization: Bearer <API_TOKEN>` или `X-Api-Key: <API_TOKEN>`. Эндпоинт `/health` и Swagger (`/swagger`) доступны без токена.

- `GET /health` — проверка состояния сервиса.
- `GET /api/dictionaries/departments` — список отделов.
- `GET /api/dictionaries/posts` — список должностей.
- `GET /api/dictionaries/cities` — список городов.
- `GET /api/employees` — список сотрудников с фильтрацией (`fullName`, `birthDateFrom`, `birthDateTo`, `departmentId`, `postId`, `includeDismissed`).
- `GET /api/employees/{id}` — полная карточка сотрудника (включая фото).
- `POST /api/employees` — создание сотрудника.
- `PUT /api/employees/{id}` — обновление сотрудника.
- `PATCH /api/employees/{id}/dismiss` — увольнение сотрудника.
- `DELETE /api/employees/{id}` — удаление сотрудника.
- `GET /api/employees/{id}/document` — выгрузка карточки сотрудника в формате `.docx` (Aspose.Words).

## CI/CD (GitHub Actions)

В репозитории настроен пайплайн в файле `.github/workflows/ci-cd.yml`, состоящий из двух этапов:

- **CI (`ci`)** — запускается автоматически при каждом `push` и `pull_request` в ветки `Develop` и `main`, а также вручную (`workflow_dispatch`). Выполняет `dotnet restore`, сборку всего решения в конфигурации `Release` и тестовую сборку Docker-образа API.
- **CD (`cd`)** — запускается после успешного прохождения `ci` при пуше в ветку `main` или при ручном запуске (`workflow_dispatch`). Публикует Docker-образ серверной части в GitHub Container Registry (`ghcr.io/<owner>/employee-accounting-api`) с тегами `latest` и SHA коммита, а также собирает клиент WinForms под `win-x64` и прикрепляет его как артефакт `EmployeeAccounting-WinForms-win-x64`.

## Полная пошаговая инструкция запуска

Ниже приведён полный порядок действий от скачивания готовой серверной ВМ до запуска и проверки десктопного клиента на Windows 11.

### Шаг 1. Скачивание и запуск виртуальной машины (VMware Workstation на Windows)

1. Скачать образ виртуальной машины `EmployeeAccounting-Server-x64.ova` из GitHub Releases:
   https://github.com/youdancelikethejunysky/Employee-accounting-C-project/releases/download/v1.0/EmployeeAccounting-Server-x64.ova
2. Открыть VMware Workstation и импортировать образ (`File -> Open` -> выбрать `EmployeeAccounting-Server-x64.ova`).
3. Запустить виртуальную машину (`Power on this virtual machine`).
4. Дождаться полной загрузки Ubuntu Server. На экране консоли ВМ (до входа в систему) выведется её IP-адрес (`VM IPv4`), данные входа и SHA-256 отпечаток сертификата. При необходимости можно войти под пользователем `project` с паролем `aboba` и выполнить `hostname -I`.
5. Проверить с Windows-хоста (в PowerShell), что API внутри ВМ отвечает:
   ```powershell
   curl.exe -sk https://<IP_ВМ>:5001/health
   ```
   Ожидаемый ответ: `{"status":"ok"}`. Документация Swagger доступна в браузере по адресу `https://<IP_ВМ>:5001/swagger`.

### Шаг 2. Получение клиента WinForms на Windows 11

На Windows 11 должен быть установлен `.NET 10 SDK` (для запуска из исходников) или `.NET 10 Windows Desktop Runtime` (для готовой сборки). Выберите один из способов:

- **Вариант А (из исходного кода):**
  ```powershell
  git clone -b main https://github.com/youdancelikethejunysky/Employee-accounting-C-project.git
  cd Employee-accounting-C-project
  ```
- **Вариант Б (готовый билд из CI/CD):**
  В репозитории открыть вкладку **Actions** -> последний успешный запуск workflow **CI/CD** на ветке `main` -> скачать и распаковать артефакт `EmployeeAccounting-WinForms-win-x64`.

### Шаг 3. Настройка `appsettings.json`

В папке `EmployeeAccounting/` (при запуске из исходников) или рядом с `EmployeeAccounting.exe` (при запуске готовой сборки) создать файл `appsettings.json`, подставив IP-адрес вашей ВМ из Шага 1:

```json
{
  "Api": {
    "BaseUrl": "https://<IP_ВМ>:5001",
    "Token": "aboba",
    "CertificatePath": "",
    "CertificateThumbprint": "C8:FC:B3:40:4D:51:E2:D1:86:7E:76:9A:6F:D2:59:77:48:6E:24:91:FB:46:09:4E:4C:D8:D4:A3:15:39:7A:D8",
    "AllowSelfSignedCertificate": false
  }
}
```

### Шаг 4. Запуск и проверка приложения

1. Запустить клиент:
   - Из исходников (в PowerShell):
     ```powershell
     cd EmployeeAccounting
     dotnet run
     ```
   - Либо из готовой сборки: запустить `EmployeeAccounting.exe`.
2. Проверить основные сценарии в открывшемся окне:
   - В таблице сразу отображаются предзагруженные активные сотрудники (4 записи), а при включении фильтра «Показать уволенных» добавляется 5-я уволенная запись.
   - Работают фильтры по ФИО, периоду даты рождения, отделу и должности.
   - Работает создание и редактирование карточки (включая загрузку фотографии до 10 МБ) и увольнение/удаление.
   - Кнопка формирования документа выгружает заполненную карточку сотрудника в формате `.docx` (Aspose.Words).

### Шаг 5. Диагностика сервера (при необходимости)

Если сервер не отвечает, можно подключиться к ВМ по SSH или через консоль VMware (логин `project`, пароль `aboba`):

```bash
cd ~/employee-accounting
docker compose ps
docker compose logs --tail=50 api
docker compose up -d
```
