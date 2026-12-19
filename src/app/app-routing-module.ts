import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { Home } from './components/home/home';
import { Shows } from './components/shows/shows';
import { ShowDetailsComponent } from './components/show-details/show-details';
import { EpisodesComponent } from './components/episodes/episodes';

const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: Home },
  { path: 'shows', component: Shows },
  { path: 'shows/:id', component: ShowDetailsComponent },
  { path: 'shows/:id/episodes', component: EpisodesComponent },
  { path: '**', redirectTo: 'home' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
