import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { UserService,user_user } from '../services/user.service';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { OnInit } from '@angular/core';

@Component({
  selector: 'app-user',
  standalone:true,
  imports: [FormsModule,CommonModule],
  templateUrl: './user.component.html',
  styleUrl: './user.component.css'
})


export class UserComponent {

    user: user_user={
    user_id:0,
    user_name:"",
    user_email:"",
    user_photo:"",
    regid:0,
    username:"",
    password:"",
    usertype:"",
  };
  
  message: string = '';
  isupdate:Boolean=false;
  isforgot_pwd:boolean=false;

  constructor(private conuser:UserService,private router:Router,private route:ActivatedRoute){}

  //FILE UPLOAD
  url="";
  fileupload:any;
  uploadedfile(event:any){
    this.fileupload=event.target.files[0];
    if(event.target.files){
          var reader=new FileReader()
          reader.readAsDataURL(event.target.files[0])
          reader.onload=(event:any)=>{
            this.url=event.target.result
          }
        }
  }
  //USER INSERT fn()
  user_insertfn(){

    //validation of email
    if (this.email_exists || this.username_exists) {
      alert("Email or username already exists");
      return;
    }

    const user_data=new FormData()
    user_data.append('user_id',this.user.user_id.toString())
    user_data.append('user_name',this.user.user_name)
    user_data.append('user_email',this.user.user_email)
    user_data.append('user_photo',this.user.user_photo)
    user_data.append('regid',this.user.regid.toString())
    user_data.append('username',this.user.username)
    user_data.append('password',this.user.password)
    user_data.append('usertype','user')
    if (this.fileupload) {
      user_data.append('profileimg', this.fileupload);
    }
    this.conuser.insertuser_con(user_data).subscribe({
      next:(res)=>{
        this.message=res;
      },
      error:(err)=>{
        // console.log(err);
        // this.message=err.message;
        console.log(err);
        console.log(err.error);
        this.message = JSON.stringify(err.error);
      }
    })
  }
email_exists: boolean = false;
username_exists: boolean = false;

  email_msg:string="";
  email_exsistfn(){
    this.conuser.useremail_exist_con(this.user.user_email).subscribe({
      next:(res)=>{
        this.email_msg=res;
        this.email_exists = res !== 'email OK';
        console.log(res)
      },
      error:(err)=>{
        // console.log(err);
        // this.message=err.message;
        console.log(err);
        console.log(err.error);
        this.email_msg = JSON.stringify(err.error);
      }
    })
  }
  username_msg:string="";
  username_exsistfn(){
    this.conuser.user_username_exist_con(this.user.username).subscribe({
      next:(res)=>{
        this.username_msg=res;
        this.username_exists = res !== 'username OK';
        console.log(res)
      },
      error:(err)=>{
        // console.log(err);
        // this.message=err.message;
        console.log(err);
        console.log(err.error);
        this.username_msg = JSON.stringify(err.error);
      }
    })
  }
}
