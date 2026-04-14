import { Routes } from '@angular/router';
import { AddUpdateComponent } from './add-update/add-update.component';
import { AppComponent } from './app.component';
import { HomeComponentComponent } from './home-component/home-component.component';
import { ProfileComponentComponent } from './profile-component/profile-component.component';

export const routes: Routes = [
     { path: '', component: HomeComponentComponent },
  { path: 'add-update', component: AddUpdateComponent },
    { path: 'task-details/:id', component: ProfileComponentComponent }
];
