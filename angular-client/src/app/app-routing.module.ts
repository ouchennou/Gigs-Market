import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { UserSelectComponent } from './pages/user-select/user-select.component';
import { GigsListComponent } from './pages/gigs-list/gigs-list.component';
import { GigDetailsComponent } from './pages/gig-details/gig-details.component';
import { CreateGigComponent } from './pages/create-gig/create-gig.component';

const routes: Routes = [
  { path: '', component: UserSelectComponent },
  { path: 'gigs', component: GigsListComponent },
  { path: 'gigs/:id', component: GigDetailsComponent },
  { path: 'create-gig', component: CreateGigComponent },
  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }