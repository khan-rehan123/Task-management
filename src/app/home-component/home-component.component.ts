import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterOutlet } from '@angular/router';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import Swal from 'sweetalert2';
import { HttpClientModule } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { TaskService } from '../services/task.service';
@Component({
  selector: 'app-home-component',
  imports: [RouterOutlet, CommonModule, FormsModule, ReactiveFormsModule, HttpClientModule, MatCardModule, MatIconModule, MatTableModule],
  templateUrl: './home-component.component.html',
  styleUrl: './home-component.component.css'
})
export class HomeComponentComponent implements OnInit {
  constructor(private router: Router, private taskService: TaskService) { }
  ngOnInit(): void {
    this.loadAllData();
  }
  displayedColumns: string[] = [
    'taskId',
    'title',
    'description',
    'status',
    'remarks',
    'createdByName',
    'action'
  ];

  dataSource = new MatTableDataSource<any>();

  loadAllData() {
    this.taskService.GetAllTask().subscribe(res => {
      console.log(res);
      this.dataSource.data = res;
    });
  }


  deleteTask(id: number) {

    Swal.fire({
      title: 'Are you sure?',
      text: "You won't be able to revert this!",
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: 'Yes, delete it!'
    }).then((result) => {

      if (result.isConfirmed) {

        this.taskService.deleteTask(id).subscribe(() => {


          this.loadAllData();

          Swal.fire({
            icon: 'success',
            title: 'Deleted!',
            text: 'Task has been deleted.',
            timer: 1500,
            showConfirmButton: false
          });

        });

      }

    });

  }
  AddUpdate() {
    this.router.navigate(['add-update'])
  }
editTask(task: any) {
  this.router.navigate(['/add-update'], {
    state: { data: task }
  });
}
details(id: number) {
  this.router.navigate(['/task-details', id]);
}
}
