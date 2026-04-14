import { Component, OnInit } from '@angular/core';
import { TaskService } from '../services/task.service';
import { Router } from '@angular/router';
import { MatCard } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';


import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { provideNativeDateAdapter } from '@angular/material/core';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-add-update',
  standalone: true,
  imports: [MatCard, MatIcon, FormsModule, MatDatepickerModule, ReactiveFormsModule, MatTableModule, MatFormFieldModule, MatButtonModule, MatInputModule, MatCardModule, MatIconModule],
  providers: [
    provideNativeDateAdapter()
  ],
  templateUrl: './add-update.component.html',
  styleUrl: './add-update.component.css',

})
export class AddUpdateComponent implements OnInit {

  model: any = {
    // taskId: 0,
    title: '',
    description: '',
    dueDate: '',
    remarks: '',
    createdByName: '',
  };

  isEdit = false;

  constructor(
    private router: Router,
    private taskService: TaskService
  ) { }

  ngOnInit(): void {

      const data = history.state.data;

  if (data?.taskId) {
    this.model = { ...data };
    this.isEdit = true;
  }
  }



  saveTask() {

  if (this.isEdit) {

    const id = this.model.taskId;

    this.taskService.updateTask(id, this.model)
      .subscribe((res) => {
        console.log("update", res);
        Swal.fire('Updated!', 'Task updated successfully', 'success');
        this.router.navigate(['/']);
      });

  } else {

    this.taskService.addTask(this.model)
      .subscribe((res) => {
        console.log('add', res);
        Swal.fire('Created!', 'Task added successfully', 'success');
        this.router.navigate(['/']);
      });

  }
}
  goBack() {
    this.router.navigateByUrl('/');
  }
}