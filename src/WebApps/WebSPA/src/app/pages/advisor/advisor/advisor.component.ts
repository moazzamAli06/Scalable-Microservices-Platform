import { Component } from '@angular/core';
import { EntrepreneurComponent } from '../entrepreneur/entrepreneur.component';
import { NewAssignedUserComponent } from "../new-assigned-user/new-assigned-user.component";

@Component({
  selector: 'app-advisor',
  standalone: true,
  imports: [EntrepreneurComponent, NewAssignedUserComponent],
  templateUrl: './advisor.component.html',
  styleUrl: './advisor.component.css'
})
export class AdvisorComponent {

}
