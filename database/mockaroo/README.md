# Mockaroo Seed Guidance

The assessment asks for Mockaroo-based seed data. This solution includes runnable SQL in [`database/03-seed.sql`](../03-seed.sql) so the app is easy to evaluate immediately, and this folder also provides:

- schema definitions you can import into Mockaroo
- CSV seed assets in [`exports/`](./exports)

Recommended Mockaroo row counts:

- `users.csv`: 500 rows
- `courses.csv`: 500 rows
- `attempts.csv`: 500 rows

Suggested import order:

1. `users.csv`
2. `courses.csv`
3. `attempts.csv`

Keep foreign keys valid:

- `courses.instructorId` should point only to instructor user IDs
- `attempts.userId` should point to learner IDs
- `attempts.courseId` should point to existing course IDs
