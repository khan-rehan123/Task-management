import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterOutlet } from '@angular/router';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { TaskService } from './services/task.service';
import { HttpClientModule } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';


@Component({
  selector: 'app-root',
  imports: [RouterOutlet,CommonModule,FormsModule,ReactiveFormsModule,HttpClientModule,MatCardModule,MatIconModule,MatTableModule   ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
  providers:[TaskService]
})
export class AppComponent  implements OnInit{
 

  constructor(private router : Router, private taskService:TaskService){}
  ngOnInit(): void {

  }


// dataSource = new MatTableDataSource<any>();

// loadAllData() {
//   this.taskService.GetAllTask().subscribe(res => {
//     console.log(res);
//     this.dataSource.data = res;
//   });
// }
//   editTask(task: any) {
//   console.log("Edit Task:", task);
 
// }

// deleteTask(id: number) {
//   console.log("Delete Task ID:", id);

//   // call API then refresh
//   this.taskService.deleteTask(id).subscribe(() => {
//     this.loadAllData();
//   });
// }
// AddUpdate(){
//   this.router.navigate(['add-update'])
// }
}
