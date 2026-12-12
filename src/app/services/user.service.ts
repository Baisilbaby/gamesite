import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface user_user{
  user_id:number,
  user_name:string,
  user_email:string,
  user_photo:string,
  regid:number,
  username:string,
  password:string,
  usertype:string,
}
@Injectable({
  providedIn: 'root'
})
export class UserService {

  
  constructor(private http:HttpClient) { }
  insertuser_con(data:FormData):Observable<any>{
    return this.http.post("http://localhost:5262/api/User/user_insert",data,{ responseType:'text' })
 }
  useremail_exist_con(email:string):Observable<any>{
  return this.http.get("http://localhost:5262/api/User/email_exist?email="+email,{ responseType: 'text' })
}
  user_username_exist_con(username:string):Observable<any>{
    return this.http.get("http://localhost:5262/api/User/username_exist?username="+username,{ responseType: 'text' })
}
}
