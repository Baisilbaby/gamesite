import { Routes } from '@angular/router';
import { LoginComponent } from './login/login.component';
import { AdminComponent } from './admin/admin.component';
import { UserComponent } from './user/user.component';
import { AppComponent } from './app.component';

export const routes: Routes = [
    // {path:'',component:AppComponent},
    {path:'login',component:LoginComponent},
    {path:'admin/insert',component:AdminComponent},
    {path:'admin/update/:id',component:AdminComponent},
    {path:'admin/forgot_pwd/:regid',component:AdminComponent},
    {path:'user/insert',component:UserComponent},


];
