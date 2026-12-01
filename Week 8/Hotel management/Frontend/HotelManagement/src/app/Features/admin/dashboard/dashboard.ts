import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { HotelsDto } from '../list-hotels/list-hotels';
import { Hotel } from '../../../services/shared/hotel';

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {

  private hotelService = inject(Hotel);

  // Store hotel data
  hotels = signal<HotelsDto[]>([]);

  // Loading and error states
  isLoading = signal<boolean>(false);
  errorMessage = signal<string | null>(null);

  // Dashboard statistics
  totalHotels = computed(() => this.hotels().length);

  totalRooms = computed(() =>
    this.hotels().reduce((total, hotel) => total + hotel.totalRooms, 0)
  );

  availableRooms = computed(() =>
    this.hotels().reduce((total, hotel) => total + hotel.availableRooms, 0)
  );

  ngOnInit(): void {
    this.loadHotels();
  }

  loadHotels(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.hotelService.ListHotels().subscribe({
      next: (response: HotelsDto[]) => {
        this.hotels.set(response);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Failed to load hotels:', error);
        this.errorMessage.set('Unable to load hotel details.');
        this.isLoading.set(false);
      }
    });
  }
}