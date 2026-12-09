
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ConserviceService, login } from '../conservice.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
// import { RouterLink } from '@angular/router';


@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {

  login: login = {
    regid: 0,
    username: "",
    password: "",
    usertype: "",
  };

  message: string = "";
  forgot_pwd_id:number=0;
  constructor(private con: ConserviceService, private router: Router) {}

  fetchid_fromusername()
  {
    this.login.username
    this.con.username_send(this.login.username).subscribe({
      next:(res)=>{
        this.message=res;
        this.forgot_pwd_id=Number(res);
        console.log(res);
      },
      error:(err)=>{
        console.log(err);
        this.message=err.message;
      }
    })
  }

  failed_count: number = 0;
  is_locked: boolean = false;
  remaining_seconds: number = 30;
  // 30 sec countdown

  freezetime_countdown(){
    this.remaining_seconds = 30;

    const interval = setInterval(() => {
  
      this.remaining_seconds--;
  
      if (this.remaining_seconds <= 0) {
  
        clearInterval(interval);
  
        this.is_locked = false;
        this.failed_count = 0;
        this.message = "";
  
      }
  
    }, 1000);
  }

  // LOGIN
  loginfn() {
    this.con.login_ser(this.login).subscribe({
      next: (res) => {

        console.log(res);

        if (res.message == "Admin login successful") {
          this.router.navigate(['/admin/update', res.admin_id]);
          
        }
        else if (res.message == "User login successful") {
          this.router.navigate(['/userhome']);
        }
        else {
          this.message = "unknown user";
        }
      },
     
      error: (err) => {
        console.log(err);

        this.failed_count = err.error.count;
      
        this.message = err.error.message;
      
        if (this.failed_count == 4) {
          this.is_locked = true;
          this.freezetime_countdown();
        }
      }
    });
  }

  // API **

  otp:number=0;

  is_api:boolean=false;
  redirect_toAPI(){
    this.con.con_login_regid_send(this.forgot_pwd_id).subscribe({
      next:(res)=>{
        this.message=res;
        this.otp=Number(res);
        console.log(res);
        this.is_api=true;
      },
      error:(err)=>{
        console.log(err);
        this.message=err.error;
      }
    })
    
  }
  redirect_backfroAPI(){
    this.is_api=false;
  }
  otp_verify(){

    if(this.login.password==String(this.otp)){
      this.router.navigate(['admin/forgot_pwd', this.forgot_pwd_id])
    }
    else{
      this.message="otp incorrect";
    }
  }

}
