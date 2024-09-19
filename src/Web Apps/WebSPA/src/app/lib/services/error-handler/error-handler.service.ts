import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ErrorHandlerService {
  private alertSubject = new BehaviorSubject<{ message: string; type: 'success' | 'error' | 'warning' } | null>(null);
  alert$ = this.alertSubject.asObservable();

  // eslint-disable-next-line @typescript-eslint/explicit-function-return-type
  showAlert(message: string, type: 'success' | 'error' | 'warning') {
    this.alertSubject.next({ message, type });
    setTimeout(() => this.alertSubject.next(null), 5000); // Hide alert after 5 seconds
  }
}
