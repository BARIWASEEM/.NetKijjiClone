import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';
import { AuthService } from './service/auth/auth.service';
import {
  MarketplaceService,
  Category,
  Location,
  Listing,
  ListingMessage
} from './service/marketplace/marketplace.service';

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html'
})
export class App implements OnInit, OnDestroy {
  private market = inject(MarketplaceService);

  view: 'auth' | 'marketplace' = 'auth';
  mode: 'login' | 'signup' | 'forgot' = 'login';

  // Auth state
  firstName = '';
  lastName = '';
  email = '';
  password = '';
  resetToken = '';
  newPassword = '';
  currentUserId = 1;
  currentUserName = '';

  // Filters & listings
  categories: Category[] = [];
  locations: Location[] = [];
  listings: Listing[] = [];
  searchQuery = '';
  selectedCategoryId = 0;
  selectedLocationId = 0;
  maxPrice: number | null = null;

  // Post ad form
  newTitle = '';
  newDescription = '';
  newPrice: number | null = null;
  newCondition = 'Used - Good';
  //newLocation = 'North York, Toronto';
  newCategoryId = 1;
  newLocationId = 1;

  // Live chat
  activeListing: Listing | null = null;
  messages: ListingMessage[] = [];
  chatInput = '';

  statusMessage = '';
  errorMessage = '';
  private subs = new Subscription();

  constructor(
    private authService: AuthService
  ) {}

  async ngOnInit(): Promise<void> {
    const user = this.authService.getCurrentUser();
    if (user) {
      this.currentUserId = user.id;
      this.currentUserName = `${user.firstName} ${user.lastName}`.trim() || user.email;
      this.view = 'marketplace';
      await this.initMarketplace();
    }
  }

  private async initMarketplace(): Promise<void> {
    this.market.getCategories().subscribe(cats => {
      this.categories = cats;
      if (cats.length) this.newCategoryId = cats[0].id;


  this.market.getLocations().subscribe(locs => {
      this.locations = locs;
      if (locs.length) this.newLocationId = locs[0].id;
    });

      
    });

  
    this.loadListings();
    await this.market.connectHub();

    this.subs.add(
      this.market.listingCreated$.subscribe(listing => {
        if (!this.listings.some(l => l.id === listing.id)) {
          this.listings = [listing, ...this.listings];
        }
      })
    );

    this.subs.add(
      this.market.listingUpdated$.subscribe(update => {
        this.listings = this.listings.map(l =>
          l.id === update.id ? { ...l, status: update.status } : l
        );
      })
    );

    this.subs.add(
      this.market.messageReceived$.subscribe(msg => {
        if (this.activeListing && msg.listingId === this.activeListing.id) {
          this.messages = [...this.messages, msg];
        }
      })
    );
  }

  loadListings(): void {
    this.market.getListings({
      q: this.searchQuery || undefined,
      categoryId: this.selectedCategoryId || undefined,
        locationId: this.selectedLocationId || undefined,
      maxPrice: this.maxPrice || undefined
    }).subscribe(data => (this.listings = data));
  }

  onLoginSubmit(): void {
    this.errorMessage = '';
    this.authService.login({ email: this.email, password: this.password }).subscribe({
      next: async (res) => {
        if (res.user) {
          this.currentUserId = res.user.id;
          this.currentUserName = `${res.user.firstName} ${res.user.lastName}`.trim() || res.user.email;
        }
        this.view = 'marketplace';
        await this.initMarketplace();
      },
      error: (err) => (this.errorMessage = err.error?.message || 'Login failed.')
    });
  }

  onSignupSubmit(): void {
    this.errorMessage = '';
    this.authService.register({
      firstName: this.firstName,
      lastName: this.lastName,
      email: this.email,
      password: this.password
    }).subscribe({
      next: (res) => {
        this.statusMessage = res.message;
        this.mode = 'login';
      },
      error: (err) => (this.errorMessage = err.error?.message || 'Sign up failed.')
    });
  }

  onForgotSubmit(): void {
    this.authService.forgotPassword(this.email).subscribe({
      next: (res) => {
        this.statusMessage = res.message;
        if (res.resetToken) this.resetToken = res.resetToken;
      },
      error: (err) => (this.errorMessage = err.error?.message || 'Request failed.')
    });
  }

  onResetSubmit(): void {
    this.authService.resetPassword({
      email: this.email,
      token: this.resetToken,
      newPassword: this.newPassword
    }).subscribe({
      next: (res) => {
        this.statusMessage = res.message;
        this.resetToken = '';
        this.newPassword = '';
        this.mode = 'login';
      },
      error: (err) => (this.errorMessage = err.error?.message || 'Reset failed.')
    });
  }

  postListing(): void {
    this.errorMessage = '';
    this.market.createListing({
      title: this.newTitle,
      description: this.newDescription,
      price: Number(this.newPrice),
      condition: this.newCondition,
    //  location: this.newLocation,
    locationId: Number(this.newLocationId),
      categoryId: Number(this.newCategoryId),
      sellerId: this.currentUserId
    }).subscribe({
      next: () => {
        this.newTitle = '';
        this.newDescription = '';
        this.newPrice = 0;
        this.statusMessage = 'Ad posted live!';
      },
      error: (err) => (this.errorMessage = err.error?.message || 'Failed to post ad.')
    });
  }

  markAsSold(id: number): void {
    this.market.markSold(id).subscribe();
  }

  async openChat(listing: Listing): Promise<void> {
    this.activeListing = listing;
    this.market.getMessages(listing.id).subscribe(msgs => (this.messages = msgs));
    await this.market.joinListingRoom(listing.id);
  }

  sendChat(): void {
    if (!this.activeListing || !this.chatInput.trim()) return;
    this.market.sendMessage(this.activeListing.id, {
      senderId: this.currentUserId,
      body: this.chatInput.trim()
    }).subscribe(() => (this.chatInput = ''));
  }

  openSwagger(): void {
    window.location.href = this.authService.getSwaggerUrl();
  }

  logout(): void {
    this.authService.logout();
    localStorage.removeItem('auth_user');
    this.view = 'auth';
  }

  ngOnDestroy(): void {
    this.subs.unsubscribe();
  }
}
