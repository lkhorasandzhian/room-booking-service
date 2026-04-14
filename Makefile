# ----------------------------------------------------------------------------------------------------
# Настройка команд.
.PHONY: up build down remove restart

# ---------------------------------
# ----- РАБОТА С КОНТЕЙНЕРАМИ -----
# ---------------------------------

# Запуск.
up:
	docker-compose up --build -d

# Сборка без запуска.
build:
	docker-compose build

# Остановка.
down:
	docker-compose down

# Полное удаление, включая volumes.
remove:
	docker-compose down -v

# Перезапуск.
restart: down up

# ----------------------------------------------------------------------------------------------------
# Настройка команд.
.PHONY: seed workload-seed clean

# ---------------------------
# ----- ЗАГРУЗКА ДАННЫХ -----
# ---------------------------

# Заполнение тестовыми данными.
seed:
	docker exec -i room-booking-postgres psql -U postgres -d room_booking_db < sql/seed.sql

# Заполнение данными под нагрузочный профиль.
workload-seed:
	docker exec -i room-booking-postgres psql -U postgres -d room_booking_db < sql/workload_seed.sql

# Полная очистка БД.
clean:
	docker exec -i room-booking-postgres psql -U postgres -d room_booking_db < sql/clean.sql

# ----------------------------------------------------------------------------------------------------
# Настройка команд.
.PHONY: test unit-test integration-test workload-test

# ------------------------------
# -------- ТЕСТИРОВАНИЕ --------
# ------------------------------

# Тесты (unit + integration).
test:
	dotnet test --verbosity normal

# Только юнит-тесты.
unit-test:
	dotnet test tests/RoomBookingService.UnitTests/RoomBookingService.UnitTests.csproj \
		--filter "Category=Unit"

# Только интеграционные тесты.
integration-test:
	dotnet test tests/RoomBookingService.IntegrationTests/RoomBookingService.IntegrationTests.csproj \
		--filter "Category=Integration"

# Нагрузочные тесты.
workload-test:
	dotnet run -c Release --project tests/RoomBookingService.LoadTests/RoomBookingService.LoadTests.csproj

# ----------------------------------------------------------------------------------------------------
# Настройка команд.
.PHONY: logs ps

# ----------------------------
# -------- ИНФОРМАЦИЯ --------
# ----------------------------

# Логи.
logs:
	docker-compose logs -f

# Список контейнеров.
ps:
	docker-compose ps
