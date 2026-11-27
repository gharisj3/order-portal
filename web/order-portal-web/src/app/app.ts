import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HealthService } from './health.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  private readonly healthService = inject(HealthService);

  protected readonly healthStatus = signal<'checking' | 'connected' | 'not-reachable'>('checking');

  ngOnInit(): void {
    this.healthService.checkHealth().subscribe((isHealthy) => {
      this.healthStatus.set(isHealthy ? 'connected' : 'not-reachable');
    });
  }
}
