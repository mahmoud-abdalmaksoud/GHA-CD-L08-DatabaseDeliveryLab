import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { bootstrapApplication } from '@angular/platform-browser';

interface RuntimeConfig { environment: string; banner: string; }
interface Category { id: number; code: string; name: string; }
interface EventItem { id: number; title: string; price: number; category?: Category; }

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  template: `
    <main style="font-family: system-ui, sans-serif; max-width: 780px; margin: 2rem auto; padding: 0 1rem;">
      <header style="display:flex; justify-content:space-between; align-items:center; border-bottom:1px solid #ddd; padding-bottom:0.75rem;">
        <h1 data-testid="app-title">TicketFlow</h1>
        <span data-testid="env-badge" style="padding:4px 10px; border-radius:6px; background:#eef; font-weight:600;">
          {{ config.environment }}
        </span>
      </header>
      <p>{{ config.banner }}</p>

      <h2>Categories (Application Reference Data)</h2>
      <ul data-testid="categories-list">
        <li *ngFor="let c of categories">{{ c.code }} — {{ c.name }}</li>
      </ul>

      <h2>Events</h2>
      <ul data-testid="events-list">
        <li *ngFor="let e of events">{{ e.title }} (\${{ e.price }})</li>
      </ul>
    </main>
  `
})
export class AppComponent implements OnInit {
  private http = inject(HttpClient);
  config: RuntimeConfig = { environment: 'UNKNOWN', banner: '' };
  categories: Category[] = [];
  events: EventItem[] = [];

  ngOnInit(): void {
    // Build-Once SPA pattern: loads runtime config & uses same-origin /api proxy
    this.http.get<RuntimeConfig>('/assets/config.json').subscribe(c => this.config = c);
    this.http.get<Category[]>('/api/categories').subscribe(c => this.categories = c);
    this.http.get<EventItem[]>('/api/events').subscribe(e => this.events = e);
  }
}

bootstrapApplication(AppComponent, { providers: [provideHttpClient()] });
