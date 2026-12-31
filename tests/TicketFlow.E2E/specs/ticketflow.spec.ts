import { test, expect } from '@playwright/test';

// =============================================================================
// INTENTIONALLY COUPLED "COHERENT TEST SCENARIO" (CD Ch.12 pp. 337-338)
// Notice how Test2 depends on state created by Test1!
// Experiment EXP-L08-02: Run Test2 alone or in parallel and observe it BREAK.
// TODO (Milestone 3): Refactor each test to create its own isolated
// Test-Specific Data (unique GUID/timestamp title) and clean up after itself.
// =============================================================================

let sharedCreatedEventId: number | undefined;
const SHARED_EVENT_TITLE = 'Coherent Story Concert 2026';

test.describe('TicketFlow E2E — Starter (Coupled Coherent Story)', () => {
  test('Test1_CreateEvent', async ({ request, page }) => {
    const categoriesRes = await request.get('/api/categories');
    expect(categoriesRes.ok()).toBeTruthy();
    const categories = await categoriesRes.json();
    expect(categories.length).toBeGreaterThanOrEqual(3);

    const createRes = await request.post('/api/events', {
      data: { title: SHARED_EVENT_TITLE, price: 75, categoryId: categories[0].id }
    });
    expect(createRes.status()).toBe(201);
    const created = await createRes.json();
    sharedCreatedEventId = created.id;

    await page.goto('/');
    await expect(page.getByTestId('events-list')).toContainText(SHARED_EVENT_TITLE);
  });

  test('Test2_BookThatExactEvent', async ({ request }) => {
    // FRAGILE: Breaks immediately if Test1 did not run first or in parallel workers!
    expect(sharedCreatedEventId, 'Depends on Test1 having set sharedCreatedEventId!').toBeDefined();

    const orderRes = await request.post('/api/orders', {
      data: { eventItemId: sharedCreatedEventId, customerName: 'Test Buyer', quantity: 2 }
    });
    expect(orderRes.status()).toBe(201);
  });
});
