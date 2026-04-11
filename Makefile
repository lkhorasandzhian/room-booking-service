# Настройка команд.
.PHONY: up down restart logs ps seed migrate build

# ----------------------------------------------------------------------------------------------------

# ---------------------------------
# ----- РАБОТА С КОНТЕЙНЕРАМИ -----
# ---------------------------------

# Запуск.
up:
	docker-compose up --build -d

# Остановка.
down:
	docker-compose down

# Полное удаление, включая volumes.
remove:
	docker-compose down -v

# Перезапуск.
restart: down up

# ----------------------------------------------------------------------------------------------------

# ---------------------------
# ----- ЗАГРУЗКА ДАННЫХ -----
# ---------------------------

# Заполнение тестовыми данными.
seed:
	docker exec -i room-booking-postgres psql -U postgres -d room_booking_db < sql/seed.sql

# Полная очистка БД.
clean:
	docker exec -i room-booking-postgres psql -U postgres -d room_booking_db < sql/clean.sql

# ----------------------------------------------------------------------------------------------------

# ----------------------------
# -------- ИНФОРМАЦИЯ --------
# ----------------------------

# Логи.
logs:
	docker-compose logs -f

# Список контейнеров.
ps:
	docker-compose ps

# Сборка без запуска.
build:
	docker-compose build
