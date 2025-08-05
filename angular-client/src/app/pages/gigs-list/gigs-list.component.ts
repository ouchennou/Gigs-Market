
import { Component, OnInit } from '@angular/core';
import { GigService } from '../../services/gig.service';
import { UserService } from '../../services/user.service';
import { GigItem } from '../../models/gig.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-gigs-list',
  templateUrl: './gigs-list.component.html',
  styleUrls: ['./gigs-list.component.css']
})
export class GigsListComponent implements OnInit {
  gigs: GigItem[] = [];
  loading: boolean = false;
  error: string = '';
  searchTerm: string = '';
  statusFilter: string = 'Open';

  constructor(
    private gigService: GigService,
    private userService: UserService,
    private router: Router
  ) { }

  ngOnInit(): void {
    // Check if user is logged in
    if (!this.userService.getCurrentUser()) {
      this.router.navigate(['/']);
      return;
    }
    
    this.loadGigs();
  }

  loadGigs(): void {
    this.loading = true;
    this.gigService.getAll().subscribe({
      next: (gigs) => {
        this.gigs = gigs;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading gigs:', error);
        this.error = 'Failed to load tasks. Please try again.';
        this.loading = false;
      }
    });
  }

  get filteredGigs(): GigItem[] {
    return this.gigs.filter(gig => {
      // Apply status filter
      if (this.statusFilter && gig.status !== this.statusFilter) {
        return false;
      }
      
      // Apply search filter
      if (this.searchTerm) {
        const term = this.searchTerm.toLowerCase();
        return gig.title.toLowerCase().includes(term) ||
               gig.description.toLowerCase().includes(term) ||
               gig.location.toLowerCase().includes(term);
      }
      
      return true;
    });
  }
  
  completeGig(id: string): void {
    if (confirm('Are you sure you want to mark this task as completed?')) {
      this.gigService.complete(id).subscribe({
        next: () => {
          // Refresh the list
          this.loadGigs();
        },
        error: (error) => {
          console.error('Error completing gig:', error);
          this.error = 'Failed to complete task. Please try again.';
        }
      });
    }
  }
}