import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { GigService } from '../../services/gig.service';
import { UserService } from '../../services/user.service';
import { CreateGigDto } from '../../models/gig.model';

@Component({
  selector: 'app-create-gig',
  templateUrl: './create-gig.component.html',
  styleUrls: ['./create-gig.component.css']
})
export class CreateGigComponent implements OnInit {
  gigForm: FormGroup;
  loading: boolean = false;
  error: string = '';
  
  constructor(
    private fb: FormBuilder,
    private gigService: GigService,
    private userService: UserService,
    private router: Router
  ) {
    this.gigForm = this.fb.group({
      title: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
      description: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(500)]],
      location: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
      helpPointsReward: [5, [Validators.required, Validators.min(1), Validators.max(100)]]
    });
  }

  ngOnInit(): void {
    // Check if user is logged in
    if (!this.userService.getCurrentUser()) {
      this.router.navigate(['/']);
      return;
    }
  }

  onSubmit(): void {
    if (this.gigForm.invalid) {
      return;
    }
    
    const currentUser = this.userService.getCurrentUser();
    if (!currentUser?.id) {  // Add explicit check for id
      this.error = 'Invalid user ID. Please select a user first.';
      return;
    }
    
    this.loading = true;
    
    const createGigDto: CreateGigDto = {
      ...this.gigForm.value,
      ownerId: currentUser.id
    };

    console.log('Submitting gig with data:', createGigDto); // Add this for debugging
    
    this.gigService.create(createGigDto).subscribe({
      next: (response) => {
        this.loading = false;
        this.router.navigate(['/gigs']);
      },
      error: (error) => {
        console.error('Error creating gig:', error);
        this.error = error.error?.message || 'Failed to create task. Please try again.';
        this.loading = false;
      }
    });
  }
}