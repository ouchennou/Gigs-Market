import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { UserSelectComponent } from './pages/user-select/user-select.component';
import { GigsListComponent } from './pages/gigs-list/gigs-list.component';
import { GigDetailsComponent } from './pages/gig-details/gig-details.component';
import { CreateGigComponent } from './pages/create-gig/create-gig.component';

@NgModule({
  declarations: [
    AppComponent,
    UserSelectComponent,
    GigsListComponent,
    GigDetailsComponent,
    CreateGigComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }