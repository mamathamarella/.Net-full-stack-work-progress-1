import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { StudentCard } from '../student-card/student-card';
import { STUDENTS, Student } from '../../models/student';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [CommonModule, RouterLink, StudentCard],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students implements OnInit {

  allStudents: Student[] = STUDENTS;
  filteredStudents: Student[] = STUDENTS;

  selectedDepartment = 'ALL';

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {

    this.route.queryParamMap.subscribe(params => {

      const department = params.get('department');

      if (department) {

        this.selectedDepartment = department.toUpperCase();

        this.filteredStudents = this.allStudents.filter(
          student => student.department === this.selectedDepartment
        );

      } else {

        this.selectedDepartment = 'ALL';
        this.filteredStudents = this.allStudents;

      }

    });

  }
}
