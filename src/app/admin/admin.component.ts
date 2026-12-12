import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { ConserviceService, login, user_admin } from '../conservice.service';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { OnInit } from '@angular/core';

@Component({
  selector: 'app-admin',
  standalone:true,
  imports: [FormsModule,CommonModule],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.css'
})
export class AdminComponent {

  admin:user_admin={
    admin_id:0,
    admin_name:"",
    admin_email:"",
    admin_photo:""
    
  };
  login:login={
    regid:0,
    username:"",
    password:"",
    usertype:"",
  };
  

  message: string = '';
  isupdate:Boolean=false;
  isforgot_pwd:boolean=false;
 
 
  constructor(private con:ConserviceService, private router:Router,private route:ActivatedRoute) {
    // const id = this.router.getCurrentNavigation()?.extras.state?.['admin_id'];
  
    // if (id) {
    //   this.admin.admin_id = id;
    //   this.isupdate = true;
    // }
  }
  admin_id: number = 0;
  regid:number=0;
  ngOnInit() {

    this.route.paramMap.subscribe(params => {
  
      this.admin_id = Number(params.get('id'));
      this.regid = Number(params.get('regid'));
  
      // ADMIN UPDATE
      if (this.admin_id > 0) {
  
        this.isupdate = true;
        this.isforgot_pwd = false;
  
        this.con.admin_getdata(this.admin_id).subscribe({
          next: (data) => {
  
            this.admin = data.objcls;
            this.login = data.logobjcls;
  
            this.url = "http://localhost:5262" + data.objcls.admin_photo;
  
          },
          error: (err) => {
            console.log(err);
            this.message = "Unable to load admin details";
          }
        });
  
      }
  
      // FORGOT PASSWORD
      else if (this.regid > 0) {

        this.isupdate = false;
        this.isforgot_pwd = true;
        this.con.admin_getdata(this.regid).subscribe({
          next:(data)=>{
            this.login=data.logobjcls;
          },
          error: (err) => {
            console.log(err);
            this.message = "Unable to load admin details";
          }
        })
  
      }
  
      // ADMIN REGISTRATION
      else {
  
        this.isupdate = false;
        this.isforgot_pwd = false;
  
      }
  
    });
  
  }

  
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

  // admininsert() {
  //   this.con.insertadmin({objcls:this.admin,logobjcls:this.login}).subscribe({
  //     next: (res) => {
  //       this.message=res;
  //     },
  //     error: (err) => {
  //       console.log(err)
  //       this.message=err.message;
  //     }
  //   });
  // }
  admininsert() {

    const formdata = new FormData();
  
    formdata.append('objcls.admin_id', this.admin.admin_id.toString());
    formdata.append('objcls.admin_name', this.admin.admin_name);
    formdata.append('objcls.admin_email', this.admin.admin_email);
    formdata.append('objcls.admin_photo', this.admin.admin_photo);
  
    formdata.append('logobjcls.regid', this.login.regid.toString());
    formdata.append('logobjcls.username', this.login.username);
    formdata.append('logobjcls.password', this.login.password);
    formdata.append('logobjcls.usertype', 'admin');
  
    if (this.fileupload) {
      formdata.append('profileimg', this.fileupload);
    }
  
    this.con.insertadmin(formdata).subscribe({
      next: (res) => {
        this.message = res;
      },
      error: (err) => {
        console.log(err);
        this.message = err.message;
      }
    });
  }
  
  admin_update(){
  
    const formdata = new FormData();
  
    formdata.append('objcls.admin_id', this.admin.admin_id.toString());
    formdata.append('objcls.admin_name', this.admin.admin_name);
    formdata.append('objcls.admin_email', this.admin.admin_email);
    formdata.append('objcls.admin_photo', this.admin.admin_photo);
  
    formdata.append('logobjcls.regid', this.login.regid.toString());
    formdata.append('logobjcls.username', this.login.username);
    formdata.append('logobjcls.password', this.login.password);
    formdata.append('logobjcls.usertype', 'admin');
  
    if(this.fileupload){
      formdata.append('profileimg', this.fileupload);
    }
  
    this.con.updateadmin(this.admin.admin_id, formdata).subscribe({
      next:(res)=>{
        this.message=res;
      },
      error:(err)=>{
        console.log(err);
        this.message=err.message;
      }
    });
  }

  

  //CONFIRM PASSWORD
  
  password:string="";
  confirm_pwd:string="";
  pwd_message:string="";
  same_pwd_message:string="";

  pwd_sameas_oldpwd(){
    this.login.password
    this.login.regid
    this.con.con_pwd_sameas_oldpwd(this.login.password,this.login.regid).subscribe({
      next:(res)=>{
        this.same_pwd_message=res;
        console.log(res)
      },
      error:(err)=>{
        console.log(err);
        this.same_pwd_message=err.same_pwd_message;
      }
    })
  }

  password_match() {
    console.log("Confirm password event fired");
  
    console.log("Password:", this.password);
    console.log("Confirm Password:", this.confirm_pwd);
  
    if (this.login.password !== this.confirm_pwd) {
      this.pwd_message = "Passwords do not match";
    }
    else {
      this.pwd_message = "Passwords match";
    }
  }

  change_pwd(){

    const upd_data=new FormData()
    upd_data.append('logobjcls.regid',this.login.regid.toString())
    upd_data.append('logobjcls.username',this.login.username)
    upd_data.append('logobjcls.password',this.login.password)
    this.con.forgotpwd_updateadmin(upd_data).subscribe({
      next:(res)=>{
        this.message=res;
      },
      error:(err)=>{
        console.log(err);
        this.message=err.message;
      }
    })
    

  }
}
