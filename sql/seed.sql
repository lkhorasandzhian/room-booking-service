TRUNCATE bookings, slots, schedules, rooms, users RESTART IDENTITY CASCADE;

-- Users.
INSERT INTO users ("Id", "Email", "Role", "CreatedAt")
VALUES
('11111111-1111-1111-1111-111111111111', 'admin@test.com', 'admin', NOW()),
('22222222-2222-2222-2222-222222222222', 'user@test.com', 'user', NOW());

-- Rooms.
INSERT INTO rooms ("Id", "Name", "Description", "Capacity", "CreatedAt")
VALUES
('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'Conference Room A', 'Main room', 10, NOW()),
('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 'Conference Room B', 'Second room', 5, NOW());

-- Schedule.
INSERT INTO schedules ("Id", "RoomId", "DaysOfWeek", "StartTime", "EndTime")
VALUES
('cccccccc-cccc-cccc-cccc-cccccccccccc',
 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
 '[1,2,3,4,5]',
 '09:00:00',
 '18:00:00');

-- Slots.
INSERT INTO slots ("Id", "RoomId", "Start", "End")
VALUES
('aaaaaaaa-0000-0000-0000-000000000001', 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '2027-01-11T09:00:00Z', '2027-01-11T09:30:00Z'),
('aaaaaaaa-0000-0000-0000-000000000002', 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '2027-01-11T09:30:00Z', '2027-01-11T10:00:00Z'),
('aaaaaaaa-0000-0000-0000-000000000003', 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '2027-01-11T10:00:00Z', '2027-01-11T10:30:00Z');

-- Bookings.
INSERT INTO bookings ("Id", "SlotId", "UserId", "Status", "ConferenceLink", "CreatedAt")
VALUES
('dddddddd-0000-0000-0000-000000000001', 'aaaaaaaa-0000-0000-0000-000000000001', '22222222-2222-2222-2222-222222222222', 'active', NULL, NOW()),
('dddddddd-0000-0000-0000-000000000002', 'aaaaaaaa-0000-0000-0000-000000000002', '22222222-2222-2222-2222-222222222222', 'cancelled', NULL, NOW());
