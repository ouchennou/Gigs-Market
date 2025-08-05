import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { GigService } from '../../services/gig.service';
import { UserService } from '../../services/user.service';
import { GigItem } from '../../models/gig.model';

@Component({
  selector: 'app-gig-details',
  templateUrl: './gig-details.component.html',
  styleUrls: ['./gig-details.component.css']
})
export class GigDetailsComponent implements OnInit {
  gig: GigItem | null = null;
  loading: boolean = false;
  error: string = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private gigService: GigService,
    private userService: UserService
  ) { }

  ngOnInit(): void {
    // Check if user is logged in
    if (!this.userService.getCurrentUser()) {
      this.router.navigate(['/']);
      return;
    }
    
    this.loadGigDetails();
  }

  loadGigDetails(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.error = 'Invalid task ID';
      return;
    }
    
    this.loading = true;
    this.gigService.getById(id).subscribe({
      next: (gig) => {
        this.gig = gig;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading gig details:', error);
        this.error = 'Failed to load task details. Please try again.';
        this.loading = false;
      }
    });
  }
  
  completeGig(): void {
    if (!this.gig) return;
    
    if (confirm('Are you sure you want to mark this task as completed?')) {
      this.gigService.complete(this.gig.id).subscribe({
        next: () => {
          // Refresh the details
          this.loadGigDetails();
        },
        error: (error) => {
          console.error('Error completing gig:', error);
          this.error = 'Failed to complete task. Please try again.';
        }
      });
    }
  }
}