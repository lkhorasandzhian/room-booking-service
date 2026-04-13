TRUNCATE bookings, slots, schedules, rooms, users RESTART IDENTITY CASCADE;

-- Fixed users for dummy login.
INSERT INTO users ("Id", "Email", "Role", "CreatedAt")
VALUES
('11111111-1111-1111-1111-111111111111', 'admin@test.com', 'admin', NOW()),
('22222222-2222-2222-2222-222222222222', 'user@test.com', 'user', NOW());

-- Additional users to reach 10k users total.
INSERT INTO users ("Id", "Email", "Role", "CreatedAt")
SELECT
    ('10000000-0000-0000-0000-' || LPAD(gs::text, 12, '0'))::uuid,
    'load-user-' || LPAD(gs::text, 5, '0') || '@test.com',
    'user',
    NOW() - ((gs % 365) || ' days')::interval
FROM generate_series(1, 9998) AS gs;

-- 50 rooms.
INSERT INTO rooms ("Id", "Name", "Description", "Capacity", "CreatedAt")
SELECT
    ('00000000-0000-0000-0000-' || LPAD(gs::text, 12, '0'))::uuid,
    'Conference Room ' || gs,
    'Workload room #' || gs,
    4 + (gs % 20),
    NOW() - ((gs % 30) || ' days')::interval
FROM generate_series(1, 50) AS gs;

-- One schedule per room.
INSERT INTO schedules ("Id", "RoomId", "DaysOfWeek", "StartTime", "EndTime")
SELECT
    ('20000000-0000-0000-0000-' || LPAD(gs::text, 12, '0'))::uuid,
    ('00000000-0000-0000-0000-' || LPAD(gs::text, 12, '0'))::uuid,
    '1,2,3,4,5',
    '00:00:00',
    '23:59:00'
FROM generate_series(1, 50) AS gs;

-- Target room for load testing:
-- roomId = 00000000-0000-0000-0000-000000000001
-- date   = 2027-01-11
-- 1000 slots on one day to match workload profile.
INSERT INTO slots ("Id", "RoomId", "Start", "End")
SELECT
    ('30000000-0000-0000-0000-' || LPAD(gs::text, 12, '0'))::uuid,
    '00000000-0000-0000-0000-000000000001',
    TIMESTAMPTZ '2027-01-11 00:00:00+00' + ((gs - 1) || ' minutes')::interval,
    TIMESTAMPTZ '2027-01-11 00:00:00+00' + ((gs + 29) || ' minutes')::interval
FROM generate_series(1, 1000) AS gs;

-- Additional background slots for the other rooms.
INSERT INTO slots ("Id", "RoomId", "Start", "End")
SELECT
    ('31000000-0000-0000-0000-' || LPAD((((room_no - 2) * 20) + slot_no)::text, 12, '0'))::uuid,
    ('00000000-0000-0000-0000-' || LPAD(room_no::text, 12, '0'))::uuid,
    TIMESTAMPTZ '2027-01-12 09:00:00+00' + ((slot_no - 1) * 30 || ' minutes')::interval,
    TIMESTAMPTZ '2027-01-12 09:30:00+00' + ((slot_no - 1) * 30 || ' minutes')::interval
FROM generate_series(2, 50) AS room_no
CROSS JOIN generate_series(1, 20) AS slot_no;

-- 100 active bookings on the first 100 target-room slots.
INSERT INTO bookings ("Id", "SlotId", "UserId", "Status", "ConferenceLink", "CreatedAt")
SELECT
    ('40000000-0000-0000-0000-' || LPAD(gs::text, 12, '0'))::uuid,
    ('30000000-0000-0000-0000-' || LPAD(gs::text, 12, '0'))::uuid,
    ('10000000-0000-0000-0000-' || LPAD(gs::text, 12, '0'))::uuid,
    'active',
    NULL,
    NOW() - ((gs % 30) || ' days')::interval
FROM generate_series(1, 100) AS gs;

-- 99,900 cancelled bookings to reach 100k bookings total.
INSERT INTO bookings ("Id", "SlotId", "UserId", "Status", "ConferenceLink", "CreatedAt")
SELECT
    ('50000000-0000-0000-0000-' || LPAD(gs::text, 12, '0'))::uuid,
    ('30000000-0000-0000-0000-' || LPAD((((gs - 1) % 1000) + 1)::text, 12, '0'))::uuid,
    ('10000000-0000-0000-0000-' || LPAD((((gs - 1) % 9998) + 1)::text, 12, '0'))::uuid,
    'cancelled',
    NULL,
    NOW() - ((gs % 180) || ' days')::interval
FROM generate_series(1, 99900) AS gs;
