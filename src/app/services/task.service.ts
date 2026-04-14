import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class TaskService {

  private apiUrl ='https://localhost:7227/api/Task';
  constructor(private http:HttpClient) { }

  GetAllTask():Observable<any>{
    
    return this.http.get<any>(`${this.apiUrl}/all`);
  }
  deleteTask(id:number){
     return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
 updateTask(id: number, data: any) {
  return this.http.put<any>(`${this.apiUrl}/${id}`, data);
}
  addTask(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/create`, data);
  }
  getTaskById(id:number){
     return this.http.get<any>(`${this.apiUrl}/${id}`);
  }
}
