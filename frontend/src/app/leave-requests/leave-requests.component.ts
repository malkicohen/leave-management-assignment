
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormsModule, NgForm } from '@angular/forms';

interface LeaveRequest {
  id: number;
  employeeId: number;
  employee?: { name: string };
  type: number;
  startDate: string;
  endDate: string;
  days: number;
  status: number;
}

interface CreateLeaveRequestDto {
  employeeId: number;
  type: number;
  startDate: string;
  endDate: string;
}

@Component({
  selector: 'app-leave-requests',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './leave-requests.component.html',
  styleUrls: ['./leave-requests.component.css']
})
export class LeaveRequestsComponent implements OnInit {

  requests: LeaveRequest[] = [];
  loading = false;
  submitting = false;

  formError = '';
  formSuccess = '';

  newRequest = {
    employeeId: null as number | null,
    type: null as number | null,
    startDate: '',
    endDate: ''
  };

  private apiUrl = 'http://localhost:5080/api/leave-requests';

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;

    this.http.get<LeaveRequest[]>(this.apiUrl).subscribe({
      next: (data) => {
        this.requests = data;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  get calculatedDays(): number | null {
    const { startDate, endDate } = this.newRequest;

    if (!startDate || !endDate || startDate > endDate) {
      return null;
    }

    const start = new Date(startDate + 'T00:00:00Z');
    const end = new Date(endDate + 'T00:00:00Z');

    const difference = end.getTime() - start.getTime();

    return Math.floor(difference / (1000 * 60 * 60 * 24)) + 1;
  }

  submitRequest(form: NgForm): void {
    this.formError = '';
    this.formSuccess = '';

    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    if (this.newRequest.startDate > this.newRequest.endDate) {
      this.formError = 'Start date cannot be later than end date.';
      return;
    }

    const days = this.calculatedDays;

    if (days === null || days <= 0) {
      this.formError = 'The number of leave days must be greater than zero.';
      return;
    }

    if (
      this.newRequest.employeeId === null ||
      this.newRequest.type === null
    ) {
      this.formError = 'Please fill in all required fields.';
      return;
    }

    const dto: CreateLeaveRequestDto = {
      employeeId: this.newRequest.employeeId,
      type: this.newRequest.type,
      startDate: this.newRequest.startDate,
      endDate: this.newRequest.endDate
    };

    this.submitting = true;

    this.http.post<LeaveRequest>(this.apiUrl, dto).subscribe({
      next: () => {
        this.formSuccess = 'Leave request submitted successfully.';

        this.newRequest = {
          employeeId: null,
          type: null,
          startDate: '',
          endDate: ''
        };

        form.resetForm(this.newRequest);
        this.load();
        this.submitting = false;
      },
      error: (error) => {
        this.formError =
          error.error?.message ||
          error.error ||
          'Failed to submit leave request. Please try again.';

        this.submitting = false;
      }
    });
  }

  approve(id: number): void {
    this.http.post<LeaveRequest>(
      `${this.apiUrl}/${id}/approve`,
      {}
    ).subscribe({
      next: () => this.load(),
      error: () => {
        this.formError = 'Failed to approve leave request.';
      }
    });
  }

  typeLabel(type: number): string {
    if (type === 0) return 'Vacation';
    if (type === 1) return 'Sick';
    return 'Unpaid';
  }

  statusLabel(status: number): string {
    if (status === 0) return 'Pending';
    if (status === 1) return 'Approved';
    return 'Rejected';
  }
}
