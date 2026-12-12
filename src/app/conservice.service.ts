import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface user_admin{
  admin_id:number,
  admin_name:string,
  admin_email:string,
  admin_photo:string,
}
export interface login{
  regid:number,
  username:string,
  password:string,
  usertype:string,
}
export interface adminregistration {
  objcls: user_admin;
  logobjcls: login;
}


const url = "http://localhost:5262/Admin/posttab";
@Injectable({
  providedIn: 'root'
})
export class ConserviceService {
  constructor(private http:HttpClient)
   {}
   insertprofile_pic(files:any){
    var formadmin=new FormData();
    
   }
   insertadmin(data:FormData):Observable<any>{
      return this.http.post(url,data,{ responseType:'text' })
   }
   //UPDATE DATA LOAD
   admin_getdata(admin_id:number):Observable<adminregistration>{
    return this.http.get<adminregistration>("http://localhost:5262/Admin/admin_data/"+admin_id,);
   }
   
   updateadmin(id:number,data:FormData):Observable<any>{
      return this.http.put(
      "http://localhost:5262/Admin/upd_admin/"+id,
      data,{responseType:'text'})
   }
   login_ser(data:login):Observable<any>{
    return this.http.post(
    "http://localhost:5262/api/login/login_post",
    data)
   }
   username_send(username:string):Observable<any>{
    return this.http.get(
    "http://localhost:5262/api/login/getid_from_username?username=" + username
    );
   }
   con_pwd_sameas_oldpwd(password:string,regid:number):Observable<any>{
    return this.http.get(
      "http://localhost:5262/Admin/password_sameas_oldpwd?password=" + password + "&regid=" +regid,{responseType:'text'}
    )
   }
   con_login_regid_send(regid:number):Observable<any>{
    return this.http.get(
      "http://localhost:5262/api/Login/api_otp?regid="+regid
    )
   }
   forgotpwd_updateadmin(data:FormData):Observable<any>{
    return this.http.put(
    "http://localhost:5262/Admin/forgotpwd_upd_admin/",
    data,{responseType:'text'})
 }



}
