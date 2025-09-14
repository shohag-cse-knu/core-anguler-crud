import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';

interface Employee {
  name: string;
  email: string;
  salary: number;
  dateOfBirth: string;
  department: string;
}

@Component({
  selector: 'employee-list',
  templateUrl: './employee.component.html',
  styleUrl: './employee.component.css'
})

export class EmployeeComponent implements OnInit {
  public employees: Employee[] = [];

  constructor(private http: HttpClient) { }

  ngOnInit() {
    this.getEmployees();
  }

  getEmployees() {
    this.http.get<Employee[]>('/employees').subscribe(
      
      (result) => {
        this.employees = result;
        console.log(this.employees);
      },
      (error) => {
        console.error(error);
      }
    );
  }

  title = 'angularapp4.client';
}
