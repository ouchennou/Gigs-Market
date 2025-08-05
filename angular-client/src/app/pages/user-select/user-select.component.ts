import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { UserService } from '../../services/user.service';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-user-select',
  templateUrl: './user-select.component.html',
  styleUrls: ['./user-select.component.css']
})
export class UserSelectComponent implements OnInit {
  users: User[] = [];
  selectedUserId: string = '';
  newUserName: string = '';
  loading: boolean = false;
  error: string = '';

  constructor(
    private userService: UserService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading = true;
    this.userService.getAllUsers().subscribe({
      next: (users) => {
        this.users = users;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading users:', error);
        this.error = 'Failed to load users. Please try again.';
        this.loading = false;
      }
    });
  }

  selectUser(): void {
    if (!this.selectedUserId) {
      this.error = 'Please select a user';
      return;
    }

    const user = this.users.find(u => u.id === this.selectedUserId);
    if (user) {
      this.userService.setCurrentUser(user);
      this.router.navigate(['/gigs']);
    }
  }

  createUser(): void {
    if (!this.newUserName.trim()) {
      this.error = 'Please enter a name';
      return;
    }

    this.loading = true;
    this.userService.createUser(this.newUserName).subscribe({
      next: (response) => {
        const newUser: User = {
          id: response.id,
          name: this.newUserName,
          helpPoints: 0
        };
        
        this.userService.setCurrentUser(newUser);
        this.loading = false;
        this.router.navigate(['/gigs']);
      },
      error: (error) => {
        console.error('Error creating user:', error);
        this.error = 'Failed to create user. Please try again.';
        this.loading = false;
      }
    });
  }
}