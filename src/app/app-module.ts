import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { provideHttpClient } from '@angular/common/http';

import { App } from './app';
import { AppRoutingModule } from './app-routing-module';

import { Header } from './components/header/header';
import { Footer } from './components/footer/footer';
import { Home } from './components/home/home';
import { Shows } from './components/shows/shows';
import { ShowCardComponent } from './components/show-card/show-card';
import { ShowDetailsComponent } from './components/show-details/show-details';
import { EpisodesComponent } from './components/episodes/episodes';

import { RatingStatusPipe } from './pipes/rating-status-pipe';
import { RuntimeFormatPipe } from './pipes/runtime-format-pipe';
import { GenreFormatPipe } from './pipes/genre-format-pipe';
import { ShortDescriptionPipe } from './pipes/short-description-pipe';
import { ShowStatusPipe } from './pipes/show-status-pipe';

@NgModule({
  declarations: [
    App,
    Header,
    Footer,
    Home,
    Shows,
    ShowCardComponent,
    ShowDetailsComponent,
    EpisodesComponent,
    RatingStatusPipe,
    RuntimeFormatPipe,
    GenreFormatPipe,
    ShortDescriptionPipe,
    ShowStatusPipe
  ],
  imports: [
    BrowserModule,
    FormsModule,
    AppRoutingModule
  ],
  providers: [
    provideHttpClient()
  ],
  bootstrap: [App]
})
export class AppModule {}
