import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'overview' },
  {
    path: 'overview',
    loadComponent: () =>
      import('./pages/rate-limit-console/pages/overview-page/overview-page').then(
        (module) => module.OverviewPage,
      ),
  },
  {
    path: 'policies',
    loadComponent: () =>
      import('./pages/rate-limit-console/pages/policies-page/policies-page').then(
        (module) => module.PoliciesPage,
      ),
  },
  {
    path: 'simulator',
    loadComponent: () =>
      import('./pages/rate-limit-console/pages/simulator-page/simulator-page').then(
        (module) => module.SimulatorPage,
      ),
  },
  {
    path: 'metrics',
    loadComponent: () =>
      import('./pages/rate-limit-console/pages/metrics-page/metrics-page').then(
        (module) => module.MetricsPage,
      ),
  },
];
