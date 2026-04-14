import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TaskService } from '../services/task.service';
import { CommonModule } from '@angular/common';
import { MatCard } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';

import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';

@Component({
  selector: 'app-profile-component',
imports: [CommonModule,MatDividerModule,MatCard, MatIcon, FormsModule, MatDatepickerModule, ReactiveFormsModule, MatTableModule, MatFormFieldModule, MatButtonModule, MatInputModule, MatCardModule, MatIconModule],
  templateUrl: './profile-component.component.html',
  styleUrl: './profile-component.component.css'
})
export class ProfileComponentComponent implements OnInit {
task: any;
  loading = true;

  constructor(
    private route: ActivatedRoute,
    private taskService: TaskService,
    private router:Router
  ) {}

  ngOnInit(): void {

    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (id) {
      this.loadTask(id);
    }
  }

  loadTask(id: number) {
    this.loading = true;

    this.taskService.getTaskById(id).subscribe({
      next: (res) => {
        this.task = res;
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.loading = false;
      }
    });
  }
Back(){
   this.router.navigate(['/']);
}
}

