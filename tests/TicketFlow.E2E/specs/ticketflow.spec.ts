import { test, expect } from '@playwright/test';
import { randomUUID } from 'node:crypto';

// =============================================================================
// ISOLATED, ORDER-INDEPENDENT E2E TESTS (CD Ch.12 pp. 337-341)
// Each test creates its own unique Test-Specific Data and cleans it up in
// `finally`, enabling `fullyParallel: true` and `test:reversed` to pass 100%.
// =============================================================================

test.describe('TicketFlow E2E — Isolated Test-Specific Data (Milestone 3)', () => {
  test('Test1_CreateEvent', async ({ request, page }) => {
    const uniqueTitle = `E2E-Create-${Date.now()}-${randomUUID().slice(0, 8)}`;
    let createdEventId: number | undefined;

    try {
      const categoriesRes = await request.get('/api/categories');
      expect(categoriesRes.ok()).toBeTruthy();
      const categories = await categoriesRes.json();
      expect(categories.length).toBeGreaterThanOrEqual(3);

      const createRes = await request.post('/api/events', {
        data: { title: uniqueTitle, price: 75, categoryId: categories[0].id }
      });
      expect(createRes.status()).toBe(201);
      const created = await createRes.json();
      createdEventId = created.id;

      await page.goto('/');
      await expect(page.getByTestId('events-list')).toContainText(uniqueTitle);
    } finally {
      if (createdEventId !== undefined) {
        await request.delete(`/api/events/${createdEventId}`);
      }
    }
  });

  test('Test2_BookThatExactEvent', async ({ request }) => {
    const uniqueTitle = `E2E-Book-${Date.now()}-${randomUUID().slice(0, 8)}`;
    let createdEventId: number | undefined;

    try {
      const categoriesRes = await request.get('/api/categories');
      expect(categoriesRes.ok()).toBeTruthy();
      const categories = await categoriesRes.json();
      expect(categories.length).toBeGreaterThanOrEqual(1);

      // Arrange own isolated event — zero coupling to Test1!
      const createRes = await request.post('/api/events', {
        data: { title: uniqueTitle, price: 120, categoryId: categories[0].id }
      });
      expect(createRes.status()).toBe(201);
      const created = await createRes.json();
      createdEventId = created.id;

      // Act & Assert: create an order for this test's own event
      const orderRes = await request.post('/api/orders', {
        data: { eventItemId: createdEventId, customerName: 'Isolated Test Buyer', quantity: 2 }
      });
      expect(orderRes.status()).toBe(201);
    } finally {
      if (createdEventId !== undefined) {
        await request.delete(`/api/events/${createdEventId}`);
      }
    }
  });
});
